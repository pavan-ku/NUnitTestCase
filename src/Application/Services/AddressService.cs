using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Address;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserAddress;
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
    public class AddressService : IAddressService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserAddressService _userAddressService;
        private Expression<Func<Address, bool>> expression;
        private BaseSpecification<Address> specification;

        private const string AlreadyExistsStr = "Address  already exists";
        private const string DoesNotExistStr = "Address  does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public AddressService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IUserAddressService userAddressService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userAddressService = userAddressService;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] models)
        {
            Log.Information("Update new Address{@model}", models);
            List<AddressResponse> addressResponses = new();
            AddressResponse Response = new();
            List<Address> addresses = new();
            Address address = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var addressRequest = (AddressRequest)model;
                specification = new BaseSpecification<Address>(expression);
                addresses = _repositoryFactory.GetRepository<Address>().Find(specification).Where(x => x.Id == addressRequest.id).ToList();
                if (addresses.Any())
                {
                    address = _mapper.Map<AddressRequest, Address>(addressRequest);
                    await _repositoryFactory.GetRepository<Address>().AddAsync(address);

                    Response = _mapper.Map<Address, AddressResponse>(address);
                    addressResponses.Add(Response);
                }
                else
                {
                    message = DoesNotExistStr;
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(addressResponses, message),
                Entity = addresses,
                EntityResponse = addressResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create new Address{@model}", models);
            List<AddressResponse>? addressResponses = new();
            AddressResponse? Response = new();
            List<Address> addresses = new();
            Address address = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var addressRequest = (AddressRequest)model;
                specification = new BaseSpecification<Address>(expression);
                addresses = _repositoryFactory.GetRepository<Address>().Find(specification).Where(x => x.Id == addressRequest.id).ToList();
                if (!addresses.Any())
                {
                    address = _mapper.Map<AddressRequest, Address>(addressRequest);
                    await _repositoryFactory.GetRepository<Address>().AddAsync(address);
                    UserAddressRequest request = new();
                    request.AddressId = address.Id;
                    request.UserId = address.UserId;
                    var result = _userAddressService.CreateAsync(request);
                    Response = _mapper.Map<Address, AddressResponse>(address);
                    addressResponses.Add(Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(addressResponses, message),
                Entity = addresses,
                EntityResponse = addressResponses
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Address{@model}", model);
            AddressResponse response = new();
            Address address = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            AddressRequest request = (AddressRequest)model;
            specification = new BaseSpecification<Address>(expression);
            var existingDevice = _repositoryFactory.GetRepository<Address>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                address = existingDevice.FirstOrDefault();
                _mapper.Map(request, address);
                await _repositoryFactory.GetRepository<Address>().UpdateAsync(address);
                response = _mapper.Map<Address, AddressResponse>(address);
                Log.Information("Updated Address Response {@model}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = address,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Address{@model}", model);

            AddressResponse? response = new();
            Address address = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var request = (AddressRequest)model;
            specification = new BaseSpecification<Address>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<Address>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                address = _mapper.Map<AddressRequest, Address>(request);
                await _repositoryFactory.GetRepository<Address>().AddAsync(address);
                UserAddressRequest Request = new();
                Request.AddressId = address.Id;
                Request.UserId = address.UserId;
                var result = _userAddressService.CreateAsync(Request);
                response = _mapper.Map<Address, AddressResponse>(address);
                Log.Information(" Address Created of  {@Response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = address,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AddressResponse> responses = new();
            List<Address> addresses = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Address(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Address>().CountAsync(expression);
            Log.Information($"Count the Address: {count}");
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                addresses = _repositoryFactory.GetRepository<Address>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (addresses != null)
                {
                    responses = _mapper.Map<List<Address>, List<AddressResponse>>(addresses);
                    Log.Information("List of AddressResponse", responses);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = addresses,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete UserAddress{@id}", id);

            AddressResponse addressResponse = new();
            Address address = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Address>(expression);
            var existingDevice = _repositoryFactory.GetRepository<Address>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                address = existingDevice.FirstOrDefault();
                address.IsDeleted = true;
                await _repositoryFactory.GetRepository<Address>().UpdateAsync(address);

                addressResponse = _mapper.Map<Address, AddressResponse>(address);
                Log.Information("Check the Response which has been Deleted from current Address {@addressResponse}", addressResponse);
                await _userAddressService.DeleteAsync(address.Id);
            }
            else
            {
                message = DoesNotExistStr;
            }
            //    if (existingDevice.IsNullOrAny())
            //    {
            //        cPTCodes = existingDevice.FirstOrDefault();
            //        cPTCodes.IsDeleted = true;
            //        await _repositoryFactory.GetRepository<Address>().UpdateAsync(cPTCodes);
            //          
            //        cptcodeResponse = _mapper.Map<CPTCodes, CPTCodeResponse>(cPTCodes);


            return true;
        }

        #region Private Methods
        private ISpecification<Address> GetSpecification(Expression<Func<Address, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Address>(expression);
            specification.IncludeExp = p => p.Include(o => o.State);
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
