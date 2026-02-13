using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ForecastCharges;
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
    public class ForecastChargesService : IForecastChargesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ForecastCharges> specification;
        private Expression<Func<ForecastCharges, bool>> expression;

        private const string AlreadyExistsStr = "Charges already exists";
        private const string DoesNotExistStr = "Charges does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public ForecastChargesService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<ForecastCharges> GetSpecification(Expression<Func<ForecastCharges, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ForecastCharges>(expression);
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
            Log.Information("Create new ForecastCharges {@model}", model);
            ForecastChargesResponse? Response = null;
            ForecastCharges charges = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ForecastChargesRequest)model;
            specification = new BaseSpecification<ForecastCharges>(expression);
            var existingholiday = await _repositoryFactory.GetRepository<ForecastCharges>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingholiday == 0)
            {
                charges = _mapper.Map<ForecastChargesRequest, ForecastCharges>(Request);
                await _repositoryFactory.GetRepository<ForecastCharges>().AddAsync(charges);

                Response = _mapper.Map<ForecastCharges, ForecastChargesResponse>(charges);
                Log.Information(" Created ForecastCharges of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = charges,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ForecastChargesResponse> Response = new();
            List<ForecastCharges> charges = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ForecastCharges(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ForecastCharges>().CountAsync(expression);
            Log.Information("ForecastCharges Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                charges = _repositoryFactory.GetRepository<ForecastCharges>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (charges != null)
                {
                    Response = _mapper.Map<List<ForecastCharges>, List<ForecastChargesResponse>>(charges);
                    Log.Information(" List of ForecastCharges Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = charges,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create new ForecastCharges {@model}", models);
            ForecastChargesResponse? Response = null;
            ForecastCharges charges = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var Request = (ForecastChargesRequest)model;
                specification = new BaseSpecification<ForecastCharges>(expression);
                var existingholiday = await _repositoryFactory.GetRepository<ForecastCharges>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
                if (existingholiday == 0)
                {
                    charges = _mapper.Map<ForecastChargesRequest, ForecastCharges>(Request);
                    await _repositoryFactory.GetRepository<ForecastCharges>().AddAsync(charges);

                    Response = _mapper.Map<ForecastCharges, ForecastChargesResponse>(charges);
                    Log.Information(" Created ForecastCharges of {@Response}", Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = charges,
                EntityResponse = Response
            };
            return entityResponseModel;
        }


        #region NotImplemented
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel> UpsertAsync(IAuditableRequest[] requests)
        {
            Log.Information("Create Lead Status {@request}", requests);
            ForecastChargesResponse? Response = new();
            List<ForecastChargesResponse>? responses = new();
            ForecastCharges? forecastCharges = new();
            var message = string.Empty;
            foreach (var request in requests)
            {
                var Request = (ForecastChargesRequest)request;
                var existingforecasts = _repositoryFactory.GetRepository<ForecastCharges>().Find(specification).Where(x => x.UserId == Request.userId).ToList();
                Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
                BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
                var existinguser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.userId).FirstOrDefault();
                if (existinguser == null)
                {
                    message = "provide existing user";
                }
                else
                {
                    if (existingforecasts.IsNullOrAny())
                    {
                        forecastCharges = existingforecasts?.FirstOrDefault();
                        _mapper.Map(request, forecastCharges);
                        if (await _repositoryFactory.GetRepository<ForecastCharges>().UpdateAsync(forecastCharges))
                        {
                            Response = _mapper.Map<ForecastCharges, ForecastChargesResponse>(forecastCharges);
                            responses.Add(Response);
                            Log.Information("Updated forecastCharges {@Response}", Response);
                        }
                        else
                        {
                            //Failed to Update
                            message = "Failed to Update";
                        };
                    }
                    else
                    {
                        forecastCharges = _mapper.Map<ForecastChargesRequest, ForecastCharges>(Request);
                        await _repositoryFactory.GetRepository<ForecastCharges>().AddAsync(forecastCharges);
                        Response = _mapper.Map<ForecastCharges, ForecastChargesResponse>(forecastCharges);
                        responses.Add(Response);
                        Log.Information("Created ForecastCharges {@Response}", Response);
                    }
                }

            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, message),
                Entity = forecastCharges,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #endregion
    }
}
