using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Authenticate;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Login;
using Naava.Application.DTO.RegistrationOTP;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Core.Entities;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Naava.Application.Services
{
    public class AuthenticateService : IAuthenticateService
    {
        private IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly IRegistrationOTPService _registrationOTPService;
        private readonly ITenantService _tenantService;
        private readonly IRepositoryFactory _repositoryFactory;
        private BaseSpecification<User> specification;
        private Expression<Func<User, bool>> expression;


        private Tenant tenant;
        private int pageSize = 10;
        private int pageNumber = 0;

        public AuthenticateService(IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IRegistrationOTPService registrationOTPService,
            ITenantService tenantService,
            IRepositoryFactory repositoryFactory)
        {
            _repositoryFactory = repositoryFactory;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _registrationOTPService = registrationOTPService;
            _tenantService = tenantService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<User>(expression);
            tenant = new Tenant();
        }

        public async Task<EntityResponseModel> Login(IAuditableRequest model)
        {
            LoginUser loginUser = (LoginUser)model;
            Log.Information($"Login User : {loginUser}");
            LoginData loginData = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<User>(expression);
            specification.IncludeExp = p => p.Include(u => u.UserTenants)
                                            .Include(u => u.UserRoles).ThenInclude(r => r.Role);
            var result = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Email == loginUser.Email).ToList();
            var user = result?.FirstOrDefault();
            if (user == null)
            {
                var message = "Account not exist";
                return new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(message, statusCode: 401)
                };
            }
            var psword = PasswordHasher.VerifyPassword(loginUser.Password, user.PasswordHash);
            if (!psword)
            {
                var message = "Wrong password";
                return new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(message, statusCode: 401)
                };
            }
            if (user.UserTenants.GetNonNullArray().Count() > 0)
            {
                var response = (List<Tenant>?)(await _tenantService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("TenantId", user.UserTenants.GetNonNullArray().FirstOrDefault().TenantId.ToString()))).Entity;
                tenant = response?.FirstOrDefault();

            }
            else
            {
                tenant.ConnectionString = "";
                tenant.Database = "";
            }
            loginData.Token = new JWTHelper(_configuration, _repositoryFactory).GenerateTokenString(user, tenant);
            loginData.IsChangePassword = user.IsChangePassword;
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(loginData)
            };

        }



        public async Task<EntityResponseModel> ChangePassword(IAuditableRequest model)
        {
            Log.Information($"Change Password : {model}");
            ChangePasswordRequest request = (ChangePasswordRequest)model;
            string message = string.Empty;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<User>(expression);
            //specification.IncludeExp = p => p.Include(u => u.UserTenants)
            //                                .Include(u => u.UserRoles).ThenInclude(r => r.Role);
            var result = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Email == request.Email).ToList();
            var user = result?.FirstOrDefault();
            if (user == null)
            {
                message = "Account not exist";

            }
            else
            {
                var psword = PasswordHasher.VerifyPassword(request.OldPassword, user.PasswordHash);
                if (!psword)
                {
                    message = "Wrong password";
                }
                else
                {
                    if (_httpContextAccessor.HttpContext != null)
                    {
                        if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                        {
                            _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, user.Id, request.TenantId);
                        }
                    }
                    PreviousPassword previousPassword = new();
                    previousPassword.UserId = user.Id;
                    previousPassword.PasswordHash = PasswordHasher.HashPassword(request.OldPassword);
                    await _repositoryFactory.GetRepository<PreviousPassword>().AddAsync(previousPassword);
                    user.PasswordHash = PasswordHasher.HashPassword(request.NewPassword);
                    user.IsChangePassword = false;
                    await _repositoryFactory.GetRepository<User>().UpdateAsync(user);

                    message = "Change password successful";

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(message)
            };
        }



        public async Task<EntityResponseModel> ForgotPassword(IAuditableRequest model)
        {
            OTPRequest request = (OTPRequest)model;
            var message = string.Empty;
            User? user = await _repositoryFactory.GetRepository<User>().Find(specification).FirstOrDefaultAsync(y => y.Email == request.Email);
            //if (_httpContextAccessor.HttpContext != null)
            //{
            //    if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
            //    {
            //        _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, user.Id, request.TenantId);
            //    }
            //}
            RegistrationOTP? registrationOTP = (RegistrationOTP?)(await _registrationOTPService.SendOTPAsync(request)).Entity;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<User>(expression);
            if (request.Email != null)
            {
                if (user != null)
                {
                    user.PasswordHash = PasswordHasher.HashPassword(registrationOTP.EmailOTP.ToString());
                    user.IsChangePassword = true;
                    if (await _repositoryFactory.GetRepository<User>().UpdateAsync(user))
                    {
                        message = "Password is reset";
                        Log.Information("Password is set to OTP");
                    }
                    else
                    {
                        message = "Failed to reset password";
                        Log.Information("Failed to reset password with OTP");
                    }
                }
                else
                {
                    message = "User not found with the given mail";
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(true, message)
            };
        }

        public async Task<EntityResponseModel> SetPassword(IAuditableRequest model)
        {
            Log.Information("Set Password entered");
            var message = string.Empty;
            SetPasswordRequest request = (SetPasswordRequest)model;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<User>(expression);
            var userId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var user = _repositoryFactory.GetRepository<User>().Find(specification).FirstOrDefault(y => y.Id == userId);
            user.PasswordHash = PasswordHasher.HashPassword(request.NewPassword);
            PreviousPassword previousPassword = new();
            previousPassword.UserId = user.Id;
            previousPassword.PasswordHash = user.PasswordHash;
            await _repositoryFactory.GetRepository<PreviousPassword>().AddAsync(previousPassword);
            user.PasswordHash = PasswordHasher.HashPassword(request.NewPassword);
            user.IsChangePassword = false;
            if (await _repositoryFactory.GetRepository<User>().UpdateAsync(user))
            {
                message = "Set password successful";
                Log.Information("Set password successful");
            }
            else
            {
                message = "Failed to set password";
                Log.Information("Failed password successful");

            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(message)
            };
        }
    }


}
