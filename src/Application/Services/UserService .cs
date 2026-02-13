
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Address;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Application.DTO.RegistrationOTP;
using Naava.Application.DTO.User;
using Naava.Application.DTO.UserAddress;
using Naava.Application.DTO.UserRole;
using Naava.Application.DTO.UserTenant;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class UserService : IUserService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IRoleService _roleManager;
        private readonly IAddressService _addressService;
        private readonly Lazy<IIntakeAndFinanceService> _financeService;
        private readonly IRegistrationOTPService _registrationOTPService;
        private readonly IStorageService _storageService;
        private BaseSpecification<User> specification;
        private Expression<Func<User, bool>> expression;
        private BaseSpecification<UserRole> userRoleSpecification;
        private Expression<Func<UserRole, bool>> userRoleExpression;
        private const string DoesNotExistStr = "User does not exist";

        private Expression<Func<UserAddress, bool>> userAddressExpression;
        private BaseSpecification<UserAddress> userAddressSpecification;

        private readonly IUserRoleService _UserRoleService;
        private readonly IUserTenantService _userTenantService;
        private IHttpContextAccessor _httpContextAccessor;
        #endregion
        #region Consts
        private const string ChangePasswordHtmlFile = "ChangePassword.html";
        private const string AlreadyExistsStr = "User already exists";
        private const string userDoesNotExistStr = "User does not exist";
        int validity = 30;
        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public UserService(
            IRepositoryFactory repositoryFactory,
            IMapper mapper, IRoleService roleManager,
            IHttpContextAccessor httpContextAccessor,
            IUserRoleService UserRoleService,
            IAddressService addressService,
            IUserTenantService userTenantService,
           Lazy<IIntakeAndFinanceService> financeService,
           IConfiguration configuration, IRegistrationOTPService registrationOTPService,
           IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _roleManager = roleManager;
            _addressService = addressService;
            _financeService = financeService;
            _httpContextAccessor = httpContextAccessor;
            _UserRoleService = UserRoleService;
            _userTenantService = userTenantService;
            _configuration = configuration;
            _registrationOTPService = registrationOTPService;
            _storageService = storageService;
            userRoleExpression = v => v.IsDeleted == false;
            userRoleSpecification = new BaseSpecification<UserRole>(userRoleExpression);
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserResponse> userResponses = new();
            expression = v => v.IsDeleted == false;
            List<User> users = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new User(), filterCondition);

            }
            int count = await _repositoryFactory.GetRepository<User>().CountAsync(expression);
            Log.Information("User Count {@Count}", count);

            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (count / (double)pageSize), MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                users = _repositoryFactory.GetRepository<User>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (users.IsNullOrAny())
                {
                    userResponses = _mapper.Map<List<User>,
                        List<UserResponse>>(users);
                    Log.Information("List of User Responses {@UserResponses}", userResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = users,
                EntityResponse = userResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(UserRequest model)
        {
            Log.Information("Create New User{@model}", model);
            UserResponse? UserResponse = new();
            expression = v => v.IsDeleted == false;
            specification = new BaseSpecification<User>(expression);
            User? user = new User();
            UserTenant? userTenant = new UserTenant();
            UserTenantRequest userTenantRequest = new UserTenantRequest();
            var message = string.Empty;
            UserRequest? userRequest = (UserRequest)model;
            UserExist userExist = (UserExist)(CheckUser(new CheckExistingUserRequest(userRequest.Email, userRequest.TenantId))).Entity;
            FileDetails file = new();
            IntakeAndFinanceRequest financeRequest = new();

            if (userExist.IsUserExist)
            {
                if (userExist.IsUserTenantExist)
                {
                    message = AlreadyExistsStr;
                }
                else
                {
                    if (_httpContextAccessor.HttpContext != null)
                    {
                        if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                        {
                            _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, (Guid)userExist.UserId, userRequest.TenantId.Value);
                        }
                    }
                    userTenantRequest.UserId = (Guid)userExist.UserId;
                    if (userRequest.TenantId != null)
                    {
                        userTenantRequest.TenantId = (Guid)userRequest.TenantId;
                        var userTenantResponse = await _userTenantService.CreateAsync(userTenantRequest);
                        Log.Information("Created UserTenant for UserId {@userTenantRequest}", userTenantRequest);
                    }
                }
            }
            else
            {
                Expression<Func<RegistrationOTP, bool>> OTPExpression = v => v.IsDeleted != true;
                BaseSpecification<RegistrationOTP> OTPSpecification = new BaseSpecification<RegistrationOTP>(OTPExpression);
                var existingOTP = _repositoryFactory.GetRepository<RegistrationOTP>().Find(OTPSpecification).FirstOrDefault(y => y.Email == userRequest.Email);

                int otp = 0;
                user.Id = new Guid();
                user = _mapper.Map<UserRequest, User>(userRequest);
                user.UserName = userRequest.Email;
                if (existingOTP != null)
                {
                    user.PasswordHash = PasswordHasher.HashPassword(existingOTP.EmailOTP.ToString());
                }
                else
                {
                    RegistrationOTP? registrationOTP = (RegistrationOTP?)(await _registrationOTPService.SendOTPAsync(new OTPRequest { Email = user.Email, Mobile = user.Mobile })).Entity;
                    user.PasswordHash = PasswordHasher.HashPassword(registrationOTP.EmailOTP.ToString());
                }
                user.NormalizedEmail = userRequest.Email.ToUpper();
                user.NormalizedUserName = userRequest.Email.ToUpper();
                user.CreatedDate = DateTime.UtcNow;
                user.IsChangePassword = true;

                await _repositoryFactory.GetRepository<User>().AddAsync(user);
                if (_httpContextAccessor.HttpContext != null)
                {
                    if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                    {
                        _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, user.Id, userRequest.TenantId.Value);
                    }
                }
                if (existingOTP == null)
                {
                    UserOTP userOTP = new();
                    userOTP.UserId = user.Id;
                    userOTP.OTP = otp;
                    await _repositoryFactory.GetRepository<UserOTP>().AddAsync(userOTP);
                }
                else
                {
                    otp = existingOTP.EmailOTP;
                }
                // call the gethttpcontextaccessor method with userid and tenantid.)
                userTenantRequest.UserId = user.Id;
                if (userRequest.TenantId != null)
                {
                    userTenantRequest.TenantId = (Guid)userRequest.TenantId;
                    var userTenantResponse = await _userTenantService.CreateAsync(userTenantRequest);
                    Log.Information("Created UserTenant for UserId {@userTenantRequest}", userTenantRequest);
                }

                if (userRequest.Addresses.IsNullOrAny())
                {
                    foreach (var address in userRequest.Addresses.GetNonNullArray())
                    {
                        AddressRequest request = address;
                        request.UserId = user.Id;
                        var result = await _addressService.CreateAsync(request);
                    }

                }
                if (userRequest.Intake != null)
                {
                    financeRequest.UserId = user.Id;
                    financeRequest.Channel = (ChannelTypeEnum)userRequest.Intake;
                    financeRequest.isActive = true;
                    var result = await _financeService.Value.CreateAsync(financeRequest);

                }
                foreach (var item in userRequest.Roles.GetNonNullArray())
                {
                    var role = (List<Role>?)(await _roleManager.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("name", item))).Entity;
                    UserRoleRequest request = new();
                    if (userRequest.StartDate != null)
                        request.StartDate = (DateTime)userRequest.StartDate;
                    if (userRequest.EndDate != null)
                        request.EndDate = (DateTime)userRequest.EndDate;
                    request.UserId = user.Id;
                    request.RoleId = role.FirstOrDefault().Id;
                    var result = await _UserRoleService.CreateAsync(request);
                }


                UserResponse = _mapper.Map<User, UserResponse>
                     (user);

                Log.Information(" User Created of {@UserResponse}", UserResponse);

            }


            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserResponse, message),
                Entity = user,
                EntityResponse = UserResponse
            };
        }
        public async Task<EntityResponseModel> UpdateAsync(UpdateUserRequest model)
        {
            Log.Information("Update  User{@model}", model);
            UserResponse? UserResponse = new();
            expression = v => v.IsDeleted == false;
            User? User = new();
            specification = new BaseSpecification<User>(expression);
            specification.IncludeExp = p => p.Include(u => u.UserRoles.Where(u => u.IsDeleted != true));
            var message = string.Empty;
            UpdateUserRequest UserRequest = (UpdateUserRequest)model;
            List<Guid> existingRoleId = new List<Guid>();
            List<Guid> updateRoleId = new List<Guid>();
            List<Guid> rolesToAdd = new List<Guid>();
            List<Guid> rolesToRemove = new List<Guid>();
            FileDetails file = new();

            var existingUser = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Id == UserRequest.Id).ToList();
            if (existingUser.IsNullOrAny())
            {
                User = existingUser.FirstOrDefault();
                _mapper.Map(UserRequest, User);
                User.UserName = UserRequest.Email;
                User.NormalizedUserName = UserRequest.NormalizedUserName;
                User.Email = UserRequest.Email;
                User.PhoneNumber = UserRequest.PhoneNumber;
                User.FirstName = UserRequest.FirstName;
                User.LastName = UserRequest.LastName;
                User.MiddleName = UserRequest.MiddleName;
                User.PhoneNumber = UserRequest.PhoneNumber;
                if (UserRequest.Addresses.IsNullOrAny())
                {
                    foreach (var address in UserRequest.Addresses.GetNonNullArray())
                    {
                        AddressRequest addressRequest = address;
                        addressRequest.UserId = User.Id;
                        var result = await _addressService.UpdateAsync(addressRequest);
                    }

                }


                await _repositoryFactory.GetRepository<User>().UpdateAsync(User);

                UserResponse = _mapper.Map<User, UserResponse>(User);
                Log.Information("Update User response {@UserResponse}", UserResponse);
                UserResponse = _mapper.Map<User, UserResponse>(User);
                userAddressExpression = v => v.IsDeleted == false;
                userAddressSpecification = new BaseSpecification<UserAddress>(userAddressExpression);
                UserResponse.UserAddresses = (ICollection<UserAddressResponse>?)_repositoryFactory.GetRepository<UserAddress>().Find(userAddressSpecification).Where(x => x.UserId == UserResponse.id).Select(x => new UserAddressResponse
                {
                    UserId = x.UserId,
                    AddressId = x.AddressId
                }).ToList();



                foreach (var userRole in User.UserRoles.GetNonNullArray())
                {
                    existingRoleId.Add(userRole.RoleId);
                }

                foreach (var roleName in UserRequest.Roles.GetNonNullArray())
                {
                    var role = (List<Role>?)(await _roleManager.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("name", roleName))).Entity;
                    updateRoleId.Add(role.FirstOrDefault().Id);
                }

                rolesToAdd = updateRoleId.Except(existingRoleId).ToList();
                rolesToRemove = existingRoleId.Except(updateRoleId).ToList();

                foreach (var item in rolesToAdd)
                {
                    UserRoleRequest request = new();
                    request.UserId = User.Id;
                    request.RoleId = item;
                    await _UserRoleService.CreateAsync(request);
                }

                foreach (var item in rolesToRemove)
                {
                    var userRoles = _repositoryFactory.GetRepository<UserRole>().Find(userRoleSpecification).Where(x =>
                    (x.UserId == User.Id) && (x.RoleId == item)).ToList();
                    Log.Information("Updated userRoles from User{@userRoles}", userRoles);
                    await _UserRoleService.DeleteAsync(userRoles.FirstOrDefault().Id);

                }

                if (await _repositoryFactory.GetRepository<User>().UpdateAsync(User))
                {
                    UserResponse = _mapper.Map<User, UserResponse>(User);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = userDoesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserResponse, message),
                Entity = User,
                EntityResponse = UserResponse
            };
        }

        public async Task<EntityResponseModel> GetUserByContext()
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("Id", userId));
            Log.Information("GetUserByContext current User{@user}", user);
            return user;
        }

        public EntityResponseModel CheckUser(CheckExistingUserRequest model)
        {
            Log.Information("Check  UserTenant exist for email{@model}", model);
            UserExist userExist = new();
            expression = v => v.IsDeleted == false;
            specification = new BaseSpecification<User>(expression);
            string message = "";
            specification.IncludeExp = p => p.Include(x => x.UserTenants);

            var existingUser = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Email == model.Email).ToList();

            if (existingUser.IsNullOrAny())
            {
                userExist.IsUserExist = true;
                userExist.UserId = existingUser.FirstOrDefault().Id;
                foreach (var item in existingUser.FirstOrDefault().UserTenants.GetNonNullArray())
                {
                    if (item.TenantId == model.TenantId)
                    {
                        userExist.IsUserTenantExist = true;
                        message = "User Email already exists";
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userExist.IsUserTenantExist, message),
                Entity = userExist,
                EntityResponse = userExist.IsUserTenantExist
            };
        }
        public async Task<FileDetails> DownloadFileAsync(Guid UserId)
        {
            Log.Information("Downloading Document of {@Id}", UserId);
            expression = v => v.IsDeleted == false;
            specification = new BaseSpecification<User>(expression);
            var UserProfile = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Id == UserId).FirstOrDefault();
            //
            FileDetails file = new();

            if (UserProfile.ProfileImage.IsNullOrAny())
            {
                var profile = JsonSerializer.Deserialize<FileDetails>(UserProfile.ProfileImage);
                file.Content = await _storageService.DowloadDocumentByUri(profile.Url);
                file.Name = profile.Name;
                file.Format = profile.Format;
            }
            else
            {
                file.Content = "User Does not updated Prodile";
            }
            return file;
        }

        #endregion

        #region Private Methods
        private ISpecification<User> GetSpecification(Expression<Func<User, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<User>(expression);

            specification.IncludeExp = p => p.Include(u => u.UserRoles.Where(u => u.IsDeleted != true))
                                             .ThenInclude(s => s.Role)
                                             .Include(c => c.CommunicationDetails)
                                             .Include(a => a.UserAddresses)
                                             .ThenInclude(b => b.Address)
                                             .Include(a => a.UserTenants.Where(a => a.IsDeleted != true));
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;
            Console.WriteLine($"Spec: {specification}");

            return specification;
        }


        #endregion

        #region



        public async Task<bool> VerifyAsync(string userName, string password)
        {
            UserResponse? UserResponse = new();
            User? User = new();
            var message = string.Empty;
            var existingUser = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.UserName == userName).ToList();

            if (existingUser.IsNullOrAny())
            {
                User = existingUser.FirstOrDefault();
                var ispasswordExist = PasswordHasher.VerifyPassword(password, User.PasswordHash);
                if (ispasswordExist)
                {
                    return true;
                }

            }
            return false;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            UserResponse? UserResponse = new();
            User? User = new();
            var message = string.Empty;

            var existingRole = _repositoryFactory.GetRepository<User>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingRole.IsNullOrAny())
            {
                User = existingRole.FirstOrDefault();

                User.IsDeleted = true;
                await _repositoryFactory.GetRepository<User>().UpdateAsync(User);
                UserResponse = _mapper.Map<User, UserResponse>(User);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
            #endregion
        }

        public async Task<string> UpdateProfileAsync(UpdateUserProfile userProfile)
        {
            expression = v => v.IsDeleted == false;
            User? User = new();
            specification = new BaseSpecification<User>(expression);
            FileDetails file = new();
            var existingDetails = _repositoryFactory.GetRepository<User>().Find(specification).FirstOrDefault(x => x.Id == userProfile.UserId);
            if (existingDetails.ProfileImage == null)
            {
                var result = await _storageService.UploadFile(userProfile.ProfileImage.formFile);
                file.Format = result.Format;
                file.Name = result.Name;
                file.Type = userProfile.ProfileImage.type;
                file.Url = result.Url;

            }
            else
            {
                var filename = JsonSerializer.Deserialize<FileDetails>(existingDetails.ProfileImage);

                await _storageService.DeleteDocumentAsync(filename.Name);

                var result = await _storageService.UploadFile(userProfile.ProfileImage.formFile);
                file.Format = result.Format;
                file.Name = result.Name;
                file.Type = userProfile.ProfileImage.type;
                file.Url = result.Url;

            }
            existingDetails.ProfileImage = JsonSerializer.Serialize(file);
            // User.Id = userProfile.UserId;
            if (await _repositoryFactory.GetRepository<User>().UpdateAsync(existingDetails))
            {
                return "profile updated sucessfully";
            }
            else
            {
                return "failed to update Profile";
            }

        }
    }
}