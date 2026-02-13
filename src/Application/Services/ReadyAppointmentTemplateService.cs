using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReadyAppointmentTemplate;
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
    public class ReadyAppointmentTemplateService : IReadyAppointmentTemplate
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ReadyAppointmentTemplate> specification;
        private Expression<Func<ReadyAppointmentTemplate, bool>> expression;

        private const string AlreadyExistsStr = "ReadyAppointmentTemplate already exists";
        private const string DoesNotExistStr = "ReadyAppointmentTemplate does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ReadyAppointmentTemplateService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update ReadyAppointmentTemplate {@model}", model);
            ReadyAppointmentTemplateResponse response = new();
            ReadyAppointmentTemplate readyAppointment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ReadyAppointmentTemplateRequest request = (ReadyAppointmentTemplateRequest)model;
            specification = new BaseSpecification<ReadyAppointmentTemplate>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                readyAppointment = existingDetails?.FirstOrDefault();
                _mapper.Map(request, readyAppointment);

                if (await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().UpdateAsync(readyAppointment))
                {
                    response = _mapper.Map<ReadyAppointmentTemplate, ReadyAppointmentTemplateResponse>(readyAppointment);
                    Log.Information("Updated ReadyAppointmentTemplate response {@response}", response);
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
                Entity = readyAppointment,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New ReadyAppintmentTemplate {@model}", model);

            ReadyAppointmentTemplateResponse? readyAppointment = new();
            ReadyAppointmentTemplate? ready = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (ReadyAppointmentTemplateRequest)model;
            specification = new BaseSpecification<ReadyAppointmentTemplate>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(specification).Where(x => x.Id == request.id).CountAsync();

            var existingSequenceNo = await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(specification).Where(x => x.Id == request.SequenceNumber).CountAsync();

            var queryResults = _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(GetSpecification());

            if (queryResults != null && queryResults.Count() > 0)
            {
                var maxSequence = queryResults.Max(x => x.SequenceNumber) + 1;
                request.SequenceNumber = maxSequence;
            }

            if (existingDetails == 0 && existingSequenceNo == 0)
            {
                ready = _mapper.Map<ReadyAppointmentTemplateRequest, ReadyAppointmentTemplate>(request);
                await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().AddAsync(ready);

                readyAppointment = _mapper.Map<ReadyAppointmentTemplate, ReadyAppointmentTemplateResponse>(ready);
                Log.Information("Created readyAppointment in  ReadyAppintmentTemplate{@maxSequence}", readyAppointment);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(readyAppointment, message),
                Entity = ready,
                EntityResponse = readyAppointment
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ReadyAppointmentTemplateResponse> responses = new();
            List<ReadyAppointmentTemplate> readyAppointments = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ReadyAppointmentTemplate(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().CountAsync(expression);
            Log.Information("ReadyAppintmentTemplate count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                readyAppointments = _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of readyAppointments in ReadyAppintmentTemplate {@readyAppointments}", readyAppointments.FirstOrDefault());
                if (readyAppointments != null)
                {
                    responses = _mapper.Map<List<ReadyAppointmentTemplate>, List<ReadyAppointmentTemplateResponse>>(readyAppointments);
                    Log.Information("Get the ReadyAppintmentTemplate responses {@responses}", responses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = readyAppointments,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting ReadyAppointment{@id}", id);

            ReadyAppointmentTemplateResponse? response = new();
            ReadyAppointmentTemplate? readyAppointment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ReadyAppointmentTemplate>(expression);
            var existingDevice = _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                readyAppointment = existingDevice?.FirstOrDefault();
                readyAppointment.IsDeleted = true;
                await _repositoryFactory.GetRepository<ReadyAppointmentTemplate>().UpdateAsync(readyAppointment);

                response = _mapper.Map<ReadyAppointmentTemplate, ReadyAppointmentTemplateResponse>(readyAppointment);
                Log.Information("{@response} ReadyAppintmentTemplate response deleted", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        //public async Task<string> UploadTemplate(IFormFile files)
        //{
        //    var templateUrl = "https://containers-us-west-19.railway.app:6366/railway/video";
        //    var response = new { url = templateUrl };
        //    string result = JsonConvert.SerializeObject(response);
        //    return result;
        //}



        #region Private Methods
        private ISpecification<ReadyAppointmentTemplate> GetSpecification(Expression<Func<ReadyAppointmentTemplate, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ReadyAppointmentTemplate>(expression);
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
