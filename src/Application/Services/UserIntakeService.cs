using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReferralNetwork;
using Naava.Application.DTO.User;
using Naava.Application.DTO.UserIntake;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class UserIntakeService : IUserIntakeService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private BaseSpecification<UserIntake> specification;
        private Expression<Func<UserIntake, bool>> expression;
        private readonly IEmailService _emailService;

        private readonly IConfiguration _configuration;
        private IHttpContextAccessor _httpContextAccessor;
        private const string ServiceLineQuestionnaire = "ServiceLineQuesnnaire.html";
        private const string WelcomeHtmlFile = "Welcome.html";
        private const string AlreadyExistsStr = "UserIntake already exists";
        private const string DoesNotExistStr = "UserIntake does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public UserIntakeService(IRepositoryFactory repositoryFactory, IConfiguration configuration,
             IMapper mapper, IUserService userService, IHttpContextAccessor httpContextAccessor, IEmailService emailService)
        {
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            _userService = userService;
            _repositoryFactory = repositoryFactory;
            specification = new BaseSpecification<UserIntake>(expression);
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
        }
        private ISpecification<UserIntake> GetSpecification(Expression<Func<UserIntake, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserIntake>(expression);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new User Intake {@model}", model);
            UserIntakeResponse? Response = new();
            UserIntake? intake = new();
            var message = string.Empty;
            UserRequest user = new();
            ServiceLineQuestionnaire question = new();
            IntakeAndFinance intakeAndFinance = new();
            var Request = (UserIntakeRequest)model;
            UserExist userExist = (UserExist)(_userService.CheckUser(new CheckExistingUserRequest(Request.Email, Request.TenantId))).Entity;
            if (userExist == null || !userExist.IsUserTenantExist)
            {
                user.FirstName = Request.FirstName;
                user.MiddleName = Request.MiddleName;
                user.LastName = Request.LastName;
                user.Email = Request.Email;
                user.DOB = Request.DateOfBirth;
                user.Password = user.FirstName;
                user.Gender = (Gender)Request.Gender;
                user.MaritalStatus = Request.MaritalStatus;
                user.PhoneNumber = Request.HomePhone;
                user.Mobile = Request.Mobile;
                user.Intake = Request.intake == ChannelTypeEnum.Referral ? ChannelTypeEnum.Referral : Request.intake == ChannelTypeEnum.ByCall
                ? ChannelTypeEnum.ByCall : Request.intake == ChannelTypeEnum.ContactUs ? ChannelTypeEnum.ContactUs : user.Intake = Request.intake;
                user.Roles = new string[] { "Patient" };
                user.TenantId = Request.TenantId;
                user.Addresses = Request.Addresses;
                user.IsActive = true;
                user.CreatedDate = DateTime.UtcNow;
                user.Title = Request.Title;
                var result = await _userService.CreateAsync(user);
                if (_httpContextAccessor.HttpContext != null)
                {
                    if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                    {
                        _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, ((User)result.Entity).Id, Request.TenantId);
                    }
                }
                intake = _mapper.Map<UserIntakeRequest, UserIntake>(Request);
                Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
                BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
                intake.UserId = ((User)result.Entity).Id;
                intake.Module = user.Intake;
                await _repositoryFactory.GetRepository<UserIntake>().AddAsync(intake);
                var contactnumber = _configuration["contactnumber"];
                if (Request.questionnaire != null)
                {
                    question.UserId = ((User)result.Entity).Id;
                    question.Questionnaire = JsonSerializer.Serialize(Request.questionnaire);
                    var serviceQue = await _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().AddAsync(question);
                    Dictionary<string, object> dict = new Dictionary<string, object>
                    {
                        {"FirstName", ((User)result.Entity).FirstName },
                        {"LastName", ((User)result.Entity).LastName ==null?"":((User)result.Entity).LastName},
                        {"DOB", ((User)result.Entity).DOB ==null?"":((User)result.Entity).DOB},
                        {"HomePhone", ((User)result.Entity).HomePhone ==null?"":((User)result.Entity).HomePhone},
                        {"Mobile", ((User) result.Entity).Mobile == null ? "" :((User) result.Entity).Mobile},
                        {"Email", ((User) result.Entity).Email == null ? "" :((User) result.Entity).Email},
                        { "year", DateTime.UtcNow.Year },
                        { "contactnumber",contactnumber}

                    };
                    Dictionary<string, string> image = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                    var file = Path.Combine(Directory.GetCurrentDirectory(), ServiceLineQuestionnaire);
                    if (File.Exists(file))
                    {
                        var htmlString = File.ReadAllText(file);
                        EmailRequest emailRequest = new();
                        emailRequest.ToEmail = new string[] { _configuration["PracticeEmailId"] };
                        emailRequest.Subject = "New Lead from 30 sec Assessment";
                        emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dict, htmlString);
                        var returnVal = await _emailService.SendEmailAsync(emailRequest, image);
                        Log.Information("Sent mail", returnVal);
                    }
                    else
                    {
                        Log.Information("Failed to read file");
                    }
                }

                Response = _mapper.Map<UserIntake, UserIntakeResponse>(intake);
                Response.Module = intake.Module;


                Dictionary<string, object> dataDictionary = new Dictionary<string, object>
                {
                { "appUrl", _configuration["AppUrl"] },
                { "insuranceUrl", _configuration["InsuranceUrl"] },
                { "appointmentUrl", _configuration["AppointmentUrl"] },
                { "firstName", user.FirstName },
                { "year", DateTime.UtcNow.Year },
                { "contactnumber", contactnumber }
            };
                Dictionary<string, string> imageDictionary = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                var filename = Path.Combine(Directory.GetCurrentDirectory(), WelcomeHtmlFile);
                Log.Information(filename);
                if (File.Exists(filename))
                {
                    var htmlString = File.ReadAllText(filename);
                    EmailRequest emailRequest = new();
                    emailRequest.ToEmail = new string[] { user.Email };
                    emailRequest.Subject = "Welcome";
                    emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dataDictionary, htmlString);
                    var returnVal = await _emailService.SendEmailAsync(emailRequest, imageDictionary);
                    Log.Information("Sent mail", returnVal);
                }
                else
                {
                    Log.Information("Failed to read file");
                }
                Log.Information("User Intake created of {@Response}", Response);
            }
            else
            {

                message = "User Mail is Already in Use, Use another MailId";

            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = intake,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current UserIntake with id {@id}", id);
            UserIntakeResponse? Response = new();
            UserIntake? intake = new();
            var message = string.Empty;
            var existingshift = _repositoryFactory.GetRepository<UserIntake>().Find(specification).Where(x => x.Id == id).ToList();

            if (!existingshift.IsNullOrAny())
            {
                intake = existingshift?.FirstOrDefault();
                intake.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserIntake>().UpdateAsync(intake);

                Response = _mapper.Map<UserIntake, UserIntakeResponse>(intake);
                Log.Information("Deleted UserIntake Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserIntakeResponse> Response = new();
            List<UserIntake> intakes = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserIntake(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserIntake>().CountAsync(expression);
            Log.Information("UsertItake count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                intakes = _repositoryFactory.GetRepository<UserIntake>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of UserIntake  {@intakes}", intakes.FirstOrDefault());
                if (intakes != null)
                {
                    Response = _mapper.Map<List<UserIntake>, List<UserIntakeResponse>>(intakes);
                    Log.Information("List of UserIntake response {@Response}", Response.FirstOrDefault());
                    foreach (var res in Response)
                    {
                        Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
                        BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
                        res.User = (_repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == res.userId).Select(x => new UserInformationResponse { FirstName = x.FirstName, LastName = x.LastName, Mobile = x.Mobile, Email = x.Email }).FirstOrDefault());
                        Log.Information($"User: {res.User}");
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = intakes,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current UserIntake {@model}", model);
            UserIntakeResponse? Response = new();
            UserIntake? intake = new();
            var message = string.Empty;
            UserIntakeRequest Request = (UserIntakeRequest)model;
            var existingintake = _repositoryFactory.GetRepository<UserIntake>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingintake.IsNullOrAny())
            {
                intake = existingintake?.FirstOrDefault();
                _mapper.Map(Request, intake);
                if (await _repositoryFactory.GetRepository<UserIntake>().UpdateAsync(intake))
                {
                    Response = _mapper.Map<UserIntake, UserIntakeResponse>(intake);
                    Log.Information("UserIntake Response updated {@Response}", Response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = DoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = intake,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> GetReferrersAsync(FilterCondition? filterCondition = null)
        {
            Log.Information("List of Referrers ");
            List<ReferralNetworkResponse> response = new List<ReferralNetworkResponse>();
            var existingReferral = (_repositoryFactory.GetRepository<UserIntake>().Find(specification).Where(x => x.Module != null)).ToList();
            Expression<Func<ProfessionalAssociates, bool>> Expression = v => v.IsDeleted != true;
            BaseSpecification<ProfessionalAssociates> Specification = new BaseSpecification<ProfessionalAssociates>(Expression);
            var profList = (_repositoryFactory.GetRepository<ProfessionalAssociates>().Find(Specification).Where(Expression)).ToList();
            foreach (var prof in profList)
            {
                ReferralNetworkResponse responseModel = new ReferralNetworkResponse();
                responseModel.TotalReferrals = existingReferral.Count(x => x.ReferredBy == prof.PractitionerName);
                responseModel.Name = prof.PractitionerName;
                responseModel.Phone = prof.OfficePhone;
                responseModel.Email = prof.Email;
                responseModel.LastRegistration = (DateTime)existingReferral.Max(a => a.ReferredDate);
                response.Add(responseModel);
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response),
                Entity = null,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        static string GenerateRandomOTP()
        {
            Random random = new Random();
            int otpValue = random.Next(100000, 999999); // Generate a random 6-digit number
            return otpValue.ToString();
        }
    }

}
