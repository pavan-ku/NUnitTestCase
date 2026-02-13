using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Country;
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

namespace Naava.Application.Services
{
    public class CountryService : ICountryService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<Country, bool>> expression;
        private BaseSpecification<Country> specification;
        private const string AlreadyExistsStr = "Country already exists";
        private const string DoesNotExistStr = "Country does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public CountryService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Country {@model}", model);
            CountryResponse? countryResponse = new();
            Country? country = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var countryRequest = (CountryRequest)model;
            specification = new BaseSpecification<Country>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Country>().Find(specification).Where(x => x.Id == countryRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                country = _mapper.Map<CountryRequest, Country>(countryRequest);
                await _repositoryFactory.GetRepository<Country>().AddAsync(country);
                countryResponse = _mapper.Map<Country, CountryResponse>(country);
                Log.Information(" country Created of {@model}", countryResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(countryResponse, message),
                Entity = country,
                EntityResponse = countryResponse
            };

            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CountryResponse> countryResponses = new();
            List<Country> countries = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Country(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Country>().CountAsync(expression);
            Log.Information($"Count: {count}");

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                countries = _repositoryFactory.GetRepository<Country>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("get Country", countries);

                if (countries != null)
                {
                    countryResponses = _mapper.Map<List<Country>, List<CountryResponse>>(countries);
                    Log.Information("get country Reponses", countryResponses);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(countryResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = countries,
                EntityResponse = countryResponses
            };
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        private ISpecification<Country> GetSpecification(Expression<Func<Country, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Country>(expression);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            Log.Information(specification.ToString());
            return specification;
        }
    }
}