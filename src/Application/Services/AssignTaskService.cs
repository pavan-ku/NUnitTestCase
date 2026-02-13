using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.AssignTask;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.User;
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
    public class AssignTaskService : IAssignTaskService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _UserService;
        private readonly IStorageService _storageService;
        private BaseSpecification<AssignTask> specification;
        private Expression<Func<AssignTask, bool>> expression;

        private const string AlreadyExistsStr = "Task already exists";
        private const string DoesNotExistStr = "Task does not exist";
        private const string idStr = "Id";
        private int pageSize = 10;
        private int pageNumber = 0;

        public AssignTaskService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storageService, IUserService UserService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
            _storageService = storageService;
        }

        private ISpecification<AssignTask> GetSpecification(Expression<Func<AssignTask, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<AssignTask>(expression);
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
            Log.Information($"Assign New Task: {model}");
            AssignNaavaTaskResponse? Response = new();
            AssignTask services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails file = new();
            var Request = (AssignNaavaTaskRequest)model;
            specification = new BaseSpecification<AssignTask>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<AssignTask>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDevice != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                var result = await _storageService.UploadFile(Request.UploadDocument.formFile);
                services = _mapper.Map<AssignNaavaTaskRequest, AssignTask>(Request);
                if (result.Url != null)
                {

                    file.Format = result.Format;
                    file.Name = result.Name;
                    file.Url = result.Url;
                    file.Type = Request.UploadDocument.type;
                    services.UploadDocument = JsonSerializer.Serialize(file);
                    await _repositoryFactory.GetRepository<AssignTask>().AddAsync(services);

                    Response = _mapper.Map<AssignTask, AssignNaavaTaskResponse>(services);
                    Response.UploadDocument = $"{file.Name} Uploaded SucessFully";
                    Log.Information("New Task {@Response}", Response);
                }
                else
                {
                    message = $"Failed to Upload {file.Name} file";
                    Log.Information("Failed to Assign New Task {@Response}", Response);
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = services,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Assigned Task with id {@id}", id);
            AssignNaavaTaskResponse Response = new();
            AssignTask task = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<AssignTask>(expression);
            var existingshift = _repositoryFactory.GetRepository<AssignTask>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingshift.IsNullOrAny())
            {
                task = existingshift.FirstOrDefault();
                task.IsDeleted = true;
                await _repositoryFactory.GetRepository<AssignTask>().UpdateAsync(task);

                Response = _mapper.Map<AssignTask, AssignNaavaTaskResponse>(task);
                Log.Information("Deleted Assigned Task Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AssignNaavaTaskResponse> Response = new();
            List<AssignTask> details = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AssignTask(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AssignTask>().CountAsync(expression);
            Log.Information("Assign Task Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<AssignTask>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<AssignTask>, List<AssignNaavaTaskResponse>>(details);
                    Log.Information("List of Assigned Task responses {@Response}", Response);
                    foreach (var res in Response)
                    {
                        var user = (List<UserResponse>)(await _UserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, res.AssignTo.ToString()))).APIResponse.data;
                        res.User = user.FirstOrDefault();
                        var document = JsonSerializer.Deserialize<FileDetails>(res.UploadDocument);
                        res.UploadDocument = document.Name;
                        Log.Information($"User: {res.User}");
                    }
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
            Log.Information("Update Assiged Task {@model}", model);
            AssignNaavaTaskResponse? Response = new();
            AssignTask details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var blobMessage = string.Empty;
            AssignNaavaTaskRequest Request = (AssignNaavaTaskRequest)model;
            FileDetails file = new();
            specification = new BaseSpecification<AssignTask>(expression);
            var existingDetails = _repositoryFactory.GetRepository<AssignTask>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails == null)
            {
                message = "Task not found";
            }
            else
            {
                details = existingDetails.FirstOrDefault();
                var doc = details.UploadDocument;
                if (Request.UploadDocument != null)
                {
                    var filename = JsonSerializer.Deserialize<FileDetails>(details.UploadDocument);
                    if (filename?.Name != null)
                    {
                        var result = await _storageService.DeleteDocumentAsync(filename.Name);
                        if (result == "200")
                        {
                            var uploadfile = await _storageService.UploadFile(Request.UploadDocument.formFile);
                            if (uploadfile.Url != null)
                            {
                                file.Format = uploadfile.Format;
                                file.Url = uploadfile.Url;
                                file.Name = uploadfile.Name;
                                file.Type = Request.UploadDocument.type;
                                doc = JsonSerializer.Serialize(file);
                                blobMessage = $"Replaced the {file.Name}";
                                Log.Information($"Replaced the {file.Name}", Response);
                            }
                        }
                    }
                }
                _mapper.Map(Request, details);
                details.UploadDocument = doc;
                if (await _repositoryFactory.GetRepository<AssignTask>().UpdateAsync(details))
                {
                    Response = _mapper.Map<AssignTask, AssignNaavaTaskResponse>(details);
                    Log.Information("Assign Task  updated {@Response}", Response);

                    Response.UploadDocument = blobMessage;
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };

            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadAsync(int Id)
        {
            Log.Information("Downloading  Assined Task Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<AssignTask>(expression);
            var existingTask = _repositoryFactory.GetRepository<AssignTask>().Find(specification).Where(x => x.Id == Id).ToList();
            foreach (var document in existingTask)
            {
                var dwnfile = JsonSerializer.Deserialize<FileDetails>(document.UploadDocument);
                file.Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
                file.Name = dwnfile.Name;
                file.Format = dwnfile.Format;
            }
            return file;
        }

        public async Task<string> GetFileContentAsync(int Id, string fileName)
        {
            Log.Information("Downloading  Assigned Task Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<AssignTask>(expression);
            var existingTask = _repositoryFactory.GetRepository<AssignTask>().Find(specification).Where(x => x.Id == Id).ToList();
            try
            {
                foreach (var document in existingTask)
                {
                    var dwnfile = JsonSerializer.Deserialize<FileDetails>(document.UploadDocument);
                    if (dwnfile.Name == fileName)
                    {
                        var Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
                        return Content;
                    }
                    else
                    {
                        return "Provide Valid FileName";
                    }
                }
            }
            catch (Exception exp) { }
            return "";
        }
    }
}