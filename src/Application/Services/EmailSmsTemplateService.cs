using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmailSmsTemplate;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;

using Serilog;
using System.Linq.Expressions;
using System.Text;

namespace Naava.Application.Services
{
    public class EmailSmsTemplateService : IEmailSmsTemplateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<EmailSmsTemplate, bool>> expression;
        private BaseSpecification<EmailSmsTemplate> specification;

        private const string AlreadyExistsStr = "EmailSmsTemplate category already exists";
        private const string DoesNotExistStr = "EmailSmsTemplate category does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public EmailSmsTemplateService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update EmailSmsTemplate {@model}", model);
            EmailSmstemplateResponse response = null;
            EmailSmsTemplate emailSmsTemplate = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            EmailSmsTemplateRequest request = (EmailSmsTemplateRequest)model;
            specification = new BaseSpecification<EmailSmsTemplate>(expression);
            var existingDevice = _repositoryFactory.GetRepository<EmailSmsTemplate>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                emailSmsTemplate = existingDevice.FirstOrDefault();
                _mapper.Map(request, emailSmsTemplate);
                if (await _repositoryFactory.GetRepository<EmailSmsTemplate>().UpdateAsync(emailSmsTemplate))
                {
                    response = _mapper.Map<EmailSmsTemplate, EmailSmstemplateResponse>(emailSmsTemplate);
                    Log.Information(" Updated EmailSmsTemplate Response {@EmailSmsTemplate}", response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = emailSmsTemplate,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New EmailSmsTemplate{@model}", model);

            EmailSmstemplateResponse? response = new();
            EmailSmsTemplate emailSmsTemplate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (EmailSmsTemplateRequest)model;
            specification = new BaseSpecification<EmailSmsTemplate>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<EmailSmsTemplate>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                emailSmsTemplate = _mapper.Map<EmailSmsTemplateRequest, EmailSmsTemplate>(request);
                await _repositoryFactory.GetRepository<EmailSmsTemplate>().AddAsync(emailSmsTemplate);

                response = _mapper.Map<EmailSmsTemplate, EmailSmstemplateResponse>(emailSmsTemplate);
                Log.Information(" EmailSmsTemplate Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = emailSmsTemplate,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<EmailSmstemplateResponse> responses = new();
            List<EmailSmsTemplate> emailSms = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new EmailSmsTemplate(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<EmailSmsTemplate>().CountAsync(expression);
            Log.Information("EmailSmsTemplate Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                emailSms = _repositoryFactory.GetRepository<EmailSmsTemplate>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (emailSms != null)
                {
                    responses = _mapper.Map<List<EmailSmsTemplate>, List<EmailSmstemplateResponse>>(emailSms);
                    Log.Information("List of EmailSmsTemplate Response {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = emailSms,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete EmailSmsTemplate with id {@id}", id);

            EmailSmstemplateResponse response = new();
            EmailSmsTemplate? emailsms = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<EmailSmsTemplate>(expression);
            var existingDevice = _repositoryFactory.GetRepository<EmailSmsTemplate>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                emailsms = existingDevice.FirstOrDefault();
                emailsms.IsDeleted = true;
                await _repositoryFactory.GetRepository<EmailSmsTemplate>().UpdateAsync(emailsms);

                response = _mapper.Map<EmailSmsTemplate, EmailSmstemplateResponse>(emailsms);
                Log.Information(" Deleted EmailSmsTemplate Response{@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        public async Task<EntityResponseModel> GetTemplatePDF(int id)
        {
            var htmlcontent = (List<EmailSmstemplateResponse>)(await GetAsync()).APIResponse.data;
            var matchingtemplatename = htmlcontent.Where(x => x.id == id && x.TypeTemplate == TemplateEnum.Email).ToList();
            var message = string.Empty;

            string response = null;
            if (matchingtemplatename.Count > 0)
            {
                var item = matchingtemplatename.Select(x => x.templateDetails).FirstOrDefault();
                var base64EncodedBytes = Convert.FromBase64String(item.ToString());
                response = Encoding.UTF8.GetString(base64EncodedBytes);
            }
            else
            {
                message = DoesNotExistStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = null,
                EntityResponse = response
            };
            return entityResponseModel;
        }
        #region Private Methods
        private ISpecification<EmailSmsTemplate> GetSpecification(Expression<Func<EmailSmsTemplate, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<EmailSmsTemplate>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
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
        #endregion
    }
}