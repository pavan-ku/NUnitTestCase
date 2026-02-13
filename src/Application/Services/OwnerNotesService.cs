using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.OwnerNotes;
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
    public class OwnerNotesService : IOwnerNotesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<OwnerNotes> specification;
        private Expression<Func<OwnerNotes, bool>> expression;

        private const string AlreadyExistsStr = "OwnerNotes already exists";
        private const string DoesNotExistStr = "OwnerNotes does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public OwnerNotesService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update OwnerNotes {@model}", model);
            OwnerNotesResponse? ownerNotesResponse = new();
            expression = v => v.IsDeleted != true;
            OwnerNotes? ownerNotes = new();
            specification = new BaseSpecification<OwnerNotes>(expression);
            var message = string.Empty;
            OwnerNotesRequest ownerNotesRequest = (OwnerNotesRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<OwnerNotes>().Find(specification).Where(x => x.Id == ownerNotesRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                ownerNotes = existingDetails?.FirstOrDefault();
                ownerNotes.Content = ownerNotesRequest.Content;
                ownerNotes.CategoryId = ownerNotesRequest.CategoryId;
                ownerNotes.UserId = ownerNotesRequest.UserId;
                if (await _repositoryFactory.GetRepository<OwnerNotes>().UpdateAsync(ownerNotes))
                {
                    ownerNotesResponse = _mapper.Map<OwnerNotes
                        , OwnerNotesResponse>(ownerNotes);
                    Log.Information(" Updated OwnerNotes Response {@Response}", ownerNotesResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(ownerNotesResponse, message),
                Entity = ownerNotes,
                EntityResponse = ownerNotesResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New OwnerNotes {@model}", model);

            OwnerNotesResponse? ownerNotesResponse = new();
            expression = v => v.IsDeleted != true;
            OwnerNotes? ownerNotes = new();
            specification = new BaseSpecification<OwnerNotes>(expression);
            var message = string.Empty;
            var ownerNotesRequest = (OwnerNotesRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<OwnerNotes>().Find(specification).Where(x => x.Id == ownerNotesRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                ownerNotes = _mapper.Map<OwnerNotesRequest, OwnerNotes>(ownerNotesRequest);
                await _repositoryFactory.GetRepository<OwnerNotes>().AddAsync(ownerNotes);

                ownerNotesResponse = _mapper.Map<OwnerNotes, OwnerNotesResponse>(ownerNotes);
                Log.Information(" OwnerNotes Created of {@ownerNotesResponse}", ownerNotesResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(ownerNotesResponse, message),
                Entity = ownerNotes,
                EntityResponse = ownerNotesResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<OwnerNotesResponse> ownerNotesResponse = new();
            expression = v => v.IsDeleted != true;
            List<OwnerNotes> ownerNotes = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new OwnerNotes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<OwnerNotes>().CountAsync(expression);
            Log.Information("OwnerNotes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                ownerNotes = _repositoryFactory.GetRepository<OwnerNotes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (ownerNotes != null)
                {
                    ownerNotesResponse = _mapper.Map<List<OwnerNotes>, List<OwnerNotesResponse>>(ownerNotes);
                    Log.Information("List of OwnerNotes Response {@ownerNotesResponse}", ownerNotesResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(ownerNotesResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = ownerNotes,
                EntityResponse = ownerNotesResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete OwnerNotes with id {@id}", id);

            OwnerNotesResponse? ownerNotesResponse = new();
            expression = v => v.IsDeleted != true;
            OwnerNotes? ownerNotes = new();
            specification = new BaseSpecification<OwnerNotes>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<OwnerNotes>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                ownerNotes = existingDetails?.FirstOrDefault();
                ownerNotes.IsDeleted = true;
                await _repositoryFactory.GetRepository<OwnerNotes>().UpdateAsync(ownerNotes);

                ownerNotesResponse = _mapper.Map<OwnerNotes, OwnerNotesResponse>(ownerNotes);
                Log.Information(" Deleted OwnerNotes Response {@Response}", ownerNotesResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<OwnerNotes> GetSpecification(Expression<Func<OwnerNotes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<OwnerNotes>(expression);
            specification.IncludeExp = p => p.Include(o => o.NotesCategory);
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
