using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    public class UserAddressService : IUserAddressService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<UserAddress> specification;
        private Expression<Func<UserAddress, bool>> expression;

        private const string AlreadyExistsStr = "UserAddress  already exists";
        private const string DoesNotExistStr = "UserAddress  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public UserAddressService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        #region Private Method
        private ISpecification<UserAddress> GetSpecification(Expression<Func<UserAddress, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserAddress>(expression);
            specification.IncludeExp = p => p.Include(a => a.Address);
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

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserAddressResponse> userAddressResponse = new();
            List<UserAddress> userAddress = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserAddress(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserAddress>().CountAsync(expression);
            Log.Information($"Count the UserAddress: {count}");
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                userAddress = _repositoryFactory.GetRepository<UserAddress>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("Get the UserAddress Responses {@userAddressResponse}", userAddressResponse);
                if (userAddress != null)
                {
                    userAddressResponse = _mapper.Map<List<UserAddress>, List<UserAddressResponse>>(userAddress);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userAddressResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = userAddress,
                EntityResponse = userAddressResponse
            };
        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserAddress{@model}", model);
            UserAddressResponse? userAddressResponse = new();
            UserAddress? userAddress = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (UserAddressRequest)model;
            specification = new BaseSpecification<UserAddress>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<UserAddress>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                userAddress = _mapper.Map<UserAddressRequest, UserAddress>(Request);
                await _repositoryFactory.GetRepository<UserAddress>().AddAsync(userAddress);

                userAddressResponse = _mapper.Map<UserAddress, UserAddressResponse>(userAddress);
                Log.Information("Check the Response which has been Created for a new UserAddress{@userAddressResponse}", userAddressResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userAddressResponse, message),
                Entity = userAddress,
                EntityResponse = userAddressResponse
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update UserAddress{@model}", model);
            UserAddressResponse? userAddressResponse = new();
            UserAddress? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            UserAddressRequest Request = (UserAddressRequest)model;
            specification = new BaseSpecification<UserAddress>(expression);
            var existingDetails = _repositoryFactory.GetRepository<UserAddress>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.Any())
            {
                services = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, services);
                if (await _repositoryFactory.GetRepository<UserAddress>().UpdateAsync(services))
                {
                    userAddressResponse = _mapper.Map<UserAddress, UserAddressResponse>(services);
                    Log.Information("Check the Response which has been Updated for UserAddress{@userAddressResponse}", userAddressResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userAddressResponse, message),
                Entity = services,
                EntityResponse = userAddressResponse
            };
        }

        #region NotImplemented
        public async Task<bool> DeleteAsync(int addressId)
        {
            Log.Information("Delete UserAddress{@addressId}", addressId);
            UserAddressResponse userAddressResponse = new();
            UserAddress userAddress = new();
            var message = string.Empty;
            var existingDevice = _repositoryFactory.GetRepository<UserAddress>().Find(specification).Where(x => x.Id == addressId).ToList();

            if (existingDevice.IsNullOrAny())
            {
                userAddress = existingDevice.FirstOrDefault();
                userAddress.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserAddress>().UpdateAsync(userAddress);

                userAddressResponse = _mapper.Map<UserAddress, UserAddressResponse>(userAddress);
                Log.Information("Check the Response which has been Deleted from current UserAddress {@userAddressResponse}", userAddressResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion
    }
}
