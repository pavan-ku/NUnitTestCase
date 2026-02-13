using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsurerDatabase;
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
    public class InsurerDatabaseService : IInsurerDatabaseService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "Insurer DataBase already exists";
        private const string DoesNotExistStr = "Insurer DataBase service does not exist";

        private BaseSpecification<InsurerDatabase> specification;
        private Expression<Func<InsurerDatabase, bool>> expression;


        private int pageSize = 10;
        private int pageNumber = 0;
        public InsurerDatabaseService(IRepositoryFactory repositoryFactory, IMapper mapper, IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<InsurerDatabase>(expression);

        }
        private ISpecification<InsurerDatabase> GetSpecification(Expression<Func<InsurerDatabase, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InsurerDatabase>(expression);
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
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Insurer Database {@model}", model);
            InsurerDatabaseResponse? Response = new();
            InsurerDatabase? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails file = new();
            var Request = (InsurerDatabaseRequest)model;
            specification = new BaseSpecification<InsurerDatabase>(expression);
            var existingDatabase = await _repositoryFactory.GetRepository<InsurerDatabase>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDatabase != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                var result = await _storageService.UploadFile(Request.SignedContract.formFile);
                services = _mapper.Map<InsurerDatabaseRequest, InsurerDatabase>(Request);
                if (result.Url != null)
                {

                    file.Format = result.Format;
                    file.Name = result.Name;
                    file.Url = result.Url;
                    file.Type = Request.SignedContract.type;
                    services.SignedContract = JsonSerializer.Serialize(file);
                    await _repositoryFactory.GetRepository<InsurerDatabase>().AddAsync(services);

                    Response = _mapper.Map<InsurerDatabase, InsurerDatabaseResponse>(services);
                    Response.SignedContract = $"{file.Name} Uploaded SucessFully";
                    Log.Information("Insurer DataBase  Created of {@Response}", Response);
                }
                else
                {
                    message = $"Failed to Upload {file.Name} file";
                    Log.Information("Failed to create InsureerDataBase {@Response}", Response);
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


        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InsurerDatabaseResponse> Response = new();
            List<InsurerDatabase> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InsurerDatabase(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InsurerDatabase>().CountAsync(expression);
            Log.Information("Insurer Database Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<InsurerDatabase>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<InsurerDatabase>, List<InsurerDatabaseResponse>>(details);
                    foreach (var response in Response)
                    {
                        var document = JsonSerializer.Deserialize<FileDetails>(response.SignedContract);
                        response.SignedContract = document.Name;
                    }
                    Log.Information("List of Insurer Database Response  {@Response}", Response);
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
            Log.Information("Update Insurer Database {@model}", model);
            InsurerDatabaseResponse? Response = new();
            InsurerDatabase? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var blobMessage = string.Empty;
            FileDetails file = new();
            InsurerDatabaseRequest Request = (InsurerDatabaseRequest)model;
            specification = new BaseSpecification<InsurerDatabase>(expression);
            var existingDatabase = _repositoryFactory.GetRepository<InsurerDatabase>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingDatabase.IsNullOrAny())
            {
                message = "InsurerDabase not found";
            }
            else
            {
                details = existingDatabase.FirstOrDefault();
                var doc = details?.SignedContract;
                if (Request.SignedContract != null)
                {
                    var filename = JsonSerializer.Deserialize<FileDetails>(details.SignedContract);
                    if (filename?.Name != null)
                    {
                        var result = await _storageService.DeleteDocumentAsync(filename.Name);
                        if (result == "200")
                        {
                            var uploadfile = await _storageService.UploadFile(Request.SignedContract.formFile);
                            if (uploadfile.Url != null)
                            {
                                file.Format = uploadfile.Format;
                                file.Url = uploadfile.Url;
                                file.Name = uploadfile.Name;
                                file.Type = Request.SignedContract.type;
                                _mapper.Map(Request, details);
                                doc = JsonSerializer.Serialize(file);
                                blobMessage = $"Replaced the {file.Name}";
                                Log.Information("InsurerDatabase  updated {@Response}", Response);
                            }
                        }
                    }
                }
                _mapper.Map(Request, details);
                details.SignedContract = doc;
                if (await _repositoryFactory.GetRepository<InsurerDatabase>().UpdateAsync(details))
                {
                    Response = _mapper.Map<InsurerDatabase, InsurerDatabaseResponse>(details);
                    Response.SignedContract = blobMessage;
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
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete  Insurer Database with id {@id}", id);

            InsurerDatabaseResponse Response = null;
            InsurerDatabase details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<InsurerDatabase>(expression);
            var existingDetails = _repositoryFactory.GetRepository<InsurerDatabase>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<InsurerDatabase>().UpdateAsync(details);

                Response = _mapper.Map<InsurerDatabase, InsurerDatabaseResponse>(details);
                Log.Information("Deleted  Insurer Database Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }

        public async Task<FileDetails> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading  Insurer Database Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<InsurerDatabase>(expression);
            var existingshift = (_repositoryFactory.GetRepository<InsurerDatabase>().Find(specification).Where(x => x.Id == Id)).FirstOrDefault();
            var dwnfile = JsonSerializer.Deserialize<FileDetails>(existingshift.SignedContract);
            file.Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
            file.Name = dwnfile.Name;
            file.Format = dwnfile.Format;
            return file;
        }
    }
}
