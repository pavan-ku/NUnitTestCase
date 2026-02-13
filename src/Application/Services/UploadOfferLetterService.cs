using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UploadOfferLetter;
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
    public class UploadOfferLetterService : IUploadOfferLetterService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<UploadOfferLetter> specification;
        private Expression<Func<UploadOfferLetter, bool>> expression;
        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "Offer Letter already exists";
        private const string DoesNotExistStr = "Offer Letter does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public UploadOfferLetterService(IRepositoryFactory repositoryFactory,
             IMapper mapper,
            IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<UploadOfferLetter>(expression);

        }

        private ISpecification<UploadOfferLetter> GetSpecification(Expression<Func<UploadOfferLetter, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UploadOfferLetter>(expression);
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
            Log.Information("Create new Offer Letter {@model}", model);
            UploadOfferLetterResponse? Response = new();
            UploadOfferLetter? offerLetter = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            List<FileDetails> file = new();
            var Request = (UploadOfferLetterRequest)model;
            specification = new BaseSpecification<UploadOfferLetter>(expression);
            var existingoffer = await _repositoryFactory.GetRepository<UploadOfferLetter>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingoffer != 0)
            {
                message = AlreadyExistsStr;

            }
            else
            {
                offerLetter = _mapper.Map<UploadOfferLetterRequest, UploadOfferLetter>(Request);
                foreach (var document in Request.document)
                {
                    FileDetails files = new();
                    var result = await _storageService.UploadFile(document.formFile);
                    files.Name = result.Name;
                    files.Format = result.Format;
                    files.Url = result.Url;
                    files.Type = document.type;
                    file.Add(files);
                }
                offerLetter.Document = JsonSerializer.Serialize(file);
                await _repositoryFactory.GetRepository<UploadOfferLetter>().AddAsync(offerLetter);
                Response = _mapper.Map<UploadOfferLetter, UploadOfferLetterResponse>(offerLetter);
                Response.document = "files uploaded sucessfully";

                Log.Information("Offer letter details Created of {@Response}", Response);

            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = offerLetter,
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
            List<UploadOfferLetterFileResponse> Response = new();
            List<UploadOfferLetter> offerLetters = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UploadOfferLetter(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UploadOfferLetter>().CountAsync(expression);
            Log.Information("UploadOfferLetter count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                offerLetters = _repositoryFactory.GetRepository<UploadOfferLetter>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of offerLetters from UploadOfferLetter  {@offerLetters}", offerLetters.FirstOrDefault());
                if (offerLetters != null)
                {
                    Response = _mapper.Map<List<UploadOfferLetter>, List<UploadOfferLetterFileResponse>>(offerLetters);
                    foreach (var response in offerLetters)
                    {
                        List<FileName> filesDoc = new();
                        var doc = JsonSerializer.Deserialize<List<FileDetails>>(response.Document);
                        foreach (var name in doc)
                        {
                            FileName finame = new();
                            finame.Name = name.Name;
                            filesDoc.Add(finame);
                            response.Document = JsonSerializer.Serialize(filesDoc);
                        }
                    }
                    Log.Information("List of Response from UploadOfferLetter {@Response}", Response.FirstOrDefault());

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = offerLetters,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Offer Letter {@model}", model);
            UploadOfferLetterResponse? Response = new();
            UploadOfferLetter? offerLetter = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            List<FileDetails> files = new();
            var Request = (UploadOfferLetterRequest)model;
            specification = new BaseSpecification<UploadOfferLetter>(expression);
            var existingDetails = _repositoryFactory.GetRepository<UploadOfferLetter>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingDetails.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                offerLetter = existingDetails?.FirstOrDefault();
                var doc = offerLetter.Document;

                if (Request.document.IsNullOrAny())
                {
                    var filename = JsonSerializer.Deserialize<List<FileDetails>>(offerLetter.Document);
                    foreach (var file in filename)
                    {
                        await _storageService.DeleteDocumentAsync(file.Name);
                    }
                    foreach (var document in Request.document)
                    {
                        FileDetails file = new();
                        var result = await _storageService.UploadFile(document.formFile);
                        file.Name = result.Name;
                        file.Format = result.Format;
                        file.Url = result.Url;
                        file.Type = document.type;
                        files.Add(file);
                    }
                    doc = JsonSerializer.Serialize(files);

                }
                _mapper.Map(Request, offerLetter);

                offerLetter.Document = doc;
                if (await _repositoryFactory.GetRepository<UploadOfferLetter>().UpdateAsync(offerLetter))
                {
                    Response = _mapper.Map<UploadOfferLetter, UploadOfferLetterResponse>(offerLetter);
                    Response.document = "File got Update";
                    Log.Information("Updated UploadOfferLetter Response {@Response}", Response);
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
                Entity = offerLetter,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading  PreAuthorization Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true && v.Id == Id;
            specification = new BaseSpecification<UploadOfferLetter>(expression);
            var offerLetters = _repositoryFactory.GetRepository<UploadOfferLetter>().Find(specification).Where(x => x.Id == Id).ToList();
            var offerletter = offerLetters?.FirstOrDefault();
            if (offerletter != null)
            {
                var offer = JsonSerializer.Deserialize<List<FileDetails>>(offerletter.Document);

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
