using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsurancePlan;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
using Naava.Application.DTO.VOB;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class VOBService : IVOBService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IPatientLeadStatusService _leadService;
        private readonly IStorageService _storageService;
        private readonly IPreOpbyInsuranceandCareplanService _preOpActivityInsurerCarePlan;

        private BaseSpecification<VOB> specification;
        private Expression<Func<VOB, bool>> expression;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<User> userSpecification;

        private const string AlreadyExistsStr = "VOB already exists";
        private const string DoesNotExistStr = "VOB does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public VOBService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storageService,
            IPatientLeadStatusService leadService, IPreOpbyInsuranceandCareplanService preOpActivityInsurerCarePlan)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _leadService = leadService;
            _storageService = storageService;
            _preOpActivityInsurerCarePlan = preOpActivityInsurerCarePlan;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update VOB {@model}", model);
            VOBResponse? vOBResponse = new();
            expression = v => v.IsDeleted != true;
            VOB? vOB = new();
            specification = new BaseSpecification<VOB>(expression);
            var message = string.Empty;
            VOBRequest vOBRequest = (VOBRequest)model;

            var existingPlan = _repositoryFactory.GetRepository<VOB>().Find(specification).Where(x => x.Id == vOBRequest.id).ToList();
            if (!existingPlan.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                vOB = existingPlan.FirstOrDefault();
                var filename = JsonSerializer.Deserialize<FileDetails>(vOB.ClinicalPOllicyBulletin);
                if (filename.Name != null)
                {
                    var result = await _storageService.DeleteDocumentAsync(filename.Name);
                    if (result == "200")
                    {
                        var uploadfile = await _storageService.UploadFile(vOBRequest.ClinicalPOllicyBulletin.Url.formFile);
                        if (uploadfile.Url != null)
                        {
                            filename.Format = uploadfile.Format;
                            filename.Url = uploadfile.Url;
                            filename.Name = uploadfile.Name;
                            filename.Type = vOBRequest.ClinicalPOllicyBulletin.Url.type;
                            _mapper.Map(vOBRequest, vOB);
                            if (await _repositoryFactory.GetRepository<VOB>().UpdateAsync(vOB))
                            {
                                vOBResponse = _mapper.Map<VOB, VOBResponse>(vOB);
                                vOBResponse.ClinicalPOllicyBulletin.fileinfo = $"Updated File{filename.Name}";
                                Log.Information("updated VOB Response  {@Response}", vOBResponse);
                            }
                            else
                            {
                                //Failed to Update
                                message = "Failed to Update";
                            };
                        }
                        else
                        {
                            message = $"Failed to Upload {filename.Name} file";
                            Log.Information("Failed to update VOB {@Response}", vOBResponse);
                        }
                    }
                }

            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(vOBResponse, message),
                Entity = vOB,
                EntityResponse = vOBResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new VOB {@model}", model);
            VOBResponse? vOBResponse = new();
            expression = v => v.IsDeleted != true;
            userExpression = v => v.IsDeleted != true;
            VOB? vOB = new();
            specification = new BaseSpecification<VOB>(expression);
            var message = string.Empty;
            var vOBRequest = (VOBRequest)model;
            FileDetails? file = new();
            ClinicalPOllicyBulletinfile? newData = new();
            PatientLeadStatusRequest leadRequest = new();
            var existVOB = await _repositoryFactory.GetRepository<VOB>().Find(specification).Where(x => x.Id == vOBRequest.id).CountAsync();
            if (existVOB != 0)
            {
                vOB = _mapper.Map<VOBRequest, VOB>(vOBRequest);
                await _repositoryFactory.GetRepository<VOB>().AddAsync(vOB);


                leadRequest.Status = PatientLeadStatusEnum.Hot;
                leadRequest.UserId = vOB.UserId;
                var answer = await _leadService.UpsertAsync(leadRequest);


                vOBResponse = _mapper.Map<VOB, VOBResponse>(vOB);
                Log.Information("New VOB created of {@vOBResponse}", vOBResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(vOBResponse, message),
                Entity = vOB,
                EntityResponse = vOBResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> UpsertAsync(IAuditableRequest request)
        {
            Log.Information("Create Vob {@request}", request);
            VOBResponse? Response = new();
            expression = v => v.IsDeleted != true;
            userExpression = v => v.IsDeleted != true;
            VOB? vob = new();
            specification = new BaseSpecification<VOB>(expression);
            userSpecification = new BaseSpecification<User>(userExpression);
            ClinicalPOllicyBulletinfile? newData = new();
            ClinicalPOllicyBulletinfile clinical = new();
            var message = string.Empty;
            var blobMessage = string.Empty;
            var Request = (VOBRequest)request;
            var vobservice = _repositoryFactory.GetRepository<VOB>().Find(specification).Where(x => (x.UserId == Request.UserId) && (x.InsuranceId == Request.InsuranceId)).ToList();

            var existinguser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.UserId).FirstOrDefault();
            if (existinguser == null)
            {
                message = "provide existing user";
            }
            else
            {
                if (vobservice.IsNullOrAny())
                {
                    vob = vobservice.FirstOrDefault();
                    var filename = JsonSerializer.Deserialize<ClinicalPOllicyBulletinfile>(vob.ClinicalPOllicyBulletin);
                    clinical = filename;
                    if (Request.ClinicalPOllicyBulletin.Url != null)
                    {
                        var file = JsonSerializer.Deserialize<FileDetails>(filename.fileinfo);
                        if (file.Url != null)
                        {
                            var result = await _storageService.DeleteDocumentAsync(file.Name);
                            if (result == "200")
                            {
                                var uploadfile = await _storageService.UploadFile(Request.ClinicalPOllicyBulletin.Url.formFile);
                                _mapper.Map(Request, vob);
                                if (uploadfile.Url != null)
                                {
                                    file.Format = uploadfile.Format;
                                    file.Name = uploadfile.Name;
                                    file.Url = uploadfile.Url;
                                    file.Type = Request.ClinicalPOllicyBulletin.Url.type;
                                    clinical.value = Request.ClinicalPOllicyBulletin.Value;
                                    clinical.fileinfo = JsonSerializer.Serialize(file);
                                    blobMessage = $"Updated File{file.Name}";

                                }
                                else
                                {
                                    blobMessage = $"Failed to Upload {file.Name} file";
                                    Log.Information("Failed to upload {file.Name} file", Response);
                                }
                            }
                        }
                    }
                    _mapper.Map(Request, vob);
                    clinical.value = Request.ClinicalPOllicyBulletin.Value;
                    vob.ClinicalPOllicyBulletin = JsonSerializer.Serialize(clinical);
                    await _repositoryFactory.GetRepository<VOB>().UpdateAsync(vob);

                    Response = _mapper.Map<VOB, VOBResponse>(vob);
                    Response.ClinicalPOllicyBulletin.fileinfo = blobMessage;
                }
                else
                {
                    FileDetails file = new();
                    var result = await _storageService.UploadFile(Request.ClinicalPOllicyBulletin.Url.formFile);
                    vob = _mapper.Map<VOBRequest, VOB>(Request);
                    if (result.Url != null)
                    {
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = Request.ClinicalPOllicyBulletin.Url.type;
                        newData.value = Request.ClinicalPOllicyBulletin.Value;
                        newData.fileinfo = JsonSerializer.Serialize(file);
                        vob.ClinicalPOllicyBulletin = JsonSerializer.Serialize(newData);
                        await _repositoryFactory.GetRepository<VOB>().AddAsync(vob);
                        Response = _mapper.Map<VOB, VOBResponse>(vob);
                        await ProcessVobData(vob);
                        Response.ClinicalPOllicyBulletin.value = Request.ClinicalPOllicyBulletin.Value;
                        Response.ClinicalPOllicyBulletin.fileinfo = $"{file.Name} Uploaded Sucessfully";
                        Log.Information("PreAuthorization details Created of {@Response}", Response);
                    }
                    else
                    {
                        message = $"Failed to Upload {file.Name} file";
                        Log.Information("Failed to create Preauthorization {@Response}", Response);
                    };
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = vob,
                EntityResponse = Response
            };
        }
        public async Task ProcessVobData(VOB vob)
        {
            List<PreOpbyInsuranceandCareplan> preOpObjectsToAdd = new List<PreOpbyInsuranceandCareplan>();
            var currentDate = DateTime.Now;

            if (vob.IsPrimaryCareRecommendationRequired == true)
            {
                preOpObjectsToAdd.Add(new PreOpbyInsuranceandCareplan
                {
                    VOBId = vob.Id,
                    UserId = vob.UserId,
                    MandatedBy = MandatedBy.Insurer,
                    PreOPActivitiesName = "Primary Care Recommendation",
                    DueDate = currentDate.AddDays(14)
                });
            }
            if (vob.IsCardiacCleareceRequired == true)
            {
                preOpObjectsToAdd.Add(new PreOpbyInsuranceandCareplan
                {
                    VOBId = vob.Id,
                    UserId = vob.UserId,
                    MandatedBy = MandatedBy.Insurer,
                    PreOPActivitiesName = "Cardiac Clearance ",
                    DueDate = currentDate.AddDays(14)

                });

            }
            if (vob.IsPsychEvaluationRequired == true)
            {
                preOpObjectsToAdd.Add(new PreOpbyInsuranceandCareplan
                {
                    VOBId = vob.Id,
                    UserId = vob.UserId,
                    MandatedBy = MandatedBy.Insurer,
                    PreOPActivitiesName = "Psych Evaluation",
                    DueDate = currentDate.AddDays(14)

                });
            }
            if (vob.IsSleepStudyRequired == true)
            {
                preOpObjectsToAdd.Add(new PreOpbyInsuranceandCareplan
                {
                    VOBId = vob.Id,
                    UserId = vob.UserId,
                    MandatedBy = MandatedBy.Insurer,
                    PreOPActivitiesName = "SleepStudy",
                    DueDate = currentDate.AddDays(14)

                });
            }
            if (vob.IsPrimaryCareClearenceRequired == true)
            {
                preOpObjectsToAdd.Add(new PreOpbyInsuranceandCareplan
                {
                    VOBId = vob.Id,
                    UserId = vob.UserId,
                    MandatedBy = MandatedBy.Insurer,
                    PreOPActivitiesName = "Primary Care Clearance",
                    DueDate = currentDate.AddDays(14)

                });
            }
            foreach (var preOpObject in preOpObjectsToAdd)
            {
                PreOpbyInsuranceandCareplanRequest request = new PreOpbyInsuranceandCareplanRequest
                {
                    VOBId = preOpObject.VOBId,
                    UserId = preOpObject.UserId,
                    MandatedBy = preOpObject.MandatedBy,
                    PreOPActivitiesName = preOpObject.PreOPActivitiesName,
                    DueDate = preOpObject.DueDate
                };

                await _preOpActivityInsurerCarePlan.CreateAsync(request);
            }
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<VOBResponse> vOBResponses = new();
            expression = v => v.IsDeleted != true;
            List<VOB> vOBs = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new VOB(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<VOB>().CountAsync(expression);
            Log.Information("VOB count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                vOBs = (_repositoryFactory.GetRepository<VOB>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();
                Log.Information("List of vOBs from VOB {@vOBs}", vOBs.FirstOrDefault());

                if (vOBs != null)
                {
                    foreach (var response in vOBs)
                    {
                        var document = JsonSerializer.Deserialize<ClinicalPOllicyBulletinfile>(response.ClinicalPOllicyBulletin);
                        var filedetails = JsonSerializer.Deserialize<FileDetails>(document.fileinfo);
                        foreach (var file in vOBResponses)
                        {
                            file.ClinicalPOllicyBulletin.fileinfo = filedetails.Name;
                        }
                    }
                    vOBResponses = _mapper.Map<List<VOB>, List<VOBResponse>>(vOBs);
                    Log.Information("List of Response from VOB  {@vOBResponses}", vOBResponses.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(vOBResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = vOBs,
                EntityResponse = vOBResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting VOB with ID {@id}", id);
            VOBResponse? vOBResponse = new();
            expression = v => v.IsDeleted != true;
            VOB? vOB = new();
            specification = new BaseSpecification<VOB>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<VOB>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                vOB = existingDetails?.FirstOrDefault();
                vOB.IsDeleted = true;
                await _repositoryFactory.GetRepository<VOB>().UpdateAsync(vOB);

                vOBResponse = _mapper.Map<VOB, VOBResponse>(vOB);
                Log.Information("Deleted VOB Response  {@vOBResponse}", vOBResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<VOB> GetSpecification(Expression<Func<VOB, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<VOB>(expression);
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
