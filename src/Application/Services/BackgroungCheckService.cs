using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BackgroundCheck;
using Naava.Application.DTO.EntityResponse;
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
    public class BackgroungCheckService : IBackgroundCheckService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<BackgroundCheck, bool>> expression;
        private BaseSpecification<BackgroundCheck> specification;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "Backgroundcheck already exists";
        private const string DoesNotExistStr = "Backgroundcheck does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public BackgroungCheckService(IRepositoryFactory repositoryFactory,
             IMapper mapper,
             IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<BackgroundCheck>(expression);

        }

        private ISpecification<BackgroundCheck> GetSpecification(Expression<Func<BackgroundCheck, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<BackgroundCheck>(expression);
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
            Log.Information("Create new Background Check{@model}", model);
            BackgroundCheckResponse Response = new();
            BackgroundCheck backgroundCheck = new();
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (BackgroundCheckRequest)model;
            specification = new BaseSpecification<BackgroundCheck>(expression);
            var existingId = await _repositoryFactory.GetRepository<BackgroundCheck>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingId != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                _mapper.Map(Request, backgroundCheck);
                if (Request.document != null)
                {
                    var result = await _storageService.UploadFile(Request.document.formFile);
                    if (result.Url != null)
                    {
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = Request.document.type;
                        backgroundCheck.Document = JsonSerializer.Serialize(file);
                        message = $"{file.Name} Uploaded SuccessFully";
                    }
                    else
                    {
                        message = $"Failed to Upload {file.Name} file";
                        Log.Information("Failed to create BackgroundCheck {@Response}", Response);
                    }
                }
                else
                {
                    backgroundCheck.Document = JsonSerializer.Serialize(file);

                }
                await _repositoryFactory.GetRepository<BackgroundCheck>().AddAsync(backgroundCheck);

                Response = _mapper.Map<BackgroundCheck, BackgroundCheckResponse>(backgroundCheck);
                Response.document = message;
                Log.Information("BackgroundCheck details Created of {@Response}", Response);
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = backgroundCheck,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Background check with id {@id}", id);
            BackgroundCheckResponse Response = new();
            BackgroundCheck backgroundcheck = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<BackgroundCheck>(expression);
            var existingId = _repositoryFactory.GetRepository<BackgroundCheck>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingId.IsNullOrAny())
            {
                backgroundcheck = existingId.FirstOrDefault();
                backgroundcheck.IsDeleted = true;
                await _repositoryFactory.GetRepository<BackgroundCheck>().UpdateAsync(backgroundcheck);

                Response = _mapper.Map<BackgroundCheck, BackgroundCheckResponse>(backgroundcheck);
                Log.Information(" Background Check responses deleted{@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<BackgroundCheckResponse> Response = new();
            List<BackgroundCheck> backgrounds = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new BackgroundCheck(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<BackgroundCheck>().CountAsync(expression);
            Log.Information("Background Check Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                backgrounds = _repositoryFactory.GetRepository<BackgroundCheck>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (backgrounds != null)
                {
                    Response = _mapper.Map<List<BackgroundCheck>, List<BackgroundCheckResponse>>(backgrounds);
                    Log.Information("List of Background Check Responses {@Response}", Response);
                    foreach (var response in Response)
                    {
                        var document = JsonSerializer.Deserialize<FileDetails>(response.document);
                        response.document = document?.Name;
                    }
                    Log.Information("List of Background Check Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = backgrounds,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update HiringInitiatives {@model}", model);
            BackgroundCheckResponse Response = new();
            BackgroundCheck background = new();
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            BackgroundCheckRequest Request = (BackgroundCheckRequest)model;
            specification = new BaseSpecification<BackgroundCheck>(expression);
            var existinghiring = _repositoryFactory.GetRepository<BackgroundCheck>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existinghiring.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                background = existinghiring?.FirstOrDefault();
                var doc = background.Document;
                var filename = JsonSerializer.Deserialize<FileDetails>(background.Document);
                if (Request.document != null)
                {
                    if (filename.Name != null)
                    {
                        var result = await _storageService.DeleteDocumentAsync(filename.Name);
                        if (result == "200")
                        {
                            var uploadfile = await _storageService.UploadFile(Request.document.formFile);
                            if (uploadfile.Url != null)
                            {
                                file.Format = uploadfile.Format;
                                file.Url = uploadfile.Url;
                                file.Name = uploadfile.Name;
                                file.Type = Request.document.type;
                                doc = JsonSerializer.Serialize(file);

                                message = $"Updated File{file.Name}";
                                Log.Information("updated BackgroundCheck Response  {@Response}", Response);
                            }
                            else
                            {
                                message = $"Failed to Upload {file.Name} file";
                                Log.Information("Failed to update BackgroundCheck {@Response}", Response);
                            }
                        }
                    }
                }
                _mapper.Map(Request, background);
                background.Document = doc;
                if (await _repositoryFactory.GetRepository<BackgroundCheck>().UpdateAsync(background))
                {
                    Response = _mapper.Map<BackgroundCheck, BackgroundCheckResponse>(background);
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
                Entity = background,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading  BackgroundCheck Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true && v.Id == Id;
            var Bck_Check = (_repositoryFactory.GetRepository<BackgroundCheck>().Find(GetSpecification(expression))).FirstOrDefault();
            var dwnfile = JsonSerializer.Deserialize<FileDetails>(Bck_Check.Document);
            file.Content = await _storageService.DowloadDocumentByUri(dwnfile?.Url);
            file.Name = dwnfile.Name;
            file.Format = dwnfile.Format;
            return file;
        }

    }
}
