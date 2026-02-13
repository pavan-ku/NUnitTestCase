using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InterviewDetails;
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
    public class InterviewDetailsService : IInterviewDtailsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<InterviewDetails> specification;
        private Expression<Func<InterviewDetails, bool>> expression;

        private const string AlreadyExistsStr = "InterviewDetails already exists";
        private const string DoesNotExistStr = "InterviewDetails does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public InterviewDetailsService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<InterviewDetails> GetSpecification(Expression<Func<InterviewDetails, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InterviewDetails>(expression);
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
            Log.Information("Create new InterviewDetails {@model}", model);
            InterviewDetailsResponse? Response = new();
            InterviewDetails? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (InterviewDetailsRequest)model;
            specification = new BaseSpecification<InterviewDetails>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<InterviewDetails>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                details = _mapper.Map<InterviewDetailsRequest, InterviewDetails>(Request);
                await _repositoryFactory.GetRepository<InterviewDetails>().AddAsync(details);

                Response = _mapper.Map<InterviewDetails, InterviewDetailsResponse>(details);
                Log.Information("InterviewDetails created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting InterviewDetails with id {@id}", id);
            InterviewDetailsResponse? Response = new();
            InterviewDetails? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<InterviewDetails>(expression);
            var existingdetail = _repositoryFactory.GetRepository<InterviewDetails>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingdetail.IsNullOrAny())
            {
                details = existingdetail?.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<InterviewDetails>().UpdateAsync(details);

                Response = _mapper.Map<InterviewDetails, InterviewDetailsResponse>(details);
                Log.Information("Deleted InterviewDetails response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InterviewDetailsResponse> Response = new();
            List<InterviewDetails> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InterviewDetails(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InterviewDetails>().CountAsync(expression);
            Log.Information(" Interview Details Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<InterviewDetails>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<InterviewDetails>, List<InterviewDetailsResponse>>(details);
                    Log.Information("List of Interview Details Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update InterviewDetails {@model}", model);
            InterviewDetailsResponse? Response = new();
            InterviewDetails? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            InterviewDetailsRequest Request = (InterviewDetailsRequest)model;
            specification = new BaseSpecification<InterviewDetails>(expression);
            var existingDetails = _repositoryFactory.GetRepository<InterviewDetails>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails?.FirstOrDefault();
                details.HiringInitiativeId = Request.hiringInitiativeId;
                details.JobId = Request.jobId;
                details.JobClass = Request.jobClass;
                details.FirstName = Request.firstName;
                details.MiddleName = Request.middleName;
                details.LastName = Request.lastName;
                details.Experience = Request.experience;
                details.Date = Request.date;
                details.Time = Request.time;
                details.Interviewer = Request.interviewer;
                details.Status = Request.status;
                details.SelectionStatus = Request.selectionStatus;
                details.Notes = Request.notes;
                if (await _repositoryFactory.GetRepository<InterviewDetails>().UpdateAsync(details))
                {
                    Response = _mapper.Map<InterviewDetails, InterviewDetailsResponse>(details);
                    Log.Information("Updated InterviewDetails Response {@Response}", Response);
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
                Entity = details,
                EntityResponse = Response
            };
        }
    }
}
