using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.NaavaTaskVideo;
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
    public class NaavaTaskVideoService : INaavaTaskVideoService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        private Expression<Func<NaavaTaskVideo, bool>> expression;
        private BaseSpecification<NaavaTaskVideo> specification;
        private const string idStr = "id";
        private int pageSize = 10;
        private int pageNumber = 1;

        public NaavaTaskVideoService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IStorageService storageService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _storageService = storageService;

            specification = new BaseSpecification<NaavaTaskVideo>(expression);
        }

        private ISpecification<NaavaTaskVideo> GetSpecification(Expression<Func<NaavaTaskVideo, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<NaavaTaskVideo>(expression);
            specification.IncludeExp = p => p.Include(s => s.NaavaTask).Include(s => s.Video);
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

        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<FileDetails> DownloadFileAsync(int Id, string filename)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<NaavaTaskVideoResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<Core.Entities.NaavaTaskVideo> tasks = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new NaavaTaskVideo(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<NaavaTaskVideo>().CountAsync(expression);
            Log.Information(" Naava Task Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tasks = (_repositoryFactory.GetRepository<NaavaTaskVideo>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();

                if (tasks != null)
                {
                    Response = _mapper.Map<List<NaavaTaskVideo>, List<NaavaTaskVideoResponse>>(tasks);
                    foreach (var response in Response)
                    {
                        var document = JsonSerializer.Deserialize<List<FileDetails>>(response.NaavaTask.resources);
                        response.NaavaTask.resources = document[0].Name + " And " + document[1].Name;
                        //var Videofile = JsonSerializer.Deserialize<List<FileDetails>>(response.Video.VideoFiles);
                        //response.Video.VideoFiles = Videofile[0].Name + " And " + Videofile[1].Name;
                    }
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

        public Task<string> GetFileContentAsync(int Id, string fileName)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
