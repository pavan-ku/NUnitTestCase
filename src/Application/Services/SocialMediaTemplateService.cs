using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SocialMediatemplate;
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
    public class SocialMediaTemplateService : ISocialMediaTemplateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SocialMediaTemplate> specification;
        private Expression<Func<SocialMediaTemplate, bool>> expression;

        private const string AlreadyExistsStr = "SocialMediaTemplate already exists";
        private const string DoesNotExistStr = "SocialMediaTemplate does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SocialMediaTemplateService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<SocialMediaTemplate>(expression);
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update SocialMediaTemplate {@model}", model);
            SocialMediatemplateResponse? response = new();
            SocialMediaTemplate? socialMediaTemplate = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            SocialmediaTemplateRequest request = (SocialmediaTemplateRequest)model;
            specification = new BaseSpecification<SocialMediaTemplate>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SocialMediaTemplate>().Find(specification).Where(x => x.Id == request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                socialMediaTemplate = existingDetails?.FirstOrDefault();
                _mapper.Map(request, socialMediaTemplate);
                if (await _repositoryFactory.GetRepository<SocialMediaTemplate>().UpdateAsync(socialMediaTemplate))
                {
                    response = _mapper.Map<SocialMediaTemplate, SocialMediatemplateResponse>(socialMediaTemplate);
                    Log.Information("Updated SocialMediaTemplate Response {@response}", response);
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
                Entity = socialMediaTemplate,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New SocialMediaTemplate {@model}", model);
            SocialMediatemplateResponse? response = new();
            SocialMediaTemplate? socialMediaTemplate = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var request = (SocialmediaTemplateRequest)model;
            specification = new BaseSpecification<SocialMediaTemplate>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SocialMediaTemplate>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                socialMediaTemplate = _mapper.Map<SocialmediaTemplateRequest, SocialMediaTemplate>(request);
                await _repositoryFactory.GetRepository<SocialMediaTemplate>().AddAsync(socialMediaTemplate);

                response = _mapper.Map<SocialMediaTemplate, SocialMediatemplateResponse>(socialMediaTemplate);
                Log.Information("SocialMediaTemplate created of {@Response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = socialMediaTemplate,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SocialMediatemplateResponse> responses = new();
            List<SocialMediaTemplate> socialMediaTemplates = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SocialMediaTemplate(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SocialMediaTemplate>().CountAsync(expression);
            Log.Information(" SocialMediaTemplate count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                socialMediaTemplates = _repositoryFactory.GetRepository<SocialMediaTemplate>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of socialMediaTemplates from SocialMediaTemplate {@socialMediaTemplates}", socialMediaTemplates.FirstOrDefault());

                if (socialMediaTemplates != null)
                {
                    responses = _mapper.Map<List<SocialMediaTemplate>, List<SocialMediatemplateResponse>>(socialMediaTemplates);
                    Log.Information("List of  responses from SocialMediaTemplate  {@Response}", responses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = socialMediaTemplates,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete SocialMediaTemplate with id {@id}", id);

            SocialMediatemplateResponse? response = new();
            SocialMediaTemplate? socialMediaTemplate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SocialMediaTemplate>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SocialMediaTemplate>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                socialMediaTemplate = existingDetails?.FirstOrDefault();
                socialMediaTemplate.IsDeleted = true;
                await _repositoryFactory.GetRepository<SocialMediaTemplate>().UpdateAsync(socialMediaTemplate);

                response = _mapper.Map<SocialMediaTemplate, SocialMediatemplateResponse>(socialMediaTemplate);
                Log.Information("{@response} SocialMediaTemplate deleted ", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        public async Task<EntityResponseModel> GetSocialMediaTemplatePDF(int id)
        {
            var htmlcontent = (List<SocialMediatemplateResponse>?)(await GetAsync()).APIResponse.data;
            string response = null;
            var message = string.Empty;
            foreach (var item in htmlcontent)
            {
                if (item != null)
                {
                    if (item.typeofTemplate == SocialTemplateEnum.Facebook && item.id == id)
                    {
                        response = item.templateDetails.ToString();
                    }
                    else if (item.typeofTemplate == SocialTemplateEnum.Youtube && item.id == id)
                    {
                        response = item.templateDetails.ToString();

                    }
                    else if (item.typeofTemplate == SocialTemplateEnum.Instagram && item.id == id)
                    {
                        response = item.templateDetails.ToString();

                    }
                    else
                    {
                        response = item.templateDetails.ToString();
                    }
                }
                else
                {

                }
            }

            var base64EncodedBytes = Convert.FromBase64String(response);
            var responsedata = Encoding.UTF8.GetString(base64EncodedBytes);

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responsedata, message),
                Entity = null,
                EntityResponse = responsedata
            };
            return entityResponseModel;
        }

        #region Private Methods
        private ISpecification<SocialMediaTemplate> GetSpecification(Expression<Func<SocialMediaTemplate, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SocialMediaTemplate>(expression);
            //  specification.IncludeExp = p => p.Include(o => o.Address);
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