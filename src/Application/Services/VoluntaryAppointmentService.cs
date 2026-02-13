using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.VoluntaryAppointment;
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
    public class VoluntaryAppointmentService : IVoluntaryAppointment
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;

        private BaseSpecification<VoluntaryAppointment> specification;
        private Expression<Func<VoluntaryAppointment, bool>> expression;

        private const string AlreadyExistsStr = "VoluntaryAppointment already exists";
        private const string DoesNotExistStr = "VoluntaryAppointment does not exist";

        private int pageSize = 10;
        private int pageNumber = 1;

        public VoluntaryAppointmentService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update VoluntaryAppointment {@model}", model);
            VoluntaryAppointmentResponse? response = new();
            expression = v => v.IsDeleted != true;
            VoluntaryAppointment? voluntaryAppointment = new();
            specification = new BaseSpecification<VoluntaryAppointment>(expression);
            var message = string.Empty;
            VoluntaryAppointmentRequest request = (VoluntaryAppointmentRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<VoluntaryAppointment>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                voluntaryAppointment = existingDetails?.FirstOrDefault();
                _mapper.Map(request, voluntaryAppointment);
                if (await _repositoryFactory.GetRepository<VoluntaryAppointment>().UpdateAsync(voluntaryAppointment))
                {
                    response = _mapper.Map<VoluntaryAppointment, VoluntaryAppointmentResponse>(voluntaryAppointment);
                    Log.Information("Updated VoluntaryAppointment Response  {@Response}", response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = voluntaryAppointment,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New VoluntaryAppointment {@model}", model);
            VoluntaryAppointmentResponse? response = new();
            expression = v => v.IsDeleted != true;
            VoluntaryAppointment? voluntaryAppointment = new();
            specification = new BaseSpecification<VoluntaryAppointment>(expression);
            var message = string.Empty;
            var request = (VoluntaryAppointmentRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<VoluntaryAppointment>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails != 0)
            {
                voluntaryAppointment = _mapper.Map<VoluntaryAppointmentRequest, VoluntaryAppointment>(request);
                await _repositoryFactory.GetRepository<VoluntaryAppointment>().AddAsync(voluntaryAppointment);

                response = _mapper.Map<VoluntaryAppointment, VoluntaryAppointmentResponse>(voluntaryAppointment);
                Log.Information("VoluntaryAppointment created of {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = voluntaryAppointment,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<VoluntaryAppointmentResponse> responses = new();
            expression = v => v.IsDeleted != true;
            List<VoluntaryAppointment> voluntaryAppointments = new();
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new VoluntaryAppointment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<VoluntaryAppointment>().CountAsync(expression);
            Log.Information(" VoluntaryAppointment count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                voluntaryAppointments = (_repositoryFactory.GetRepository<VoluntaryAppointment>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();
                Log.Information("List of  voluntaryAppointments from VoluntaryAppointment's {@voluntaryAppointments}", voluntaryAppointments.FirstOrDefault());

                if (voluntaryAppointments != null)
                {
                    responses = _mapper.Map<List<VoluntaryAppointment>, List<VoluntaryAppointmentResponse>>(voluntaryAppointments);
                    Log.Information("List of Response from VoluntaryAppointment  {@responses}", responses.FirstOrDefault());

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = voluntaryAppointments,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete VoluntaryCalls with id {@id}", id);

            VoluntaryAppointmentResponse? response = new();
            expression = v => v.IsDeleted != true;
            VoluntaryAppointment? voluntary = new();
            specification = new BaseSpecification<VoluntaryAppointment>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<VoluntaryAppointment>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                voluntary = existingDetails?.FirstOrDefault();
                voluntary.IsDeleted = true;
                await _repositoryFactory.GetRepository<VoluntaryAppointment>().UpdateAsync(voluntary);

                response = _mapper.Map<VoluntaryAppointment, VoluntaryAppointmentResponse>(voluntary);
                Log.Information("Deleted VoluntaryAppointment Response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }


            return true;
        }
        #region Private Methods
        private ISpecification<VoluntaryAppointment> GetSpecification(Expression<Func<VoluntaryAppointment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<VoluntaryAppointment>(expression);
            specification.IncludeExp = p => p.Include(o => o.BusinessAddress).Include(c => c.AppointmentSlots);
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
