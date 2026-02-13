using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Video;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class VideoService : IVideoService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        private BaseSpecification<Video> specification;
        private Expression<Func<Video, bool>> expression;

        private const string AlreadyExistsStr = "Video already exists";
        private const string DoesNotExistStr = "Video does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;


        public VideoService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<Video>(expression);

        }

        private ISpecification<Video> GetSpecification(Expression<Func<Video, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Video>(expression);
            if (expression == null)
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

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<VideoResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<Video> videos = new();
            FileName Names = new();

            var sortField = "none";
            var sortOrder = 1;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Video(), filterCondition);
            }

            int count = await _repositoryFactory.GetRepository<Video>().CountAsync(expression);
            Log.Information("Video count {@Count}", count);

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                videos = (_repositoryFactory.GetRepository<Video>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();
                Log.Information("List of videos from Video {@videos}", videos.FirstOrDefault());

                if (videos != null)
                {
                    foreach (var response in videos)
                    {
                        var document = JsonSerializer.Deserialize<List<FileDetails>>(response.VideoFiles);
                        List<FileName> names = new();
                        if (document[0].Type == FileTypeEnum.ThumbNail)
                        {
                            FileName name = new();
                            var Content = await _storageService.DowloadDocumentByUri(document[0].Url);
                            name.Content = Content;
                            name.Name = document[0].Name;
                            name.Format = document[0].Format;
                            names.Add(name);
                        }
                        if (document[1].Type == FileTypeEnum.Video)
                        {
                            FileName name = new();
                            name.Name = document[1].Name;
                            names.Add(name);
                        }

                        response.VideoFiles = JsonSerializer.Serialize(names);
                        Response = _mapper.Map<List<Video>, List<VideoResponse>>(videos);
                    }

                    Log.Information("List of Response from Video  {@Response}", Response.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = videos,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new Video {@model}", model);
            VideoFileResponse? Response = new();
            expression = v => v.IsDeleted != true;
            Video? videos = new();

            specification = new BaseSpecification<Video>(expression);
            var message = string.Empty;
            List<FileDetails> files = new();
            var Request = (VideoRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<Video>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails != 0)
            {
                message = AlreadyExistsStr;
            }

            else
            {
                foreach (var video in Request.VideoFiles)
                {
                    var result = await _storageService.UploadFile(video.formFile);

                    if (result.Url != null)
                    {
                        FileDetails file = new();
                        file.Format = result.Format;
                        file.Name = result.Name;
                        file.Url = result.Url;
                        file.Type = video.type;
                        files.Add(file);
                    }
                }

                videos = _mapper.Map<VideoRequest, Video>(Request);
                videos.VideoFiles = JsonSerializer.Serialize(files);
                await _repositoryFactory.GetRepository<Video>().AddAsync(videos);
                Response = _mapper.Map<Video, VideoFileResponse>(videos);
                Response.VideoFiles = $"Video Updated Sucessfully";
                Log.Information("Video Created of {@Response}", Response);
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = videos,
                EntityResponse = Response
            };

            return entityResponseModel;
        }

        #region NotImplemented

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();

            //return true;
        }

        #endregion

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Video  {@model}", model);
            VideoFileResponse? Response = new();
            expression = v => v.IsDeleted != true;
            Video? video = new();

            specification = new BaseSpecification<Video>(expression);
            var message = string.Empty;
            VideoRequest Request = (VideoRequest)model;
            List<FileDetails> files = new();

            var existingVideo = _repositoryFactory.GetRepository<Video>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (!existingVideo.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                video = existingVideo?.FirstOrDefault();
                var videoFiles = video.VideoFiles;
                if (Request.VideoFiles.IsNullOrAny())
                {
                    var filename = JsonSerializer.Deserialize<List<FileDetails>>(video.VideoFiles);
                    foreach (var file in filename.GetNonNullArray())
                    {
                        await _storageService.DeleteDocumentAsync(file.Name);
                    }

                    foreach (var document in Request.VideoFiles)
                    {
                        FileDetails file = new();
                        var result = await _storageService.UploadFile(document.formFile);
                        file.Name = result.Name;
                        file.Format = result.Format;
                        file.Url = result.Url;
                        file.Type = document.type;
                        files.Add(file);
                    }

                    videoFiles = JsonSerializer.Serialize(files);
                }
                video = _mapper.Map<VideoRequest, Video>(Request);

                video.VideoFiles = videoFiles;
                if (await _repositoryFactory.GetRepository<Video>().UpdateAsync(video))
                {
                    Response = _mapper.Map<Video, VideoFileResponse>(video);
                    Response.VideoFiles = "File got Update";
                    Log.Information("Updated Video Response {@Response}", Response);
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
                Entity = video,
                EntityResponse = Response
            };
        }

        public async Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading  Video Document of {@Id}", Id);
            FileDetails file = new();
            expression = v => v.IsDeleted != true;

            specification = new BaseSpecification<Video>(expression);
            var videos = (_repositoryFactory.GetRepository<Video>().Find(x => x.Id == Id)).FirstOrDefault();
            var offer = JsonSerializer.Deserialize<List<FileDetails>?>(videos.VideoFiles);

            foreach (var document in offer.GetNonNullArray())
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
