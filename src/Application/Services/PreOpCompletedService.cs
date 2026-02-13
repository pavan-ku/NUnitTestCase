using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpCompleted;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class PreOpCompletedService : IPreOpCompletedService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PreOpCompleted> specification;
        private Expression<Func<PreOpCompleted, bool>> expression;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "PreOpCompleted already exists";
        private const string DoesNotExistStr = "PreOpCompleted does not exist";
        
        private int pageSize = 10;
        private int pageNumber = 0;

        public PreOpCompletedService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor, IStorageService storageservice)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageservice;
            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<PreOpCompleted> GetSpecification(Expression<Func<PreOpCompleted, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PreOpCompleted>(expression);
            specification.IncludeExp = p => p.Include(o => o.PreOpbyInsuranceandCareplan);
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
            Log.Information("Update PreOpCompleted {@model}", model);
            PreOpCompletedResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PreOpCompleted? preopCompleted = new();
            List<FileDetails> files = new();
            specification = new BaseSpecification<PreOpCompleted>(expression);
            var message = string.Empty;
            PreOpCompletedRequest Request = (PreOpCompletedRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<PreOpCompleted>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                preopCompleted = existingDetails?.FirstOrDefault();
                var document = preopCompleted.UploadDocument;
                if(Request.UploadDocument.IsNullOrAny())
                {
                    var filenames = JsonSerializer.Deserialize<List<FileDetails>>(preopCompleted.UploadDocument);
                    for(var i=0; i<filenames.Count; i++)
                    {
                        if (Request.UploadDocument[i].formFile.Length>0)
                         await _storageService.DeleteDocumentAsync(filenames[i].Name);
                        else
                            files.Add(filenames[i]);
                    }
                    foreach(var doc in Request.UploadDocument.GetNonNullArray())
                    {
                        if(doc.formFile.Length>0)
                        {
                            FileDetails file = new();
                            var result = await _storageService.UploadFile(doc.formFile);
                            file.Name = result.Name;
                            file.Format = result.Format;
                            file.Url = result.Url;
                            file.Type = doc.type;
                            files.Add(file);
                        }
                      
                    }
                    document = JsonSerializer.Serialize(files);
                }
            
                _mapper.Map(Request, preopCompleted);
                preopCompleted.UploadDocument= document;
                if (await _repositoryFactory.GetRepository<PreOpCompleted>().UpdateAsync(preopCompleted))
                {
                    Response = _mapper.Map<PreOpCompleted, PreOpCompletedResponse>(preopCompleted);
                    Log.Information(" Updated PreOpCompleted Response {@Response}", Response);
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
                Entity = preopCompleted,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("create new CompletedPreOp {@model}", model);
            PreOpCompletedResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PreOpCompleted? preopCompleted = new();
            specification = new BaseSpecification<PreOpCompleted>(expression);
            List<FileDetails> files = new();
            var message = string.Empty;
            var Request = (PreOpCompletedRequest)model;
            var existingpreop = await _repositoryFactory.GetRepository<PreOpCompleted>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingpreop == 0)
            {
                foreach (var doc in Request.UploadDocument)
                {
                    var result = await _storageService.UploadFile(doc.formFile);
                    if (result.Url != null)
                    {
                        FileDetails file = new();
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = doc.type;
                        files.Add(file);
                    
                    }
                }
                preopCompleted = _mapper.Map<PreOpCompletedRequest, PreOpCompleted>(Request);
                preopCompleted.UploadDocument = JsonSerializer.Serialize(files);
                await _repositoryFactory.GetRepository<PreOpCompleted>().AddAsync(preopCompleted);
                Response = _mapper.Map<PreOpCompleted, PreOpCompletedResponse>(preopCompleted);
                Response.UploadDocument= "files uploaded sucessfully";
                Log.Information("PreOpCompleted Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = preopCompleted,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PreOpCompletedResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PreOpCompleted> preopCompleted = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PreOpCompleted(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PreOpCompleted>().CountAsync(expression);
            Log.Information(" PreOpCompleted Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                preopCompleted = _repositoryFactory.GetRepository<PreOpCompleted>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of preopcompleted from PreOpCompleted {@preopCompleted}", preopCompleted.FirstOrDefault());


                if (preopCompleted != null)
                {
                    Response = _mapper.Map<List<PreOpCompleted>, List<PreOpCompletedResponse>>(preopCompleted);
                    foreach(var response in Response)
                    {
                        List<FileName> filesDoc = new();
                        var doc = JsonSerializer.Deserialize<List<FileDetails>>(response.UploadDocument);
                        foreach (var name in doc)
                        {
                            FileName finame = new();
                            finame.Name = name.Name;
                            filesDoc.Add(finame);
                            response.UploadDocument = JsonSerializer.Serialize(filesDoc);
                        }

                    }
                    Log.Information("List of PreOpCompleted Response {@Response}", Response);

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = preopCompleted,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Comborbidity with id {@id}", id);
            PreOpCompletedResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PreOpCompleted? preopCompleted = new();
            specification = new BaseSpecification<PreOpCompleted>(expression);
            var message = string.Empty;
            var existingService = _repositoryFactory.GetRepository<PreOpCompleted>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingService.IsNullOrAny())
            {
                preopCompleted = existingService?.FirstOrDefault();
                preopCompleted.IsDeleted = true;
                await _repositoryFactory.GetRepository<PreOpCompleted>().UpdateAsync(preopCompleted);

                Response = _mapper.Map<PreOpCompleted, PreOpCompletedResponse>(preopCompleted);
                Log.Information(" Deleted Comborbidity Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading  PreAuthorization Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true && v.Id == Id;
            specification = new BaseSpecification<PreOpCompleted>(expression);
            var preopactivities= _repositoryFactory.GetRepository<PreOpCompleted>().Find(specification).Where(x=>x.Id==Id).FirstOrDefault(); 
            if(preopactivities != null) 
            {
                var activities = JsonSerializer.Deserialize<List<FileDetails>>(preopactivities.UploadDocument);
                foreach(var activity in activities)
                {
                    if(activity.Name==filename)
                    {
                        file.Content = await _storageService.DowloadDocumentByUri(activity.Url);
                        file.Name = activity.Name;
                        file.Format = activity.Format;
                    }

                }
                return file;
            }
            else
            {
                return new FileDetails
                {
                    Name = "No file found"
                };

            }
        }
    }
}