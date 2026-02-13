using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UploadHireDocument;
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
    public class UploadHireDocumentService : IUploadHireDocumentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        private readonly ITenantService _tenantService;
        private BaseSpecification<UploadHireDocument> specification;
        private Expression<Func<UploadHireDocument, bool>> expression;

        private const string AlreadyExistsStr = "Document already exists";
        private const string DoesNotExistStr = "Document does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public UploadHireDocumentService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
        }

        private ISpecification<UploadHireDocument> GetSpecification(Expression<Func<UploadHireDocument, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UploadHireDocument>(expression);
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
            Log.Information("Create new UploadHireDocument {@model}", model);
            UploadHireDocumentResponse? Response = new();
            UploadHireDocument? services = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var Request = (UploadHireDocumentRequest)model;
            List<CretificateFileDetails> file = new();
            specification = new BaseSpecification<UploadHireDocument>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<UploadHireDocument>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails != 0)
            {
                message = AlreadyExistsStr;
            }
            else
            {
                services = _mapper.Map<UploadHireDocumentRequest, UploadHireDocument>(Request);
                foreach (var document in Request.HireDocuments)
                {
                    CretificateFileDetails files = new();
                    var result = await _storageService.UploadFile(document.File.formFile);
                    files.Name = result.Name;
                    files.Format = result.Format;
                    files.Url = result.Url;
                    files.Type = document.File.type;
                    files.IsChecked = document.IsChecked;
                    files.Status = document.Status;
                    files.Comment = document.Comment;
                    file.Add(files);
                }
                services.HireDocuments = JsonSerializer.Serialize(file);
                await _repositoryFactory.GetRepository<UploadHireDocument>().AddAsync(services);
                Response = _mapper.Map<UploadHireDocument, UploadHireDocumentResponse>(services);
                Response.HireDocuments = "files uploaded sucessfully";

                Log.Information("Uploaded Necessary Hiring Documents of {@Response}", Response);
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = services,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UploadHireDocumentFileResponse> Response = new();
            List<UploadHireDocument> details = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UploadHireDocument(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UploadHireDocument>().CountAsync(expression);
            Log.Information("UploadHireDocument count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<UploadHireDocument>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of UploadHireDocument details {@details}", details.FirstOrDefault());

                if (details != null)
                {
                    foreach (var response in details)
                    {
                        List<CretificateFileDetails> filesDoc = new();
                        var doc = JsonSerializer.Deserialize<List<CretificateFileDetails>>(response.HireDocuments);
                        foreach (var name in doc)
                        {
                            CretificateFileDetails finame = new();
                            finame.Name = name.Name;
                            finame.IsChecked = name.IsChecked;
                            finame.Status = name.Status;
                            finame.Comment = name.Comment;
                            filesDoc.Add(finame);
                            response.HireDocuments = JsonSerializer.Serialize(filesDoc);
                        }
                    }
                    Response = _mapper.Map<List<UploadHireDocument>, List<UploadHireDocumentFileResponse>>(details);

                    Log.Information("List of UploadHireDocument response {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update UploadHireDocument {@model}", model);
            UploadHireDocumentResponse? Response = new();
            UploadHireDocument? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            UploadHireDocumentRequest Request = (UploadHireDocumentRequest)model;
            List<CretificateFileDetails> files = new();
            specification = new BaseSpecification<UploadHireDocument>(expression);
            var existingDetails = _repositoryFactory.GetRepository<UploadHireDocument>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                message = "Hiring Document not found";
            }
            else
            {
                details = existingDetails?.FirstOrDefault();
                var filename = JsonSerializer.Deserialize<List<FileDetails>>(details.HireDocuments);
                foreach (var file in filename)
                {
                    await _storageService.DeleteDocumentAsync(file.Name);
                }
                foreach (var document in Request.HireDocuments)
                {
                    CretificateFileDetails docfiles = new();
                    var result = await _storageService.UploadFile(document.File.formFile);
                    docfiles.Name = result.Name;
                    docfiles.Format = result.Format;
                    docfiles.Url = result.Url;
                    docfiles.Type = document.File.type;
                    docfiles.IsChecked = document.IsChecked;
                    docfiles.Status = document.Status;
                    docfiles.Comment = document.Comment;
                    files.Add(docfiles);
                }
                details = _mapper.Map<UploadHireDocumentRequest, UploadHireDocument>(Request);
                details.HireDocuments = JsonSerializer.Serialize(files);
                if (await _repositoryFactory.GetRepository<UploadHireDocument>().UpdateAsync(details))
                {
                    Response = _mapper.Map<UploadHireDocument, UploadHireDocumentResponse>(details);
                    Response.HireDocuments = "File got Update";
                    Log.Information("Updated Hire Documents {@Response}", Response);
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

        public async Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading Document of {@Id}", Id);
            FileDetails file = new();
            var hireDocument = (_repositoryFactory.GetRepository<UploadHireDocument>().Find(c => c.Id == Id)).FirstOrDefault();
            var offer = JsonSerializer.Deserialize<List<FileDetails>?>(hireDocument.HireDocuments);
            foreach (var document in offer)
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
    }
}
