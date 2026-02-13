using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsurancePlan;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class InsurancePlanService : IInsurancePlanService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IStorageService _storageService;
        private readonly IMapper _mapper;
        private BaseSpecification<InsurancePlan> specification;
        private Expression<Func<InsurancePlan, bool>> expression;
        private const string AlreadyExistsStr = "Insurance Plan already exists";
        private const string DoesNotExistStr = "Insurance Plan does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public InsurancePlanService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Insurance Plan {@model}", model);
            InsurancePlanResponse? insurancePlanResponse = new();
            InsurancePlan? insurancePlan = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var blobMessage = string.Empty;
            InsurancePlanRequest insurancePlanRequest = (InsurancePlanRequest)model;
            specification = new BaseSpecification<InsurancePlan>(expression);
            ClinicalPOllicyBulletinfile clinical = new();
            var existingPlan = _repositoryFactory.GetRepository<InsurancePlan>().Find(specification).Where(x => x.Id == insurancePlanRequest.id).ToList();
            if (!existingPlan.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                insurancePlan = existingPlan.FirstOrDefault();
                var filename = JsonSerializer.Deserialize<ClinicalPOllicyBulletinfile>(insurancePlan.ClinicalPOllicyBulletin);
                clinical = filename;
                if (insurancePlanRequest.ClinicalPOllicyBulletin.Url != null)
                {
                    var file = JsonSerializer.Deserialize<FileDetails>(filename.fileinfo);
                    if (file.Url != null)
                    {
                        var result = await _storageService.DeleteDocumentAsync(file.Name);
                        if (result == "200")
                        {
                            var uploadfile = await _storageService.UploadFile(insurancePlanRequest.ClinicalPOllicyBulletin.Url.formFile);
                            _mapper.Map(insurancePlanRequest, insurancePlan);
                            if (uploadfile.Url != null)
                            {
                                file.Format = uploadfile.Format;
                                file.Name = uploadfile.Name;
                                file.Url = uploadfile.Url;
                                file.Type = insurancePlanRequest.ClinicalPOllicyBulletin.Url.type;
                                clinical.value = insurancePlanRequest.ClinicalPOllicyBulletin.Value;
                                clinical.fileinfo = JsonSerializer.Serialize(file);
                                blobMessage = $"Updated File{file.Name}";

                            }
                            else
                            {
                                blobMessage = $"Failed to Upload {file.Name} file";
                                Log.Information("Failed to upload {file.Name} file", insurancePlanResponse);
                            }
                        }
                    }
                }
                _mapper.Map(insurancePlanRequest, insurancePlan);
                clinical.value = insurancePlanRequest.ClinicalPOllicyBulletin.Value;
                insurancePlan.ClinicalPOllicyBulletin = JsonSerializer.Serialize(clinical);
                if (await _repositoryFactory.GetRepository<InsurancePlan>().UpdateAsync(insurancePlan))
                {
                    insurancePlanResponse = _mapper.Map<InsurancePlan, InsurancePlanResponse>(insurancePlan);
                    insurancePlanResponse.clinicalPOllicyBulletin.fileinfo = blobMessage;
                    Log.Information("updated Insuranceplan Response  {@Response}", insurancePlanResponse);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insurancePlanResponse, message),
                Entity = insurancePlan,
                EntityResponse = insurancePlanResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Insurance Plan {@model}", model);
            InsurancePlanResponse? insurancePlanResponse = new();
            InsurancePlan? insurancePlan = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails? file = new();
            ClinicalPOllicyBulletinfile? newData = new();

            specification = new BaseSpecification<InsurancePlan>(expression);
            var insurancePlanRequest = (InsurancePlanRequest)model;
            var existinsurancePlan = await _repositoryFactory.GetRepository<InsurancePlan>().Find(specification).Where(x => x.Id == insurancePlanRequest.id).CountAsync();
            if (existinsurancePlan != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                var result = await _storageService.UploadFile(insurancePlanRequest.ClinicalPOllicyBulletin.Url.formFile);
                insurancePlan = _mapper.Map<InsurancePlanRequest, InsurancePlan>(insurancePlanRequest);
                if (result.Url != null)
                {
                    file.Format = result.Format;
                    file.Name = result.Name;
                    file.Url = result.Url;
                    insurancePlan.ClinicalPOllicyBulletin = JsonSerializer.Serialize(file);
                    newData.value = insurancePlanRequest.ClinicalPOllicyBulletin.Value;
                    newData.fileinfo = JsonSerializer.Serialize(file);
                    insurancePlan.ClinicalPOllicyBulletin = JsonSerializer.Serialize(newData);
                    await _repositoryFactory.GetRepository<InsurancePlan>().AddAsync(insurancePlan);
                    insurancePlanResponse = _mapper.Map<InsurancePlan, InsurancePlanResponse>(insurancePlan);
                    insurancePlanResponse.clinicalPOllicyBulletin.value = insurancePlanRequest.ClinicalPOllicyBulletin.Value;
                    insurancePlanResponse.clinicalPOllicyBulletin.fileinfo = $"{file.Name} Uploaded Sucessfully";
                    Log.Information("PreAuthorization details Created of {@Response}", insurancePlanResponse);
                }
                else
                {
                    message = $"Failed to Upload {file.Name} file";
                    Log.Information("Failed to create Preauthorization {@Response}", insurancePlanResponse);
                };
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insurancePlanResponse, message),
                Entity = insurancePlan,
                EntityResponse = insurancePlanResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InsurancePlanResponse> insurancePlanResponses = new();
            List<InsurancePlan> insurancePlans = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InsurancePlan(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InsurancePlan>().CountAsync(expression);
            Log.Information("Insurance Plan Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                insurancePlans = _repositoryFactory.GetRepository<InsurancePlan>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (insurancePlans != null)
                {
                    insurancePlanResponses = _mapper.Map<List<InsurancePlan>, List<InsurancePlanResponse>>(insurancePlans);
                    foreach (var response in insurancePlans)
                    {
                        var document = JsonSerializer.Deserialize<ClinicalPOllicyBulletinfile>(response.ClinicalPOllicyBulletin);
                        var filedetails = JsonSerializer.Deserialize<FileDetails>(document.fileinfo);
                        //foreach (var file in insurancePlanResponses)
                        {
                            InsurancePlanResponse file = insurancePlanResponses.Where(i => i.id == response.Id).FirstOrDefault();
                            file.clinicalPOllicyBulletin.fileinfo = filedetails.Name;
                        }

                    }
                    Log.Information("List of Insurance Plan Response {@insurancePlanResponses}", insurancePlanResponses);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insurancePlanResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = insurancePlans,
                EntityResponse = insurancePlanResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Insurance Plan with id {@id}", id);
            InsurancePlanResponse? insurancePlanResponse = new();
            InsurancePlan? insurancePlan = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<InsurancePlan>(expression);
            var existingPlan = _repositoryFactory.GetRepository<InsurancePlan>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingPlan.IsNullOrAny())
            {
                insurancePlan = existingPlan?.FirstOrDefault();
                insurancePlan.IsDeleted = true;
                await _repositoryFactory.GetRepository<InsurancePlan>().UpdateAsync(insurancePlan);

                insurancePlanResponse = _mapper.Map<InsurancePlan, InsurancePlanResponse>(insurancePlan);
                Log.Information("Deleted Insurance Plan Response {@insurancePlanResponse}", insurancePlanResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #region Private Methods
        private ISpecification<InsurancePlan> GetSpecification(Expression<Func<InsurancePlan, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InsurancePlan>(expression);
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
