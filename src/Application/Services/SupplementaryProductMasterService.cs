using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SupplementaryProductMaster;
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
    public class SupplementaryProductMasterService : ISupplementaryProductMasterService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<SupplementaryProductMaster, bool>> expression;
        private BaseSpecification<SupplementaryProductMaster> specification;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "Supplementary Product Master exists";
        private const string DoesNotExistStr = "Supplementary Product Master does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SupplementaryProductMasterService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storagesrvice)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storagesrvice;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);

        }

        private ISpecification<SupplementaryProductMaster> GetSpecification(Expression<Func<SupplementaryProductMaster, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            specification.IncludeExp = p => p.Include(o => o.Vendors);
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
            Log.Information("Create new SupplementaryProductMaster {@model}", model);
            SupplementaryProductMasterResponse? Response = new();
            SupplementaryProductMaster? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails file = new();
            var Request = (SupplementaryProductMasterRequest)model;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                var result = await _storageService.UploadFile(Request.Picture.formFile);
                services = _mapper.Map<SupplementaryProductMasterRequest, SupplementaryProductMaster>(Request);
                if (result.Url != null)
                {

                    file.Format = result.Format;
                    file.Name = result.Name;
                    file.Url = result.Url;
                    file.Type = Request.Picture.type;
                    services.Picture = JsonSerializer.Serialize(file);
                    await _repositoryFactory.GetRepository<SupplementaryProductMaster>().AddAsync(services);

                    Response = _mapper.Map<SupplementaryProductMaster, SupplementaryProductMasterResponse>(services);
                    Response.Picture = $"{file.Name} Uploaded SucessFully";
                    Log.Information("SupplementaryProductMaster details Created of {@Response}", Response);
                }
                else
                {
                    message = $"Failed to Upload {file.Name} file";
                    Log.Information("Failed to create SupplementaryProductMaster {@Response}", Response);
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
            List<SupplementaryProductMasterResponse> Response = new();
            List<SupplementaryProductMaster> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SupplementaryProductMaster(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SupplementaryProductMaster>().CountAsync(expression);
            Log.Information("SupplementaryProductMaster count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of SupplementaryProductMaster details {@details}", details.FirstOrDefault());

                if (details != null)
                {
                    Response = _mapper.Map<List<SupplementaryProductMaster>, List<SupplementaryProductMasterResponse>>(details);
                    foreach (var response in Response)
                    {
                        var document = JsonSerializer.Deserialize<FileDetails>(response.Picture);
                        response.Picture = document?.Name;
                    }
                    Log.Information("List of SupplementaryProductMaster Response {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update SupplementaryProductMaster {@model}", model);
            SupplementaryProductMasterResponse? Response = new();
            SupplementaryProductMaster? details = new();
            var message = string.Empty;
            var blobMessage = string.Empty;
            expression = v => v.IsDeleted != true;
            FileDetails file = new();
            SupplementaryProductMasterRequest Request = (SupplementaryProductMasterRequest)model;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingDetails.IsNullOrAny())
            {
                message = "Supplementary Product Master  not found";
            }
            else
            {
                details = existingDetails.FirstOrDefault();
                var doc = details.Picture;
                if (Request.Picture != null)
                {
                    var filename = JsonSerializer.Deserialize<FileDetails>(details.Picture);
                    if (filename?.Name != null)
                    {
                        var result = await _storageService.DeleteDocumentAsync(filename.Name);
                        if (result == "200")
                        {
                            var uploadfile = await _storageService.UploadFile(Request.Picture.formFile);
                            _mapper.Map(Request, details);
                            if (uploadfile.Url != null)
                            {
                                file.Format = uploadfile.Format;
                                file.Url = uploadfile.Url;
                                file.Name = uploadfile.Name;
                                file.Type = Request.Picture.type;
                                doc = JsonSerializer.Serialize(file);

                                Response.Picture = $"Replaced the {file.Name}";
                                Log.Information("SupplementaryProductMaster  updated {@Response}", Response);
                            }
                        }
                    }
                }
                _mapper.Map(Request, details);
                details.Picture = doc;
                if (await _repositoryFactory.GetRepository<SupplementaryProductMaster>().UpdateAsync(details))
                {
                    Response = _mapper.Map<SupplementaryProductMaster, SupplementaryProductMasterResponse>(details);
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
            Log.Information("Delete SupplementaryProductMaster with id {@id}", id);

            SupplementaryProductMasterResponse Response = new();
            SupplementaryProductMaster details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<SupplementaryProductMaster>().UpdateAsync(details);
                Response = _mapper.Map<SupplementaryProductMaster, SupplementaryProductMasterResponse>(details);
                Log.Information("Deleted SupplementaryProductMaster Response {@Response}", Response);

            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }

        public async Task<FileDetails> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading  SupplementaryProductMaster Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            var existingshift = _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(specification).Where(x => x.Id == Id).ToList();
            foreach (var document in existingshift)
            {
                var dwnfile = JsonSerializer.Deserialize<FileDetails>(document.Picture);
                file.Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
                file.Name = dwnfile.Name;
                file.Format = dwnfile.Format;
            }
            return file;
        }

        public async Task<string> GetFileContentAsync(int Id, string fileName)
        {
            Log.Information("Downloading  SupplementaryProductMaster Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<SupplementaryProductMaster>(expression);
            var existingshift = _repositoryFactory.GetRepository<SupplementaryProductMaster>().Find(specification).Where(x => x.Id == Id).ToList();
            try
            {
                foreach (var document in existingshift)
                {
                    var dwnfile = JsonSerializer.Deserialize<FileDetails>(document.Picture);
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
