using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserThemePreference;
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
    public class UserThemePreferenceService : IUserPreferanceService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<UserThemePreference> specification;
        private Expression<Func<UserThemePreference, bool>> expression;

        private const string AlreadyExistsStr = "UserTheme already exists";
        private const string DoesNotExistStr = "UserTheme does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public UserThemePreferenceService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _repositoryFactory = repositoryFactory;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<UserThemePreference>(expression);
        }

        private ISpecification<UserThemePreference> GetSpecification(Expression<Func<UserThemePreference, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserThemePreference>(expression);
            specification.IncludeExp = p => p.Include(o => o.User);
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
            Log.Information("Update UserThemePreferences {@model}", model);
            UserThemePreferenceResponse? Response = new();
            UserThemePreference? userPreference = new();
            var message = string.Empty;
            UserThemePreferenceRequest Request = (UserThemePreferenceRequest)model;
            //var existingDetail = (List<UserThemePreference>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idstr, Request.UserId.ToString()))).Entity;
            var existingDetail = _repositoryFactory.GetRepository<UserThemePreference>().Find(specification).Where(x => x.UserId == Request.UserId).ToList();
            if (existingDetail.IsNullOrAny())
            {
                var dbprefredtheme = JsonConvert.DeserializeObject<List<ThemeProperty>>(existingDetail.First().PreferedTheme);
                foreach (var theme in Request.PreferedTheme)
                {

                    var usertheme = dbprefredtheme.FirstOrDefault(up => up.ThemeName == theme.ThemeName);
                    if (usertheme != null)
                    {
                        userPreference = existingDetail.FirstOrDefault();
                        usertheme.isActive = true;
                        foreach (var otherTheme in dbprefredtheme)
                        {
                            if (otherTheme != usertheme)
                            {
                                otherTheme.isActive = false;
                            }
                        }
                        usertheme.Name = theme.Name;
                        usertheme.PrimaryColor = theme.PrimaryColor;
                        usertheme.AccentColor = theme.AccentColor;
                        usertheme.WarnColor = theme.WarnColor;
                        var index = dbprefredtheme.IndexOf(usertheme);
                        if (index != -1)
                        {
                            dbprefredtheme[index] = usertheme;
                        }

                        existingDetail.First().PreferedTheme = JsonConvert.SerializeObject(dbprefredtheme);
                        if (await _repositoryFactory.GetRepository<UserThemePreference>().UpdateAsync(userPreference))
                        {

                            Response = _mapper.Map<UserThemePreference, UserThemePreferenceResponse>(userPreference);
                            Log.Information("Updated UserThemePreferences Response {@Response}", Response);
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
                message = DoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userPreference,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserThemePreference {@model}", model);
            UserThemePreferenceResponse? Response = new();
            UserThemePreference? userPreference = new();
            var message = string.Empty;
            var Request = (UserThemePreferenceRequest)model;

            var existingDetails = await _repositoryFactory.GetRepository<UserThemePreference>().Find(specification).Where(x => x.UserId == Request.UserId).CountAsync();
            if (existingDetails == 0)
            {
                userPreference = _mapper.Map<UserThemePreferenceRequest, UserThemePreference>(Request);
                await _repositoryFactory.GetRepository<UserThemePreference>().AddAsync(userPreference);
                Response = _mapper.Map<UserThemePreference, UserThemePreferenceResponse>(userPreference);
                Log.Information("UserThemePreference  created of {@Response}", Response);

                Response = _mapper.Map<UserThemePreference, UserThemePreferenceResponse>(userPreference);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userPreference,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserThemePreferenceResponse> Response = new();
            List<UserThemePreference> userPreferences = new();

            var sortField = "none";
            var sortOrder = 1;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserThemePreference(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserThemePreference>().CountAsync(expression);
            Log.Information("UserThemePreference count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                userPreferences = _repositoryFactory.GetRepository<UserThemePreference>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of userPreferences from UserThemePreference  {@userPreferences}", userPreferences.FirstOrDefault());


                if (userPreferences != null)
                {
                    Response = _mapper.Map<List<UserThemePreference>, List<UserThemePreferenceResponse>>(userPreferences);
                    Log.Information("List of Response from UserThemePreference  {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = userPreferences,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete UserPreferancec with id {@id}", id);
            UserThemePreferenceResponse? response = new();
            UserThemePreference? userPreference = new();
            var message = string.Empty;

            List<UserThemePreference> existingDetails = _repositoryFactory.GetRepository<UserThemePreference>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                userPreference = existingDetails?.FirstOrDefault();
                userPreference.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserThemePreference>().UpdateAsync(userPreference);
                response = _mapper.Map<UserThemePreference, UserThemePreferenceResponse>(userPreference);
                Log.Information("Deleted UserPreferance response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
