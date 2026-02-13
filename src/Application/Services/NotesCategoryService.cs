using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.NotesCategory;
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
    public class NotesCategoryService : INotesCategoryService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<NotesCategory> specification;
        private Expression<Func<NotesCategory, bool>> expression;
        private const string AlreadyExistsStr = "NotesCategory already exists";
        private const string DoesNotExistStr = "NotesCategory does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public NotesCategoryService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor, ITenantService tenantService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update NotesCategory {@model}", model);
            NotesCategoryResponse? notesCategoryResponse = new();
            expression = v => v.IsDeleted != true;
            NotesCategory? notesCategory = new();
            specification = new BaseSpecification<NotesCategory>(expression);
            var message = string.Empty;
            NotesCategoryRequest notesCategoryRequest = (NotesCategoryRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<NotesCategory>().Find(specification).Where(x => x.Id == notesCategoryRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                notesCategory = existingDetails?.FirstOrDefault();
                notesCategory.Name = notesCategoryRequest.Name;
                if (await _repositoryFactory.GetRepository<NotesCategory>().UpdateAsync(notesCategory))
                {
                    notesCategoryResponse = _mapper.Map<NotesCategory
                        , NotesCategoryResponse>(notesCategory);
                    Log.Information(" Updated Notes Category Response {@Response}", notesCategoryResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(notesCategoryResponse, message),
                Entity = notesCategory,
                EntityResponse = notesCategoryResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New NotesCategory {@model}", model);

            NotesCategoryResponse? notesCategoryResponse = new();
            expression = v => v.IsDeleted != true;
            NotesCategory? notesCategory = new();
            specification = new BaseSpecification<NotesCategory>(expression);
            var message = string.Empty;
            var notesCategoryRequest = (NotesCategoryRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<NotesCategory>().Find(specification).Where(x => x.Id == notesCategoryRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                notesCategory = _mapper.Map<NotesCategoryRequest, NotesCategory>(notesCategoryRequest);
                await _repositoryFactory.GetRepository<NotesCategory>().AddAsync(notesCategory);

                notesCategoryResponse = _mapper.Map<NotesCategory, NotesCategoryResponse>(notesCategory);
                Log.Information(" Notes Category Created of  {@notesCategoryResponse}", notesCategoryResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(notesCategoryResponse, message),
                Entity = notesCategory,
                EntityResponse = notesCategoryResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<NotesCategoryResponse> notesCategoryResponses = new();
            expression = v => v.IsDeleted != true;
            List<NotesCategory> notesCategories = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new NotesCategory(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<NotesCategory>().CountAsync(expression);
            Log.Information(" Naava Task Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                notesCategories = _repositoryFactory.GetRepository<NotesCategory>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (notesCategories != null)
                {
                    notesCategoryResponses = _mapper.Map<List<NotesCategory>, List<NotesCategoryResponse>>(notesCategories);
                    Log.Information("List of Naava Task notes Category Responses {@notesCategoryResponses}", notesCategoryResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(notesCategoryResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = notesCategories,
                EntityResponse = notesCategoryResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete NotesCategory with id {@id}", id);

            NotesCategoryResponse? notesCategoryResponse = new();
            expression = v => v.IsDeleted != true;
            NotesCategory? notesCategory = new();
            specification = new BaseSpecification<NotesCategory>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<NotesCategory>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                notesCategory = existingDetails?.FirstOrDefault();
                notesCategory.IsDeleted = true;
                await _repositoryFactory.GetRepository<NotesCategory>().UpdateAsync(notesCategory);

                notesCategoryResponse = _mapper.Map<NotesCategory, NotesCategoryResponse>(notesCategory);
                Log.Information("Deleted NotesCategory Response {@notesCategoryResponse}", notesCategoryResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<NotesCategory> GetSpecification(Expression<Func<NotesCategory, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {

            specification = new BaseSpecification<NotesCategory>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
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
