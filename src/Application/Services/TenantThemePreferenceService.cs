using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TenantThemePreference;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Newtonsoft.Json;
using Serilog;
using System.Linq.Expressions;
namespace Naava.Application.Services
{
    public class TenantThemePreferenceService : ITenantThemePreferenceService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<TenantThemePreference, bool>> expression;
        private BaseSpecification<TenantThemePreference> specification;

        private const string themepreferenceAlreadyExistsStr = "TenantPreference already exists";
        private const string themepreferenceDoesNotExistStr = "TenantPreference does not exist";
        private const string idStr = "TenantId";
        private int pageSize = 10;
        private int pageNumber = 0;

        public TenantThemePreferenceService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<TenantThemePreference> GetSpecification(Expression<Func<TenantThemePreference, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<TenantThemePreference>(expression);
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

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update New TenantThemePreference {@model}", model);
            TenantThemePreferanceResponse? Response = new();
            TenantThemePreference? tenantPreference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            TenantThemePreferenceRequest Request = (TenantThemePreferenceRequest)model;
            specification = new BaseSpecification<TenantThemePreference>(expression);
            var existingDetail = _repositoryFactory.GetRepository<TenantThemePreference>().Find(specification).Where(x => x.TenantId == Request.TenantId).ToList();
            if (existingDetail.IsNullOrAny())
            {
                var dbprefredtheme = JsonConvert.DeserializeObject<List<TenantThemeProperty>>(existingDetail.First().PreferedTheme);

                foreach (var theme in Request.PreferedTheme)
                {

                    var tenanttheme = dbprefredtheme.FirstOrDefault(up => up.ThemeName == theme.ThemeName);
                    if (tenanttheme != null)
                    {
                        tenantPreference = existingDetail.FirstOrDefault();
                        tenanttheme.isActive = true;
                        foreach (var otherTheme in dbprefredtheme)
                        {
                            if (otherTheme != tenanttheme)
                            {
                                otherTheme.isActive = false;
                            }
                        }
                        tenanttheme.Name = theme.Name;
                        tenanttheme.PrimaryColor = theme.PrimaryColor;
                        tenanttheme.AccentColor = theme.AccentColor;
                        tenanttheme.WarnColor = theme.WarnColor;
                        var index = dbprefredtheme.IndexOf(tenanttheme);
                        if (index != -1)
                        {
                            dbprefredtheme[index] = tenanttheme;
                        }

                        existingDetail.First().PreferedTheme = JsonConvert.SerializeObject(dbprefredtheme);
                        if (await _repositoryFactory.GetRepository<TenantThemePreference>().UpdateAsync(tenantPreference))
                        {
                            Response = _mapper.Map<TenantThemePreference, TenantThemePreferanceResponse>(tenantPreference);
                            Log.Information("Updated TenantThemePreference Response {@Response}", Response);
                        }
                        else
                        {
                            //Failed to Update
                            message = "Failed to Update";
                        };
                    }
                    else
                    {
                        message = "Please provide the existing themename";
                    }

                }
            }

            else
            {
                message = themepreferenceDoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = tenantPreference,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New TenantThemePreference {@model}", model);
            TenantThemePreferanceResponse? Response = new();
            TenantThemePreference? tenantPreference = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var Request = (TenantThemePreferenceRequest)model;
            specification = new BaseSpecification<TenantThemePreference>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<TenantThemePreference>().Find(specification).Where(x => x.TenantId == Request.TenantId).CountAsync();
            if (existingDetails == 0)
            {
                tenantPreference = _mapper.Map<TenantThemePreferenceRequest, TenantThemePreference>(Request);
                await _repositoryFactory.GetRepository<TenantThemePreference>().AddAsync(tenantPreference);
                Response = _mapper.Map<TenantThemePreference, TenantThemePreferanceResponse>(tenantPreference);
                Log.Information("Create New TenantThemePreference Response {@Response}", Response);

            }
            else
            {
                message = themepreferenceAlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = tenantPreference,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TenantThemePreferanceResponse> Response = new();
            List<TenantThemePreference> tenantPreferences = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new TenantThemePreference(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<TenantThemePreference>().CountAsync(expression);
            Log.Information("Get the TenantThemePreference count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tenantPreferences = _repositoryFactory.GetRepository<TenantThemePreference>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("Get the TenantThemePreference tenantPreferences {@tenantPreferences}", tenantPreferences.FirstOrDefault());


                if (tenantPreferences != null)
                {
                    Response = _mapper.Map<List<TenantThemePreference>, List<TenantThemePreferanceResponse>>(tenantPreferences);
                    Log.Information("Get the TenantThemePreference Response {@Response}", Response.FirstOrDefault());


                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = tenantPreferences,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete TenantPreference{@id}", id);
            TenantThemePreferanceResponse? response = new();
            TenantThemePreference? tenantPreference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<TenantThemePreference>(expression);
            List<TenantThemePreference> existingspecilaity = _repositoryFactory.GetRepository<TenantThemePreference>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingspecilaity.Any())
            {
                tenantPreference = existingspecilaity.FirstOrDefault();
                tenantPreference.IsDeleted = true;
                await _repositoryFactory.GetRepository<TenantThemePreference>().UpdateAsync(tenantPreference);
                response = _mapper.Map<TenantThemePreference, TenantThemePreferanceResponse>(tenantPreference);
            }
            else
            {
                message = themepreferenceDoesNotExistStr;
            }

            return true;
        }
    }
}
