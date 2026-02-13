using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Job;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Mappers;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Newtonsoft.Json;

using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class JobService : IJobService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Job> specification;
        private Expression<Func<Job, bool>> expression;
        private const string AlreadyExistsStr = "Job already exists";
        private const string DoesNotExistStr = "Job does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public JobService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Job> GetSpecification(Expression<Func<Job, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Job>(expression);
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
            Log.Information("Create new Job {@model}", model);
            JobResponse? Response = new();
            Job? job = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (JobRequest)model;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<JobRequestProfile>();
            });

            var mapper = config.CreateMapper();
            specification = new BaseSpecification<Job>(expression);
            var existingsjob = await _repositoryFactory.GetRepository<Job>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingsjob == 0)
            {
                job = _mapper.Map<JobRequest, Job>(Request);
                await _repositoryFactory.GetRepository<Job>().AddAsync(job);

                Response = _mapper.Map<Job, JobResponse>(job);
                Log.Information(" Job Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = job,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current Job with id {@id}", id);
            JobResponse? Response = new();
            Job? job = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Job>(expression);
            var existingjob = _repositoryFactory.GetRepository<Job>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingjob.IsNullOrAny())
            {
                job = existingjob?.FirstOrDefault();
                job.IsDeleted = true;
                await _repositoryFactory.GetRepository<Job>().UpdateAsync(job);

                Response = _mapper.Map<Job, JobResponse>(job);
                Log.Information("  Deleted Job Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<JobResponse> Response = new();
            List<Job> jobs = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Job(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Job>().CountAsync(expression);
            Log.Information("Job Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                jobs = _repositoryFactory.GetRepository<Job>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (jobs != null)
                {
                    Response = _mapper.Map<List<Job>, List<JobResponse>>(jobs);
                    Log.Information("List of Job Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = jobs,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Job {@model}", model);
            JobResponse? Response = new();
            Job? job = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            JobRequest Request = (JobRequest)model;
            specification = new BaseSpecification<Job>(expression);
            var existingsJob = _repositoryFactory.GetRepository<Job>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingsJob.IsNullOrAny())
            {
                job = existingsJob.FirstOrDefault();
                job.JobDescription = Request.jobDescription;
                job.NumberOfPositions = Request.numberOfPositions;
                job.NumberOfApplicants = Request.numberOfApplicants;
                job.SocialMedias = JsonConvert.SerializeObject(Request.SocialMedias);

                if (await _repositoryFactory.GetRepository<Job>().UpdateAsync(job))
                {
                    Response = _mapper.Map<Job, JobResponse>(job);
                    Log.Information("Updated Job Response {@Response}", Response);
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
                Entity = job,
                EntityResponse = Response
            };
        }
    }
}
