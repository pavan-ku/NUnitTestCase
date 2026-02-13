using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Location;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;

using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Location> specification;
        private Expression<Func<Location, bool>> expression;
        private IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        private const string AlreadyExistsStr = "Location already exists";
        private const string DoesNotExistStr = "Location does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public LocationService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Location {@model}", model);
            LocationResponse? response = new();
            Location? location = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Location>(expression);
            LocationRequest request = (LocationRequest)model;

            var existingLocation = _repositoryFactory.GetRepository<Location>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingLocation.IsNullOrAny())
            {
                location = existingLocation?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<Location>().UpdateAsync(location))
                {
                    response = _mapper.Map<Location
                        , LocationResponse>(location);
                    Log.Information(" Updated Location Response {@response}", response);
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
                Entity = location,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Location{@model}", model);

            LocationResponse? response = new();
            Location? location = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var locationRequest = (LocationRequest)model;
            specification = new BaseSpecification<Location>(expression);
            var existingLocation = await _repositoryFactory.GetRepository<Location>().Find(specification).Where(x => x.Id == locationRequest.id).CountAsync();
            if (existingLocation == 0)
            {
                location = _mapper.Map<LocationRequest, Location>(locationRequest);
                await _repositoryFactory.GetRepository<Location>().AddAsync(location);

                response = _mapper.Map<Location, LocationResponse>(location);
                Log.Information("Created Location of {@response}", response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = location,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<LocationResponse> responses = new();
            List<Location> locations = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Location(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Location>().CountAsync(expression);
            Log.Information("Location Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                locations = _repositoryFactory.GetRepository<Location>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (locations != null)
                {
                    responses = _mapper.Map<List<Location>, List<LocationResponse>>(locations);
                    Log.Information("List of Location Response {@responses}", responses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = locations,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Location with id {@id}", id);

            LocationResponse? response = new();
            Location? location = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Location>(expression);
            var existingLocation = _repositoryFactory.GetRepository<Location>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingLocation.IsNullOrAny())
            {
                location = existingLocation?.FirstOrDefault();
                location.IsDeleted = true;
                await _repositoryFactory.GetRepository<Location>().UpdateAsync(location);

                response = _mapper.Map<Location, LocationResponse>(location);
                Log.Information("Deleted Location Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetforvaAsync(TenantIdRequest model)
        {
            List<LocationResponse> responses = new();
            List<Location> locations = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<Location>(expression);
            Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
            BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
            specification.IncludeExp = p => p.Include(a => a.Address);
            var users = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(a => a.Email == "Nickol1@gmail.com").FirstOrDefault();
            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, (Guid)users.Id, model.TenantId);
                }
            }

            int count = await _repositoryFactory.GetRepository<Location>().CountAsync(expression);
            Log.Information("Location Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                locations = _repositoryFactory.GetRepository<Location>().Find(specification).ToList();

                if (locations != null)
                {
                    responses = _mapper.Map<List<Location>, List<LocationResponse>>(locations);
                    Log.Information("List of Location Response {@responses}", responses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = locations,
                EntityResponse = responses
            };
        }
        #region Private Methods
        private ISpecification<Location> GetSpecification(Expression<Func<Location, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Location>(expression);
            specification.IncludeExp = p => p.Include(o => o.Address);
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
