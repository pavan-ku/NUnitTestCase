using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Specialitylist;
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
    public class SpecialitylistService : ISpecialitylistService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Specialitylist> specification;
        private Expression<Func<Specialitylist, bool>> expression;

        private const string AlreadyExistsStr = "Specialitylist already exists";
        private const string DoesNotExistStr = "Specialitylist does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SpecialitylistService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Specialitylist> GetSpecification(Expression<Func<Specialitylist, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Specialitylist>(expression);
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

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Specialitylist Values {@model}", model);
            SpecialitylistResponse? Response = new();
            Specialitylist? specialitylist = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SpecialitylistRequest Request = (SpecialitylistRequest)model;
            specification = new BaseSpecification<Specialitylist>(expression);
            var existingDetail = _repositoryFactory.GetRepository<Specialitylist>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                specialitylist = existingDetail?.FirstOrDefault();
                _mapper.Map(Request, specialitylist);
                if (await _repositoryFactory.GetRepository<Specialitylist>().UpdateAsync(specialitylist))
                {
                    Response = _mapper.Map<Specialitylist, SpecialitylistResponse>(specialitylist);
                    Log.Information("Updated Specialitylist Response {@Response}", Response);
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
                Entity = specialitylist,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information($"Created Specialitylist {model}", model);
            SpecialitylistResponse? Response = new();
            Specialitylist? specialitylist = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (SpecialitylistRequest)model;
            specification = new BaseSpecification<Specialitylist>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Specialitylist>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                specialitylist = _mapper.Map<SpecialitylistRequest, Specialitylist>(Request);
                await _repositoryFactory.GetRepository<Specialitylist>().AddAsync(specialitylist);

                Response = _mapper.Map<Specialitylist, SpecialitylistResponse>(specialitylist);
                Log.Information(" Specialitylist created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = specialitylist,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SpecialitylistResponse> Response = new();
            List<Specialitylist> specialitylists = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Specialitylist(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Specialitylist>().CountAsync(expression);
            Log.Information("Specialitylist count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                specialitylists = _repositoryFactory.GetRepository<Specialitylist>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of specialitylists from Specialitylist {@specialitylists}", specialitylists.FirstOrDefault());

                if (specialitylists != null)
                {
                    Response = _mapper.Map<List<Specialitylist>, List<SpecialitylistResponse>>(specialitylists);
                    Log.Information("List of  Response from Specialitylist {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = specialitylists,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleted Specialitylist with id {@id}", id);
            SpecialitylistResponse? response = new();
            Specialitylist? specialitylist = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Specialitylist>(expression);
            var existingspecilaity = _repositoryFactory.GetRepository<Specialitylist>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingspecilaity.IsNullOrAny())
            {
                specialitylist = existingspecilaity?.FirstOrDefault();
                specialitylist.IsDeleted = true;
                await _repositoryFactory.GetRepository<Specialitylist>().UpdateAsync(specialitylist);

                response = _mapper.Map<Specialitylist, SpecialitylistResponse>(specialitylist);
                Log.Information("{@Response} QuestionnairePattern deleted ", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
    }
}
