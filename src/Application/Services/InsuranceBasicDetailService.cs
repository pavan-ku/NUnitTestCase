using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsuranceBasicDetail;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class InsuranceBasicDetailService : IInsuranceBasicDetailService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        private readonly IPatientLeadStatusService _leadService;
        private BaseSpecification<InsuranceBasicDetail> specification;
        private Expression<Func<InsuranceBasicDetail, bool>> expression;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<User> userSpecification;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private const string AlreadyExistsStr = "InsuranceBasicDetail already exists";
        private const string DoesNotExistStr = "InsuranceBasicDetail does not exist";
        private const string insuranceDetails = "InsuranceDetails.html";
        private int pageSize = 10;
        private int pageNumber = 0;
        private BaseSpecification<User> userspecification;
        private Expression<Func<User, bool>> userexpression;

        public InsuranceBasicDetailService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IPatientLeadStatusService leadService,
            IStorageService storageService, IConfiguration configuration,
            IEmailService emailService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _leadService = leadService;
            _configuration = configuration;
            _storageService = storageService;
            _emailService = emailService;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Insurance Basic Detail{@model}", model);
            InsuranceBasicDetailResponse? insuranceBasicDetailResponse = new();
            InsuranceBasicDetail? insuranceBasicDetail = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            InsuranceBasicDetailRequest insuranceBasicDetailRequest = (InsuranceBasicDetailRequest)model;
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
            var existingInsurance = _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(specification).Where(x => x.Id == insuranceBasicDetailRequest.id).ToList();

            if (existingInsurance.IsNullOrAny())
            {
                insuranceBasicDetail = existingInsurance?.FirstOrDefault();

                insuranceBasicDetail = _mapper.Map<InsuranceBasicDetailRequest, InsuranceBasicDetail>(insuranceBasicDetailRequest);
                if (await _repositoryFactory.GetRepository<InsuranceBasicDetail>().UpdateAsync(insuranceBasicDetail))
                {
                    insuranceBasicDetailResponse = _mapper.Map<InsuranceBasicDetail, InsuranceBasicDetailResponse>(insuranceBasicDetail);
                    Log.Information("Updated Insurance Basic Detail Response {@insuranceBasicDetailResponse}", insuranceBasicDetailResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insuranceBasicDetailResponse, message),
                Entity = insuranceBasicDetail,
                EntityResponse = insuranceBasicDetailResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Insurance Basic Detail{@model}", model);
            InsuranceBasicDetailResponse? Response = new();
            InsuranceBasicDetail? insuranceBasicDetail = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            userspecification = new BaseSpecification<User>(userexpression);
            userexpression = v => v.IsDeleted != true;
            List<FileDetails> files = new();
            EmailRequest emailRequest = new();
            emailRequest.Attachments = new List<IFormFile>();
            PatientLeadStatusRequest leadRequest = new();
            var insuranceBasicDetailRequest = (InsuranceBasicDetailRequest)model;
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
            var existingInsurance = await _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(specification).Where(x => x.Id == insuranceBasicDetailRequest.id).CountAsync();
            if (existingInsurance == 0)
            {
                foreach (var video in insuranceBasicDetailRequest.AttachmentsUrl)
                {
                    emailRequest.Attachments.Add(video.formFile);
                    var result = await _storageService.UploadFile(video.formFile);

                    if (result.Url != null)
                    {
                        FileDetails file = new();
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = result.Type;
                        files.Add(file);
                    }
                }
                insuranceBasicDetail = _mapper.Map<InsuranceBasicDetailRequest, InsuranceBasicDetail>(insuranceBasicDetailRequest);
                insuranceBasicDetail.AttachmentsUrl = JsonSerializer.Serialize(files);
                await _repositoryFactory.GetRepository<InsuranceBasicDetail>().AddAsync(insuranceBasicDetail);
                Response = _mapper.Map<InsuranceBasicDetail, InsuranceBasicDetailResponse>(insuranceBasicDetail);
                Response.AttachmentsUrl = $"Insurance Basic Details Updated Sucessfully";
                Log.Information("Insurance Basic Details Created of {@Response}", Response);
                var contactnumber = _configuration["contactnumber"];
                var existinguser = _repositoryFactory.GetRepository<User>().Find(userspecification).Where(a => a.Id == insuranceBasicDetailRequest.UserId).FirstOrDefault();
                Dictionary<string, object> dict = new Dictionary<string, object>
                    {
                        {"SubscriberFirstName",Response.SubscriberFirstName },
                        {"SubscriberLastName",Response.SubscriberLastName },
                        { "DOB",Response.DOB},
                        { "Employer",Response.Employer},
                        { "IDNumber",Response.IDNumber},
                        { "InsuranceName",Response.InsuranceName},
                        { "GroupNumber",Response.GroupNumber},
                        { "CustomerServicePhoneNumber",Response.CustomerServicePhoneNumber},
                        { "InsuranceType",Response.InsuranceType},
                        { "year", DateTime.UtcNow.Year },
                        { "contactnumber",contactnumber}

                    };
                Dictionary<string, string> imageDictionary = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                var filename = Path.Combine(Directory.GetCurrentDirectory(), insuranceDetails);
                if (File.Exists(filename))
                {
                    var htmlString = File.ReadAllText(filename);
                    emailRequest.ToEmail = new string[] { _configuration["PracticeEmailId"] };
                    emailRequest.Subject = "Insurance details has been submitted";
                    emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dict, htmlString);
                    var returnVal = await _emailService.SendEmailAsync(emailRequest, imageDictionary);
                    Log.Information("Sent mail", returnVal);
                }
                else
                {
                    Log.Information("Failed to read file");
                }
            }

            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = insuranceBasicDetail,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InsuranceBasicFileDetailsResponse> insuranceBasicDetailResponse = new();
            List<InsuranceBasicDetail> insuranceBasicDetails = new();
            expression = v => v.IsDeleted != true;
            FileName Names = new();
            List<FileDetails> files = new();
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InsuranceBasicDetail(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InsuranceBasicDetail>().CountAsync(expression);
            Log.Information("InsuranceBasicDetail Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                insuranceBasicDetails = _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (insuranceBasicDetails != null)
                {
                    foreach (var response in insuranceBasicDetails)
                    {
                        List<FileName> docs = new();
                        var document = JsonSerializer.Deserialize<List<FileDetails>>(response.AttachmentsUrl);
                        foreach (var doc in document)
                        {
                            FileName docName = new();
                            docName.Name = doc.Name;
                            docs.Add(docName);
                            response.AttachmentsUrl = JsonSerializer.Serialize(docs);

                        }
                    }
                    insuranceBasicDetailResponse = _mapper.Map<List<InsuranceBasicDetail>, List<InsuranceBasicFileDetailsResponse>>(insuranceBasicDetails);
                    Log.Information("List of Insurance Basic Detail Response {@insuranceBasicDetailResponse}", insuranceBasicDetailResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insuranceBasicDetailResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = insuranceBasicDetails,
                EntityResponse = insuranceBasicDetailResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete the InsuranceBasic Detail with id {@id}", id);
            InsuranceBasicDetailResponse? diagnosiscodeResponse = new();
            InsuranceBasicDetail? diagnosiscode = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
            var existingDevice = _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                diagnosiscode = existingDevice?.FirstOrDefault();
                diagnosiscode.IsDeleted = true;
                await _repositoryFactory.GetRepository<InsuranceBasicDetail>().UpdateAsync(diagnosiscode);

                diagnosiscodeResponse = _mapper.Map<InsuranceBasicDetail, InsuranceBasicDetailResponse>(diagnosiscode);
                Log.Information("Deleted InsuranceBasic Detail Response {@diagnosiscodeResponse}", diagnosiscodeResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        public async Task<EntityResponseModel> UpsertAsync(IAuditableRequest request)
        {
            Log.Information("Create InsuranceBasicDetail {@request}", request);
            InsuranceBasicDetailResponse? Response = new();
            InsuranceBasicDetail? insuranceBasic = new();
            expression = v => v.IsDeleted != true;
            List<FileDetails> files = new();
            var message = string.Empty;
            EmailRequest emailRequest = new();
            emailRequest.Attachments = new List<IFormFile>();
            var Request = (InsuranceBasicDetailRequest)request;
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
            var insuranceBasicDetails = _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(specification).Where(x => x.UserId == Request.UserId && x.InsuranceType == Request.InsuranceType).ToList();
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);
            var existinguser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.UserId).FirstOrDefault();
            if (existinguser == null)
            {
                message = "provide existing user";
            }
            else
            {
                if (insuranceBasicDetails.IsNullOrAny())
                {
                    insuranceBasic = insuranceBasicDetails.FirstOrDefault();
                    var insuranceBasicDetailsFiles = insuranceBasic.AttachmentsUrl;

                    var filename = JsonSerializer.Deserialize<List<FileDetails>>(insuranceBasic.AttachmentsUrl);

                    if (Request.AttachmentsUrl.IsNullOrAny())
                    {
                        for (var i = 0; i < filename.Count(); i++)
                        {
                            if (Request.AttachmentsUrl[i].formFile.Length > 0)
                                await _storageService.DeleteDocumentAsync(filename[i].Name);
                            else
                                files.Add(filename[i]);
                        }

                        foreach (var document in Request.AttachmentsUrl.GetNonNullArray())
                        {
                            if (document.formFile.Length > 0)
                            {
                                FileDetails file = new();
                                var result = await _storageService.UploadFile(document.formFile);
                                file.Name = result.Name;
                                file.Format = result.Format;
                                file.Url = result.Url;
                                file.Type = document.type;
                                files.Add(file);
                            }
                        }

                        insuranceBasicDetailsFiles = JsonSerializer.Serialize(files);
                    }
                    insuranceBasic = _mapper.Map<InsuranceBasicDetailRequest, InsuranceBasicDetail>(Request);

                    insuranceBasic.AttachmentsUrl = insuranceBasicDetailsFiles;
                    await _repositoryFactory.GetRepository<InsuranceBasicDetail>().UpdateAsync(insuranceBasic);
                    Response = _mapper.Map<InsuranceBasicDetail, InsuranceBasicDetailResponse>(insuranceBasic);
                    Response.AttachmentsUrl = $"File Update Successfully";
                    Log.Information("Updated Video Response {@Response}", Response);
                }
                else
                {
                    foreach (var url in Request.AttachmentsUrl)
                    {
                        emailRequest.Attachments.Add(url.formFile);
                        var result = await _storageService.UploadFile(url.formFile);

                        if (result.Url != null)
                        {
                            FileDetails file = new();
                            file.Format = result.Format;
                            file.Name = result.Name;
                            file.Url = result.Url;
                            file.Type = result.Type;
                            files.Add(file);
                        }
                    }

                    insuranceBasic = _mapper.Map<InsuranceBasicDetailRequest, InsuranceBasicDetail>(Request);
                    insuranceBasic.AttachmentsUrl = JsonSerializer.Serialize(files);
                    await _repositoryFactory.GetRepository<InsuranceBasicDetail>().AddAsync(insuranceBasic);
                    Response = _mapper.Map<InsuranceBasicDetail, InsuranceBasicDetailResponse>(insuranceBasic);
                    var fileInfo = JsonSerializer.Deserialize<List<FileDetails>>(insuranceBasic.AttachmentsUrl);
                    Response.AttachmentsUrl = $"File Created Sucessfully";
                    Log.Information("Created InsuranceBasicDetail  {@Response}", Response);
                    var contactnumber = _configuration["contactnumber"];
                    //var user = _repositoryFactory.GetRepository<User>().Find(userspecification).Where(a => a.Id == insuranceBasic.UserId).FirstOrDefault();
                    string fullName = existinguser.FirstName + (existinguser.LastName == null ? "" : existinguser.LastName);
                    Dictionary<string, object> dict = new Dictionary<string, object>
                    {
                        {"FullName", fullName},
                        {"SubscriberFirstName",Response.SubscriberFirstName },
                        {"SubscriberLastName",Response.SubscriberLastName },
                        { "DOB",Response.DOB},
                        { "Employer",Response.Employer},
                        { "IDNumber",Response.IDNumber},
                        { "InsuranceName",Response.InsuranceName},
                        { "GroupNumber",Response.GroupNumber},
                        { "CustomerServicePhoneNumber",Response.CustomerServicePhoneNumber},
                        { "InsuranceType",Response.InsuranceType},
                        { "year", DateTime.UtcNow.Year },
                        { "contactnumber",contactnumber}

                    };
                    Dictionary<string, string> imageDictionary = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                    var filename = Path.Combine(Directory.GetCurrentDirectory(), insuranceDetails);
                    if (File.Exists(filename))
                    {
                        var htmlString = File.ReadAllText(filename);
                        emailRequest.ToEmail = new string[] { _configuration["PracticeEmailId"] };
                        emailRequest.Subject = "Insurance details has been submitted";
                        emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dict, htmlString);
                        var returnVal = await _emailService.SendEmailAsync(emailRequest, imageDictionary);
                        Log.Information("Sent mail", returnVal);
                    }
                    else
                    {
                        Log.Information("Failed to read file");
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = insuranceBasic,
                EntityResponse = Response
            };
        }
        #region Private Methods
        private ISpecification<InsuranceBasicDetail> GetSpecification(Expression<Func<InsuranceBasicDetail, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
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

        public async Task<List<FileContent>> GetFileContentAsync(int Id)
        {
            Log.Information("Downloading Document of {@Id}", Id);
            List<FileContent> files = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<InsuranceBasicDetail>(expression);
            var insuranceDocument = _repositoryFactory.GetRepository<InsuranceBasicDetail>().Find(specification).Where(x => x.Id == Id).FirstOrDefault();
            var offer = JsonSerializer.Deserialize<List<FileDetails>?>(insuranceDocument.AttachmentsUrl);
            foreach (var document in offer)
            {
                FileContent file = new();
                file.Content = await _storageService.DowloadDocumentByUri(document.Url);
                file.Name = document.Name;
                files.Add(file);
            }
            return files;
        }
        #endregion
    }
}