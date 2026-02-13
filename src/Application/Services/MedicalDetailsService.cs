using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.MedicalDetails;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Mappers;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class MedicalDetailsService : IMedicalDetailsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<MedicalDetails> specification;
        private Expression<Func<MedicalDetails, bool>> expression;
        private const string AlreadyExistsStr = "Medical Detail already exists";
        private const string DoesNotExistStr = "Medical Detail does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public MedicalDetailsService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<MedicalDetails> GetSpecification(Expression<Func<MedicalDetails, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<MedicalDetails>(expression);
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
            Log.Information("Create new Medical Details {@model}", model);
            MedicalDetailsResponse? Response = new();
            MedicalDetails? medical = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (MedicalDetailsRequest)model;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MedicalDetailsMapperProfile>();
            });

            var mapper = config.CreateMapper();
            specification = new BaseSpecification<MedicalDetails>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<MedicalDetails>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                medical = _mapper.Map<MedicalDetailsRequest, MedicalDetails>(Request);
                await _repositoryFactory.GetRepository<MedicalDetails>().AddAsync(medical);

                Response = _mapper.Map<MedicalDetails, MedicalDetailsResponse>(medical);
                Log.Information("Create new Medical Details {@Response}", Response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = medical,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<MedicalDetailsResponse> Response = new();
            List<MedicalDetails> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new MedicalDetails(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<MedicalDetails>().CountAsync(expression);
            Log.Information("Get the Medical Details {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<MedicalDetails>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<MedicalDetails>, List<MedicalDetailsResponse>>(details);
                    Log.Information("Get the Medical Details {@Response}", Response);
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
            Log.Information("Update current Medical Details {@model}", model);
            MedicalDetailsResponse? medicalDetailsResponse = new();
            MedicalDetails? medical = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            MedicalDetailsRequest medicalDetailsRequest = (MedicalDetailsRequest)model;
            specification = new BaseSpecification<MedicalDetails>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MedicalDetails>().Find(specification).Where(x => (x.Id == medicalDetailsRequest.id) && (x.UserId == medicalDetailsRequest.userId)).ToList();
            if (existingDetails.Any())
            {
                if (existingDetails.IsNullOrAny())
                {
                    medical = existingDetails?.FirstOrDefault();

                    _mapper.Map(medicalDetailsRequest, medical);
                    if (await _repositoryFactory.GetRepository<MedicalDetails>().UpdateAsync(medical))
                    {

                        medicalDetailsResponse = _mapper.Map<MedicalDetails, MedicalDetailsResponse>(medical);
                        Log.Information("Update current Medical Details {@model}", model);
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
            }
            else
            {
                message = "Id and userId are out of match";
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(medicalDetailsResponse, message),
                Entity = medical,
                EntityResponse = medicalDetailsResponse
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete MedicalDetail with id {@id}", id);

            MedicalDetailsResponse? medicalDetailsResponse = new();
            MedicalDetails? medical = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<MedicalDetails>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MedicalDetails>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                medical = existingDetails?.FirstOrDefault();
                medical.IsDeleted = true;
                await _repositoryFactory.GetRepository<MedicalDetails>().UpdateAsync(medical);

                medicalDetailsResponse = _mapper.Map<MedicalDetails, MedicalDetailsResponse>(medical);
                Log.Information("Deleted MedicalDetail Response {@medicalDetailsResponse}", medicalDetailsResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
