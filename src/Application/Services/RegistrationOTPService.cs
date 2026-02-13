using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.RegistrationOTP;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class RegistrationOTPService : IRegistrationOTPService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IEmailService _emailService;
        private BaseSpecification<RegistrationOTP> specification;
        private Expression<Func<RegistrationOTP, bool>> expression;
        private readonly IConfiguration _configuration;

        private int validity = 5;

        public RegistrationOTPService(IRepositoryFactory repositoryFactory, IEmailService emailService, IConfiguration configuration)
        {
            _repositoryFactory = repositoryFactory;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<RegistrationOTP>(expression);
            _emailService = emailService;
            _configuration = configuration;
        }
        public async Task<EntityResponseModel> SendOTPAsync(IAuditableRequest model)
        {
            OTPRequest oTPRequest = (OTPRequest)model;
            var message = string.Empty;
            RegistrationOTP? validOTP = new();
            if (oTPRequest.Email != null)
            {

                expression = v => v.IsDeleted != true;
                specification = new BaseSpecification<RegistrationOTP>(expression);
                validOTP = _repositoryFactory.GetRepository<RegistrationOTP>().Find(specification).FirstOrDefault(a => a.Email == oTPRequest.Email);
                //= existingOTP.FirstOrDefault(a => a.CreatedDate.AddMinutes(validity) > DateTime.UtcNow);
                if (validOTP == null)
                {
                    validOTP = new();
                    validOTP.Email = oTPRequest.Email;
                    validOTP.EmailOTP = new RandomGeneratorHelper().GenerateRandomOTP();
                    await _repositoryFactory.GetRepository<RegistrationOTP>().AddAsync(validOTP);
                }
                else
                {
                    Log.Information("OTP Already exists for email");
                    validOTP.EmailOTP = new RandomGeneratorHelper().GenerateRandomOTP();
                    await _repositoryFactory.GetRepository<RegistrationOTP>().UpdateAsync(validOTP);

                }
                Dictionary<string, object> dataDictionary = new Dictionary<string, object>
                {
                { "otp",  validOTP.EmailOTP },
                { "year", DateTime.UtcNow.Year },
                { "contactnumber",  _configuration["contactnumber"] },
                { "minutes", validity }
            };
                Dictionary<string, string> imageDictionary = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                var filename = Path.Combine(Directory.GetCurrentDirectory(), "OTP.html");
                Log.Information(filename);
                if (File.Exists(filename))
                {
                    var htmlString = File.ReadAllText(filename);
                    EmailRequest emailRequest = new();
                    emailRequest.ToEmail = new string[] { oTPRequest.Email };
                    emailRequest.Subject = "Nuself Verification Code";
                    emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dataDictionary, htmlString);
                    if (await _emailService.SendEmailAsync(emailRequest, imageDictionary))
                    {
                        message = "Verification code sent";
                        Log.Information("Sent mail", true);
                    }
                    else
                    {
                        message = "Verification code not sent";
                        Log.Information("Sent mail", false);
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(true, message),
                Entity = validOTP,
                EntityResponse = true
            };
        }

        public EntityResponseModel VerifyOTP(IAuditableRequest model)
        {
            Log.Information("Entered verify OTP");

            VerifyOTPResponse response = new();
            VerifyOTPRequest request = (VerifyOTPRequest)model;
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<RegistrationOTP>(expression);
            response.isEmailOtpValid = _repositoryFactory.GetRepository<RegistrationOTP>().Find(specification).Any(a => (a.Email == request.Email.Value) && (a.EmailOTP == request.Email.OTP) && a.CreatedDate < DateTime.UtcNow.AddMinutes(5));
            Log.Information("OTP verification complete", response);
            if (response.isEmailOtpValid)
                message = "Code verified";
            else
                message = "Wrong verification code";
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = response,
                EntityResponse = true
            };
        }



        public Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
