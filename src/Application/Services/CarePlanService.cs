using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CarePlan;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
using Naava.Application.DTO.User;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class CarePlanService : ICarePlanService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly IPreOpbyInsuranceandCareplanService _preopinsuranceandcareplanservices;
        private Expression<Func<CarePlan, bool>> expression;
        private BaseSpecification<CarePlan> specification;

        private const string AlreadyExistsStr = "CarePlan  already exists";
        private const string DoesNotExistStr = "CarePlan does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public CarePlanService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor,
            IUserService userService,
            IPreOpbyInsuranceandCareplanService preopinsuranceandcareplanservices)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userService = userService;
            _preopinsuranceandcareplanservices = preopinsuranceandcareplanservices;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update CarePlan {@model}", model);
            CarePlanResponse carePlanResponse = new();
            CarePlan carePlan = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            CarePlanRequest carePlanRequest = (CarePlanRequest)model;
            specification = new BaseSpecification<CarePlan>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CarePlan>().Find(specification).Where(x => x.Id == carePlanRequest.id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                carePlan = existingDevice.FirstOrDefault();
                _mapper.Map(carePlanRequest, carePlan);
                if (await _repositoryFactory.GetRepository<CarePlan>().UpdateAsync(carePlan))
                {

                    carePlanResponse = _mapper.Map<CarePlan, CarePlanResponse>(carePlan);
                    Log.Information("Updated CarePlan Response {@Response}", carePlanResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(carePlanResponse, message),
                Entity = carePlan,
                EntityResponse = carePlanResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New CarePlan{@model}", model);
            CarePlanResponse? carePlanResponse = new();
            CarePlan carePlan = new();
            UserResponse? userResponse = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var carePlanRequest = (CarePlanRequest)model;
            specification = new BaseSpecification<CarePlan>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<CarePlan>().Find(specification).Where(x => x.Id == carePlanRequest.id).CountAsync();
            var existingUser = (List<UserResponse>)(await _userService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("userId", carePlanRequest.UserId.ToString()))).APIResponse.data;
            if (existingDevice == 0 && existingUser.IsNullOrAny())
            {
                carePlan = _mapper.Map<CarePlanRequest, CarePlan>(carePlanRequest);
                await _repositoryFactory.GetRepository<CarePlan>().AddAsync(carePlan);

                carePlanResponse = _mapper.Map<CarePlan, CarePlanResponse>(carePlan);
                await ProcessCarePlanData(carePlan);
                Log.Information("CarePlan created of {@carePlanResponse}", carePlanResponse);

                Log.Information("CarePlan created of {@carePlanResponse}", carePlanResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(carePlanResponse, message),
                Entity = carePlan,
                EntityResponse = carePlanResponse
            };
            return entityResponseModel;
        }
        public async Task ProcessCarePlanData(CarePlan carePlan)
        {
            List<PreOpbyInsuranceandCareplan> preopactivities = new List<PreOpbyInsuranceandCareplan>();
            if (carePlan.PreOpRequirements != null)
            {

                var activitiesJson = carePlan.PreOpRequirements;
                List<PreOp> data = JsonSerializer.Deserialize<List<PreOp>>(activitiesJson);
                foreach (var item in data)
                {
                    preopactivities.Add(new PreOpbyInsuranceandCareplan
                    {
                        CarePlanId = carePlan.Id,
                        UserId = carePlan.UserId,
                        MandatedBy = Core.Enums.MandatedBy.CarePlan,
                        PreOPActivitiesName = item.NameOfTest,
                        DueDate = item.ActivityDueDate
                    });
                }

            }
            foreach (var activities in preopactivities)
            {
                PreOpbyInsuranceandCareplanRequest request = new PreOpbyInsuranceandCareplanRequest
                {
                    CarePlanId = activities.CarePlanId,
                    UserId = activities.UserId,
                    MandatedBy = activities.MandatedBy,
                    PreOPActivitiesName = activities.PreOPActivitiesName,
                    DueDate = activities.DueDate
                };

                await _preopinsuranceandcareplanservices.CreateAsync(request);

            }
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CarePlanResponse> carePlanResponses = new();
            List<CarePlan> carePlans = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new CarePlan(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CarePlan>().CountAsync(expression);
            Log.Information(" CarePlan Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                carePlans = _repositoryFactory.GetRepository<CarePlan>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (carePlans != null)
                {
                    carePlanResponses = _mapper.Map<List<CarePlan>, List<CarePlanResponse>>(carePlans);
                    Log.Information("List of CarePlan Responses {@carePlanResponses}", carePlanResponses);

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(carePlanResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = carePlans,
                EntityResponse = carePlanResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete CarePlan with id {@id}", id);

            CarePlanResponse carePlanResponse = new();
            CarePlan carePlan = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<CarePlan>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CarePlan>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                carePlan = existingDevice.FirstOrDefault();
                carePlan.IsDeleted = true;
                await _repositoryFactory.GetRepository<CarePlan>().UpdateAsync(carePlan);

                carePlanResponse = _mapper.Map<CarePlan, CarePlanResponse>(carePlan);
                Log.Information("Deleted CarePlan Responses {@carePlanResponse}", carePlanResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<CarePlan> GetSpecification(Expression<Func<CarePlan, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CarePlan>(expression);
            // specification.IncludeExp = x => x.Include(o => o.CareSchedules).Include(o => o.ForecastCharges);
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
