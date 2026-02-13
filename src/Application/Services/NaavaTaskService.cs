using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.NaavaTask;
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
    public class NaavaTaskService : INaavaTaskService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<NaavaTask> specification;
        private Expression<Func<NaavaTask, bool>> expression;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "Task already exists";
        private const string DoesNotExistStr = "Task does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public NaavaTaskService(IRepositoryFactory repositoryFactory,
             IMapper mapper,
            IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
        }

        private ISpecification<NaavaTask> GetSpecification(Expression<Func<NaavaTask, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<NaavaTask>(expression);

            specification.IncludeExp = p => p.Include(o => o.NaavaTaskVideo)
                                             .ThenInclude(o => o.Video)
                                             .Include(o => o.TaskForRole);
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
            Log.Information("Create new Task {@model}", model);
            NaavaTaskResponse? Response = new();
            NaavaTask? task = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (NaavaTaskRequest)model;

            List<FileDetails> files = new();
            specification = new BaseSpecification<NaavaTask>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<NaavaTask>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                foreach (var resource in Request.resources)
                {
                    var result = await _storageService.UploadFile(resource.formFile);
                    if (result.Url != null)
                    {
                        FileDetails file = new();
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = resource.type;
                        files.Add(file);
                    }
                }
                task = _mapper.Map<NaavaTaskRequest, NaavaTask>(Request);
                task.Resources = JsonSerializer.Serialize(files);
                await _repositoryFactory.GetRepository<NaavaTask>().AddAsync(task);
                // assign video to task
                foreach (var roleId in Request.RoleId)
                {
                    TaskForRole taskForRole = new();
                    taskForRole.IsActive = true;
                    taskForRole.RoleId = roleId;
                    taskForRole.TaskId = task.Id;
                    await _repositoryFactory.GetRepository<TaskForRole>().AddAsync(taskForRole);
                }
                foreach (var videoId in Request.VideoId)
                {
                    NaavaTaskVideo taskVideo = new();
                    taskVideo.VideoId = videoId;
                    taskVideo.NaavaTaskId = task.Id;
                    taskVideo.IsActive = true;
                    await _repositoryFactory.GetRepository<NaavaTaskVideo>().AddAsync(taskVideo);
                }

                Response = _mapper.Map<NaavaTask, NaavaTaskResponse>(task);
                Response.resources = $"Files Uploaded SucessFully";
                Log.Information("Naava Task Created  {@Response}", Response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = task,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current Task with id {@id}", id);
            NaavaTaskResponse? Response = new();
            NaavaTask? task = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<NaavaTask>(expression);
            var existingDetails = _repositoryFactory.GetRepository<NaavaTask>().Find(specification).Where(x => x.Id == id).ToList();

            if (!existingDetails.IsNullOrAny())
            {
                message = DoesNotExistStr;

            }
            else
            {
                task = existingDetails?.FirstOrDefault();
                task.IsDeleted = true;
                await _repositoryFactory.GetRepository<NaavaTask>().UpdateAsync(task);

                Response = _mapper.Map<NaavaTask, NaavaTaskResponse>(task);
                Log.Information("Deleted Task Response {@Response}", Response);
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<NaavaTaskFileResponse> Response = new();
            List<NaavaTask> tasks = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new NaavaTask(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<NaavaTask>().CountAsync(expression);
            Log.Information(" Naava Task Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tasks = _repositoryFactory.GetRepository<NaavaTask>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                //foreach (var item in tasks)
                //{
                //    item.NextTask = RecursiveTaskHeirarchy(item.NextTaskId);
                //}
                if (tasks != null)
                {
                    foreach (var response in tasks)
                    {
                        List<FileName> filesDoc = new();
                        var doc = JsonSerializer.Deserialize<List<FileDetails>>(response.Resources);
                        foreach (var name in doc)
                        {
                            FileName finame = new();
                            finame.Name = name.Name;
                            filesDoc.Add(finame);
                            response.Resources = JsonSerializer.Serialize(filesDoc);
                        }
                    }
                    Response = _mapper.Map<List<NaavaTask>, List<NaavaTaskFileResponse>>(tasks);
                    Log.Information("List of current Task Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = tasks,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Task {@model}", model);
            NaavaTaskResponse? Response = new();
            NaavaTask? tasks = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            List<FileDetails> files = new();
            NaavaTaskRequest Request = (NaavaTaskRequest)model;
            specification = new BaseSpecification<NaavaTask>(expression);
            var existingDetails = _repositoryFactory.GetRepository<NaavaTask>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingDetails.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                tasks = existingDetails?.FirstOrDefault();
                var filename = JsonSerializer.Deserialize<List<FileDetails>>(tasks.Resources);
                foreach (var file in filename)
                {
                    await _storageService.DeleteDocumentAsync(file.Name);
                }
                foreach (var document in Request.resources)
                {
                    FileDetails file = new();
                    var result = await _storageService.UploadFile(document.formFile);
                    file.Name = result.Name;
                    file.Format = result.Format;
                    file.Url = result.Url;
                    file.Type = document.type;
                    files.Add(file);
                }
                tasks = _mapper.Map<NaavaTaskRequest, NaavaTask>(Request);
                tasks.Resources = JsonSerializer.Serialize(files);
                if (await _repositoryFactory.GetRepository<NaavaTask>().UpdateAsync(tasks))
                {

                    Response = _mapper.Map<NaavaTask, NaavaTaskResponse>(tasks);
                    Response.resources = "Files got Update";
                    Log.Information("Updated NaavaTask {@Response}", Response);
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
                Entity = tasks,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading  Naava Task Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true && v.Id == Id;
            specification = new BaseSpecification<NaavaTask>(expression);
            var naavaTasks = _repositoryFactory.GetRepository<NaavaTask>().Find(specification).Where(x => x.Id == Id).ToList();
            var tasks = naavaTasks?.FirstOrDefault();
            var task = JsonSerializer.Deserialize<List<FileDetails>?>(tasks.Resources);
            foreach (var document in task)
            {
                if (document.Name == filename)
                {
                    file.Content = await _storageService.DowloadDocumentByUri(document.Url);
                    file.Name = document.Name;
                    file.Format = document.Format;
                }
            }
            return file;
        }

        public async Task<string> GetFileContentAsync(int Id, string fileName)
        {
            Log.Information("Content of {@fileName}", fileName);
            FileDetails file = new();

            var existingTasks = _repositoryFactory.GetRepository<NaavaTask>().Find(specification).Where(x => x.Id == Id).ToList();
            try
            {
                foreach (var document in existingTasks)
                {
                    var dwnfile = JsonSerializer.Deserialize<List<FileDetails>>(document.Resources);
                    foreach (var taskfile in dwnfile)
                    {
                        if (taskfile.Name == fileName)
                        {
                            var Content = await _storageService.DowloadDocumentByUri(taskfile.Url);
                            return Content;
                        }
                        else
                        {
                            return "Provide Valid FileName";
                        }
                    }

                }
            }
            catch (Exception exp) { }
            return "";
        }


        NaavaTask task = new();
        public NaavaTask? RecursiveTaskHeirarchy(int? taskId)
        {
            if (taskId == null) return null;
            return _repositoryFactory.GetRepository<NaavaTask>().Find(GetSpecification()).FirstOrDefault();

        }
    }
}
