using AutoMapper;
using Naava.Application.DTO.AttendanceReport;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PunchClock;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class AttendanceReportService : IAttendanceReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IEmployeeDetailService _employeeDetailService;
        private readonly IPunchClockService _punchClockService;
        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Attendance Report already exists";
        private const string DoesNotExistStr = "Attendance Report does not exist";


        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion


        public AttendanceReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IEmployeeDetailService employeeDetailService, IPunchClockService punchClockService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _employeeDetailService = employeeDetailService;
            _punchClockService = punchClockService;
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
            List<AttendanceReportResponse> attendanceReportResponse = new List<AttendanceReportResponse>();
            var punchClock = (List<PunchClockResponse>)(await _punchClockService.GetAsync(filterCondition)).APIResponse.data;
            DateTime currentDate = DateTime.Now.Date;
            var currentDatePunch = punchClock.Where(p => p.clockIn.Date >= currentDate).ToList();
            var punchesByEmployee = currentDatePunch.GroupBy(punch => punch.EmployeeId);

            if (punchesByEmployee.IsNullOrAny())
            {
                foreach (var punchGroup in punchesByEmployee)
                {
                    var sorted = punchGroup.OrderBy(p => p.clockIn).ToList();
                    var firstPunch = sorted.First();
                    var lastPunch = sorted.Last();

                    TimeSpan totalHours = lastPunch.clockOut - firstPunch.clockIn;

                    AttendanceReportResponse att = new AttendanceReportResponse();
                    TimeSpan time = totalHours;
                    att.TotalHours = time.ToString(@"hh\:mm\:ss");
                    att.ClockIn = firstPunch.clockIn;
                    att.ClockOut = lastPunch.clockOut;
                    var latestClockIn = sorted.Last(p => p.clockIn == sorted.Max(x => x.clockIn));
                    att.PunchClock = sorted;

                    TimeSpan fixedHours = TimeSpan.FromHours(8);
                    TimeSpan time1 = totalHours - fixedHours;
                    TimeSpan tt = time1;
                    att.ExcessShortFallTime = tt.ToString(@"hh\:mm\:ss");
                    Log.Information($"ExcessShortFallTime : {att.ExcessShortFallTime}");
                    if (totalHours >= fixedHours)
                    {
                        att.AtendanceStatus = "P";
                        Log.Information($"AtendanceStatus: {att.AtendanceStatus}");
                    }
                    else
                    {
                        att.AtendanceStatus = "A";
                        Log.Information($"AtendanceStatus: {att.AtendanceStatus}");
                    }

                    attendanceReportResponse.Add(att);
                    Log.Information("Get the AttendanceReportResponse{@attendanceReportResponse}", attendanceReportResponse);
                }
                var entityResponseModel = new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(attendanceReportResponse.ToList()),
                    Entity = null,
                    EntityResponse = attendanceReportResponse.ToList()
                };
                return entityResponseModel;
            }
            else
            {
                var entityResponseModel = new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(attendanceReportResponse.ToList()),
                    Entity = null,
                    EntityResponse = null
                };
                return entityResponseModel;
            }
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
