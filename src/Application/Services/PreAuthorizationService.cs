using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreAuthorization;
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
    public class PreAuthorizationService : IPre_AuthorizationService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<PreAuthorization> specification;
        private Expression<Func<PreAuthorization, bool>> expression;

        private readonly IStorageService _storageService;
        private const string AlreadyExistsStr = "PreAuthorization already exists";
        private const string DoesNotExistStr = "PreAuthorization does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public PreAuthorizationService(IRepositoryFactory repositoryFactory, IMapper mapper,
           IStorageService storageService)

        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
        }

        private ISpecification<PreAuthorization> GetSpecification(Expression<Func<PreAuthorization, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PreAuthorization>(expression);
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
            Log.Information("Create PreAuthorization details {@model}", model);
            PreAuthorizationResponse? Response = new();
            PreAuthorization? pre_auth = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails file = new();
            var Request = (PreAuthorizationRequest)model;
            specification = new BaseSpecification<PreAuthorization>(expression);
            var existingsPre_auth = await _repositoryFactory.GetRepository<PreAuthorization>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingsPre_auth != 0)
            {

                message = AlreadyExistsStr;
            }
            else
            {
                var result = await _storageService.UploadFile(Request.document.formFile);
                if (result.Url != null)
                {

                    file.Format = result.Format;
                    file.Name = result.Name;
                    file.Url = result.Url;
                    file.Type = Request.document.type;
                    pre_auth.Document = JsonSerializer.Serialize(file);
                    pre_auth = _mapper.Map<PreAuthorizationRequest, PreAuthorization>(Request);
                    await _repositoryFactory.GetRepository<PreAuthorization>().AddAsync(pre_auth);

                    Response = _mapper.Map<PreAuthorization, PreAuthorizationResponse>(pre_auth);
                    Response.document = $"{file.Name} Uploaded SucessFully";
                    Log.Information("PreAuthorization details Created of {@Response}", Response);
                }
                else
                {
                    message = $"Failed to Upload {file.Name} file";
                    Log.Information("Failed to create Preauthorization {@Response}", Response);
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = pre_auth,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PreAuthorizationResponse> Response = new();
            List<PreAuthorization> pre_Auth = new();
            expression = v => v.IsDeleted != true;
            FileDetails file = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PreAuthorization(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PreAuthorization>().CountAsync(expression);
            Log.Information(" PreAuthorization Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                pre_Auth = (_repositoryFactory.GetRepository<PreAuthorization>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();

                if (pre_Auth != null)
                {
                    Response = _mapper.Map<List<PreAuthorization>, List<PreAuthorizationResponse>>(pre_Auth);
                    foreach (var response in Response)
                    {
                        var document = JsonSerializer.Deserialize<FileDetails>(response.document);
                        response.document = document.Name;
                    }
                    Log.Information("List of PreAuthorization details Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = pre_Auth,
                EntityResponse = Response
            };
        }

        #region NOTIMPLEMENTED
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current PreAuthorization {@model}", model);
            PreAuthorizationResponse Response = null;
            PreAuthorization Pre_auth = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FileDetails file = new();
            PreAuthorizationRequest Request = (PreAuthorizationRequest)model;
            specification = new BaseSpecification<PreAuthorization>(expression);
            var existingshift = _repositoryFactory.GetRepository<PreAuthorization>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingshift.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                Pre_auth = existingshift.FirstOrDefault();
                var filename = JsonSerializer.Deserialize<FileDetails>(Pre_auth.Document);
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
                            Pre_auth.Document = JsonSerializer.Serialize(file);
                            Pre_auth.AuthorizationNumber = Request.authorizationNumber;
                            Pre_auth.ValidThroughDate = Request.validThroughDate;
                            if (await _repositoryFactory.GetRepository<PreAuthorization>().UpdateAsync(Pre_auth))
                            {
                                Response = _mapper.Map<PreAuthorization, PreAuthorizationResponse>(Pre_auth);
                                Response.document = $"Replaced the {file.Name}";
                                Log.Information("PreAuthorization Response updated {@Response}", Response);
                            }
                            else
                            {
                                //Failed to Update
                                message = "Failed to Update";
                            };
                        }
                    }
                }

            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = Pre_auth,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading  PreAuthorization Document of {@Id}", Id);
            FileDetails file = new();
            var existingshift = (_repositoryFactory.GetRepository<PreAuthorization>().Find(x => x.Id == Id)).FirstOrDefault();
            var dwnfile = JsonSerializer.Deserialize<FileDetails>(existingshift.Document);
            file.Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
            file.Name = dwnfile.Name;
            file.Format = dwnfile.Format;
            return file;
        }

        ////  public async Task<FileDetails> GetFileContentAsync(int Id, string fileName)
        //  {
        //      Log.Information("Downloading  PreAuthorization Document of {@Id}", Id);
        //      FileDetails file = new();
        //      var existingshift = (List<PreAuthorization>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, Id.ToString()))).Entity;
        //      try
        //      {
        //          foreach (var document in existingshift)
        //          {
        //              var dwnfile = JsonSerializer.Deserialize<FileDetails>(document.Document);
        //              if (dwnfile.Name == fileName)
        //              {
        //                  var Content = await _storageService.DowloadDocumentByUri(dwnfile.Url);
        //                  file.Content=Content;
        //                  file.Name = dwnfile.Name;
        //                  file.Format = dwnfile.Format;
        //                  return file;
        //              }

        //          }
        //      }
        //      catch (Exception exp) { }
        //      return null;
        //  }
        #endregion
    }
}
