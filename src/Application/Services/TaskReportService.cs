using AutoMapper;
using Naava.Application.DTO.AssignTask;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TaskReport;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class TaskReportService : ITaskReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IAssignTaskService _assignTaskService;

        #endregion
        #region Consts
        private const string AlreadyExistStr = "Insurance Efficiency Report already exists";
        private const string DoesNotExistStr = "Insurance Efficiency Report does not exist";


        #endregion

        #region Private Variables
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public TaskReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IAssignTaskService assignTaskService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _assignTaskService = assignTaskService;

        }
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            var newDate = DateTime.Now;
            List<TaskReportResponse> taskReport = new List<TaskReportResponse>();
            var taskdetails = (List<AssignNaavaTaskResponse>?)(await _assignTaskService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", newDate.ToString()))).APIResponse.data;
            Log.Information("List of TaskReport {@taskdetails}", taskdetails.FirstOrDefault());
            var userTaskCount = taskdetails
                .GroupBy(t => t.User.FirstName)
                .Select(g => new
                {
                    FirstName = g.Key,
                    OpenCount = g.Count(t => t.DueDate.Date >= newDate.Date && t.Status == "Open"),
                    ClosedCount = g.Count(t => t.DueDate.Date <= newDate.Date && t.Status == "Closed" || t.DueDate.Date >= newDate.Date && t.Status == "Closed"),
                    DelayedCount = g.Count(t => t.DueDate.Date < newDate.Date && t.Status == "Open")

                }).ToList();

            foreach (var task in userTaskCount)
            {
                TaskReportResponse taskReportResponse = new();
                taskReportResponse.EmployeeName = task.FirstName;
                taskReportResponse.Open = task.OpenCount;
                taskReportResponse.Closed = task.ClosedCount;
                taskReportResponse.Delayed = task.DelayedCount;
                taskReport.Add(taskReportResponse);
            }


            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(taskReport),
                Entity = null,
                EntityResponse = taskReport
            };
            return entityResponseModel;

        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
