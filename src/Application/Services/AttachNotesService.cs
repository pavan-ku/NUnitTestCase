
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.AttachNotes;
using Naava.Application.DTO.Auditable;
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
    public class AttachNotesService : IAttachNotesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<AttachNotes, bool>> expression;
        private BaseSpecification<AttachNotes> specification;

        private const string AlreadyExistsStr = "Notes already exists";
        private const string DoesNotExistStr = "Note dosen't exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public AttachNotesService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<AttachNotes> GetSpecification(Expression<Func<AttachNotes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<AttachNotes>(expression);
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

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New AttachNotes {@model}", model);
            AttachNotesResponse? Response = null;
            AttachNotes? services = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (AttachNotesRequest)model;
            specification = new BaseSpecification<AttachNotes>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<AttachNotes>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDevice == 0)
            {
                services = _mapper.Map<AttachNotesRequest, AttachNotes>(Request);
                await _repositoryFactory.GetRepository<AttachNotes>().AddAsync(services);

                Response = _mapper.Map<AttachNotes, AttachNotesResponse>(services);
                Log.Information("AttachNotes created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = services,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AttachNotesResponse> Response = new();
            List<AttachNotes> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AttachNotes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AttachNotes>().CountAsync(expression);
            Log.Information("AttachNotes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<AttachNotes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                if (details != null)
                {
                    Response = _mapper.Map<List<AttachNotes>, List<AttachNotesResponse>>(details);
                    Log.Information("List of AttachNotes Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update AttachNote {@model}", model);
            AttachNotesResponse? Response = null;
            AttachNotes? details = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            AttachNotesRequest Request = (AttachNotesRequest)model;
            specification = new BaseSpecification<AttachNotes>(expression);
            var existingDetails = _repositoryFactory.GetRepository<AttachNotes>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (!existingDetails.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<AttachNotes>().UpdateAsync(details))
                {

                    Response = _mapper.Map<AttachNotes, AttachNotesResponse>(details);
                    Log.Information("Updated AttachNote Responses{@Response}", Response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
        }
    }
}
