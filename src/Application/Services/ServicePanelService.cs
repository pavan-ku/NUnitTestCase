using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ServicePanel;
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
    public class ServicePanelService : IServicePanelService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ServicePanel> specification;
        private Expression<Func<ServicePanel, bool>> expression;

        private const string AlreadyExistsStr = "ServicePanel already exists";
        private const string DoesNotExistStr = "ServicePanel does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public ServicePanelService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update ServicePanel {@model}", model);
            ServicePanelResponse? servicePanelResponse = new();
            ServicePanel? servicePanel = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<ServicePanel>(expression);
            var message = string.Empty;
            ServicePanelRequest servicePanelRequest = (ServicePanelRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<ServicePanel>().Find(specification).Where(x => x.Id == servicePanelRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                servicePanel = existingDetails?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<ServicePanel>().UpdateAsync(servicePanel))
                {

                    servicePanelResponse = _mapper.Map<ServicePanel
                        , ServicePanelResponse>(servicePanel);
                    Log.Information("Updated ServicePanel response {@servicePanelResponse}", servicePanelResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(servicePanelResponse, message),
                Entity = servicePanel,
                EntityResponse = servicePanelResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New ServicePanel {@model}", model);

            ServicePanelResponse? servicePanelResponse = new();
            ServicePanel? servicePanel = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var servicePanelRequest = (ServicePanelRequest)model;
            string[] property = { "prospectId", "roleName" };
            string[] value = { servicePanelRequest.prospectId, servicePanelRequest.roleName };
            string[] type = new string[] { "e" };
            int[] combination = new int[] { 1 };
            specification = new BaseSpecification<ServicePanel>(expression);
            var existingDetails = (List<ServicePanel>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(property, value, type, combination))).Entity;
            if (!existingDetails.IsNullOrAny())
            {
                servicePanel = _mapper.Map<ServicePanelRequest, ServicePanel>(servicePanelRequest);
                await _repositoryFactory.GetRepository<ServicePanel>().AddAsync(servicePanel);

                servicePanelResponse = _mapper.Map<ServicePanel, ServicePanelResponse>(servicePanel);
                Log.Information("ServicePanel Created of {@Response}", servicePanelResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(servicePanelResponse, message),
                Entity = servicePanel,
                EntityResponse = servicePanelResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ServicePanelResponse> servicePanelResponses = new();
            List<ServicePanel> servicePanels = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ServicePanel(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ServicePanel>().CountAsync(expression);
            Log.Information("ServicePanel count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                servicePanels = _repositoryFactory.GetRepository<ServicePanel>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of servicePanels from ServicePanel class {@servicePanels}", servicePanels.FirstOrDefault());

                if (servicePanels != null)
                {
                    servicePanelResponses = _mapper.Map<List<ServicePanel>, List<ServicePanelResponse>>(servicePanels);
                    Log.Information("List of ServicePanel Response {@servicePanelResponses}", servicePanelResponses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(servicePanelResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = servicePanels,
                EntityResponse = servicePanelResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete ServicePanel with id {@id}", id);
            ServicePanelResponse? servicePanelResponse = new();
            ServicePanel? servicePanel = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ServicePanel>(expression);
            var existingDevice = _repositoryFactory.GetRepository<ServicePanel>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                servicePanel = existingDevice?.FirstOrDefault();
                servicePanel.IsDeleted = true;
                await _repositoryFactory.GetRepository<ServicePanel>().UpdateAsync(servicePanel);

                servicePanelResponse = _mapper.Map<ServicePanel, ServicePanelResponse>(servicePanel);
                Log.Information("Deleted ServicePanel Response {@servicePanelResponse}", servicePanelResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<ServicePanel> GetSpecification(Expression<Func<ServicePanel, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ServicePanel>(expression);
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
