using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.ClosureNotes;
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
    public class ClosureNotesService : IClosureNotesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<ClosureNotes, bool>> expression;
        private BaseSpecification<ClosureNotes> specification;

        private const string AlreadyExistsStr = "ClosureNotes already exists";
        private const string DoesNotExistStr = "ClosureNotes does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public ClosureNotesService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<ClosureNotes> GetSpecification(Expression<Func<ClosureNotes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ClosureNotes>(expression);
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

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create new ClosureNotes{@model}", models);
            ClosureNotesResponse? Response = null;
            ClosureNotes notes = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;

            foreach (var model in models)
            {
                var Request = (ClosureNotesRequest)model;
                specification = new BaseSpecification<ClosureNotes>(expression);
                var existingnotes = await _repositoryFactory.GetRepository<ClosureNotes>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
                if (existingnotes == 0)
                {
                    notes = _mapper.Map<ClosureNotesRequest, ClosureNotes>(Request);
                    await _repositoryFactory.GetRepository<ClosureNotes>().AddAsync(notes);

                    Response = _mapper.Map<ClosureNotes, ClosureNotesResponse>(notes);
                    Log.Information("ClosureNotes created of {@Response}", Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = notes,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ClosureNotesResponse> Response = new();
            List<ClosureNotes> notes = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ClosureNotes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ClosureNotes>().CountAsync(expression);
            Log.Information(" Closure Notes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                notes = _repositoryFactory.GetRepository<ClosureNotes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (notes != null)
                {
                    Response = _mapper.Map<List<ClosureNotes>, List<ClosureNotesResponse>>(notes);
                    Log.Information("List of Closure Notes Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = notes,
                EntityResponse = Response
            };
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current ClosureNotes{@model}", model);
            ClosureNotesResponse Response = null;
            ClosureNotes notes = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ClosureNotesRequest Request = (ClosureNotesRequest)model;
            specification = new BaseSpecification<ClosureNotes>(expression);
            var existingclosurenotes = _repositoryFactory.GetRepository<ClosureNotes>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingclosurenotes.IsNullOrAny())
            {
                notes = existingclosurenotes.FirstOrDefault();
                if (Request.isChecked == true)
                {
                    notes.IsChecked = Request.isChecked;
                    _mapper.Map(Request, notes);
                    if (await _repositoryFactory.GetRepository<ClosureNotes>().UpdateAsync(notes))
                    {

                        Response = _mapper.Map<ClosureNotes, ClosureNotesResponse>(notes);
                        Log.Information("Updated ClosureNotes Responses {@Response}", Response);
                    }
                    else
                    {
                        //Failed to Update
                        message = "Failed to Update";
                    };

                }
                else
                {
                    message = "Check and Provide Notes";
                }
            }
            else
            {
                message = DoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = notes,
                EntityResponse = Response
            };
        }
        #region 
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }


        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
