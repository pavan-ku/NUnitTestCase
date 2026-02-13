using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InitiateTraining;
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
    public class InitiateTrainingService : IInitiateTrainingService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly Lazy<IEmployeeDetailService> _employeeDetailService;
        private BaseSpecification<InitiateTrainig> specification;
        private Expression<Func<InitiateTrainig, bool>> expression;

        private const string AlreadyExistsStr = "Initiate Training already exists";
        private const string DoesNotExistStr = "Initiate Training does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public InitiateTrainingService(IRepositoryFactory repositoryFactory,
             IMapper mapper, Lazy<IEmployeeDetailService> employeeDetailService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _employeeDetailService = employeeDetailService;
        }

        private ISpecification<InitiateTrainig> GetSpecification(Expression<Func<InitiateTrainig, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InitiateTrainig>(expression);
            specification.IncludeExp = i => i.Include(s => s.NaavaTask);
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
        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new Initiating Training for Employee {@model}", model);
            InitiateTrainingResponse? Response = new();
            InitiateTrainig? initiate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (InitiateTrainingRequest)model;
            specification = new BaseSpecification<InitiateTrainig>(expression);
            var existinginitiate = await _repositoryFactory.GetRepository<InitiateTrainig>().Find(specification).Where(x => x.Id == Request.id).CountAsync();

            if (existinginitiate == 0)
            {
                initiate = _mapper.Map<InitiateTrainingRequest, InitiateTrainig>(Request);
                await _repositoryFactory.GetRepository<InitiateTrainig>().AddAsync(initiate);

                Response = _mapper.Map<InitiateTrainig, InitiateTrainingResponse>(initiate);
                Log.Information("Initiating Training created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = initiate,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Initiating Training for Employee {@model}", model);
            InitiateTrainingResponse? Response = new();
            InitiateTrainig? initiateTrainig = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            InitiateTrainingRequest initiateTrainigRequest = (InitiateTrainingRequest)model;
            specification = new BaseSpecification<InitiateTrainig>(expression);
            var existingInitiates = _repositoryFactory.GetRepository<InitiateTrainig>().Find(specification).Where(x => x.Id == initiateTrainigRequest.id).ToList();

            if (existingInitiates.IsNullOrAny())
            {
                initiateTrainig = existingInitiates?.FirstOrDefault();
                _mapper.Map(initiateTrainigRequest, initiateTrainig);
                if (await _repositoryFactory.GetRepository<InitiateTrainig>().UpdateAsync(initiateTrainig))
                {
                    Response = _mapper.Map<InitiateTrainig, InitiateTrainingResponse>(initiateTrainig);
                    Log.Information(" Updated Initiating Training for Employee Responses {@Response}", Response);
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
                Entity = initiateTrainig,
                EntityResponse = Response
            };
        }


        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InitiateTrainingResponse> Response = new();
            List<InitiateTrainig> trainigs = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InitiateTrainig(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InitiateTrainig>().CountAsync(expression);
            Log.Information(" Initiating Training for Employee Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                trainigs = _repositoryFactory.GetRepository<InitiateTrainig>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (trainigs != null)
                {
                    Response = _mapper.Map<List<InitiateTrainig>, List<InitiateTrainingResponse>>(trainigs);
                    foreach (var res in Response)
                    {
                        var emp = (List<EmployeeDetailResponse>)(await _employeeDetailService.Value.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("id", res.id.ToString()))).APIResponse.data;
                        res.employeedetails = emp.FirstOrDefault();
                    }

                    Log.Information("List of Initiating Training for Employee Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = trainigs,
                EntityResponse = Response
            };
        }
        #region NotImplemented

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
