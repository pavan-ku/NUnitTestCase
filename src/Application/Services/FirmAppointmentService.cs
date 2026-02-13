using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.FirmAppointment;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class FirmAppointmentService : IFirmAppointmentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IUserService _UserService;
        private readonly IMapper _mapper;
        private readonly IPatientLeadStatusService _leadStatus;
        private readonly IEmailService _emailService;
        private BaseSpecification<FirmAppointment> specification;
        private BaseSpecification<Location> locationspecification;
        private Expression<Func<FirmAppointment, bool>> expression;
        private Expression<Func<Location, bool>> locationexpression;
        private BaseSpecification<User> userspecification;
        private Expression<Func<User, bool>> userexpression;
        private Expression<Func<AppointmentSlots, bool>> slotExpression;
        private BaseSpecification<AppointmentSlots> docspecification;
        private readonly IConfiguration _configuration;
        private readonly IAppointmentSlotsService _appointmentSlotsService;
        private const string AlreadyExistsStr = "Appointment already exists";
        private const string DoesNotExistStr = "Appointment does not exist";
        private const string Appointmetbookedfile = "AppoinmentBooked.html";
        private const string PatientAppFile = "Patientappointmentnotification.html";
        private int pageSize = 10;
        private int pageNumber = 0;
        public FirmAppointmentService(IRepositoryFactory repositoryFactory,
             IMapper mapper,
             IUserService UserService,
             IPatientLeadStatusService leadStatus,
             IEmailService emailService,
             IConfiguration configuration,
             IAppointmentSlotsService appointmentSlotsService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
            _leadStatus = leadStatus;
            _emailService = emailService;
            _configuration = configuration;
            _appointmentSlotsService = appointmentSlotsService;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<FirmAppointment>(expression);
        }

        private ISpecification<FirmAppointment> GetSpecification(Expression<Func<FirmAppointment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<FirmAppointment>(expression);
            specification.IncludeExp = p => p.Include(o => o.AppointmentSlots);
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
            Log.Information("Create new Appointment{@model}", model);
            FirmAppointmentResponse? Response = new();
            FirmAppointment firmAppointment = new();
            expression = v => v.IsDeleted != true;
            userexpression = v => v.IsDeleted != true;
            locationexpression = v => v.IsDeleted != true;
            slotExpression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (FirmAppointmentRequest)model;
            specification = new BaseSpecification<FirmAppointment>(expression);
            locationspecification = new BaseSpecification<Location>(locationexpression);
            docspecification = new BaseSpecification<AppointmentSlots>(slotExpression);
            userspecification = new BaseSpecification<User>(userexpression);
            slotExpression = v => v.IsDeleted != true;
            BaseSpecification<AppointmentSlots> slotSpecification = new BaseSpecification<AppointmentSlots>(slotExpression);
            var existingAppointment = await _repositoryFactory.GetRepository<FirmAppointment>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            var patient = await _repositoryFactory.GetRepository<User>().Find(userspecification).FirstOrDefaultAsync(x => x.Id == Request.PateintId);
            var selectedSlot = await _repositoryFactory.GetRepository<AppointmentSlots>().Find(slotSpecification).FirstOrDefaultAsync(y => y.Id == Request.AppointmentSlotsId);
            if (existingAppointment == 0 && patient != null)
            {
                if (selectedSlot.Status != AppointmentStatusEnum.Booked)
                {
                    firmAppointment = _mapper.Map<FirmAppointmentRequest, FirmAppointment>(Request);
                    await _repositoryFactory.GetRepository<FirmAppointment>().AddAsync(firmAppointment);

                    Response = _mapper.Map<FirmAppointment, FirmAppointmentResponse>(firmAppointment);
                    Log.Information("Created Appointment of {@Response}", Response);

                    var selectedDoctor = _repositoryFactory.GetRepository<User>().Find(userspecification).FirstOrDefault(y => y.Id == selectedSlot.DoctorId);

                    var location = await _repositoryFactory.GetRepository<Location>().Find(locationspecification).FirstOrDefaultAsync(a => a.Id == selectedSlot.LocationId);

                    var contactnumber = _configuration["contactnumber"];
                    Dictionary<string, object> dict = new Dictionary<string, object>
                    {
                        {"doctorname",selectedDoctor.LastName == null ? selectedDoctor.FirstName : selectedDoctor.LastName },
                        {"ConsultationStatTime",selectedSlot.StartTime },
                        { "ConsultationEndTime",selectedSlot.EndTime},
                        { "FirstName",patient.FirstName!= null?patient.FirstName:""},
                        {"LastName",patient.LastName==null?"":patient.LastName},
                        {"DOB", patient.DOB.HasValue ? patient.DOB.Value.Date.ToString("yyyy-MM-dd") : ""},
                        {"SlotDate", selectedSlot.SlotDate.ToString("yyyy-MM-dd")},
                        { "Email",patient.Email==null?"":patient.Email},
                        { "Mobile",patient.Mobile},
                        {"CountryCodeMobile",patient.CountryCodeMobile },
                        { "year", DateTime.UtcNow.Year },
                        { "contactnumber",contactnumber==null?"":contactnumber},
                        {"Location", location?.LocationName == null ? "" : location.LocationName }
                    };
                    Dictionary<string, string> imageDictionary = new Dictionary<string, string>
                {
                    {"0123456789", "nuself.png" }
                };
                    var filename = Path.Combine(Directory.GetCurrentDirectory(), Appointmetbookedfile);
                    var patientAppFile = Path.Combine(Directory.GetCurrentDirectory(), PatientAppFile);
                    if (!File.Exists(filename))
                    {
                        message = "Failed to read file";
                    }
                    else
                    {
                        var htmlString = File.ReadAllText(filename);
                        EmailRequest emailRequest = new();
                        emailRequest.ToEmail = new string[] { _configuration["PracticeEmailId"] };
                        emailRequest.Subject = "Appointment has been booked";
                        emailRequest.HtmlBody = new HtmlHelper().ReplacePlaceholders(dict, htmlString);
                        var returnVal = await _emailService.SendEmailAsync(emailRequest, imageDictionary);
                        Log.Information("Sent mail", returnVal);
                        if (File.Exists(patientAppFile))
                        {
                            var htmlString1 = File.ReadAllText(patientAppFile);
                            EmailRequest emailRequest1 = new();
                            emailRequest1.ToEmail = new string[] { patient.Email };
                            emailRequest1.Subject = "Appointment has been booked";
                            emailRequest1.HtmlBody = new HtmlHelper().ReplacePlaceholders(dict, htmlString1);
                            var returnVal1 = await _emailService.SendEmailAsync(emailRequest1, imageDictionary);
                            Log.Information("Sent mail to patient", returnVal);
                        }
                        else
                        {
                            message = "Failed to read file";
                        }
                    }
                }
                else
                {
                    message = "Appointment Slot Already Booked !!";
                }
            }
            else
            {
                message = AlreadyExistsStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = firmAppointment,
                EntityResponse = Response
            };

        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<FirmAppointmentResponse> Response = new();
            List<FirmAppointment> appointment = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new FirmAppointment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<FirmAppointment>().CountAsync(expression);
            Log.Information("FirmAppointment Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                appointment = _repositoryFactory.GetRepository<FirmAppointment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (appointment != null)
                {
                    Response = _mapper.Map<List<FirmAppointment>, List<FirmAppointmentResponse>>(appointment);
                    Log.Information("List of FirmAppointment Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = appointment,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Appointment {@model}", model);
            FirmAppointmentResponse Response = new();
            FirmAppointment appointment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FirmAppointmentRequest Request = (FirmAppointmentRequest)model;
            PatientLeadStatusRequest leadRequest = new();
            specification = new BaseSpecification<FirmAppointment>(expression);
            var existingappointment = _repositoryFactory.GetRepository<FirmAppointment>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (!existingappointment.IsNullOrAny())
            {
                message = DoesNotExistStr;
            }
            else
            {
                Expression<Func<FirmAppointment, bool>> expression = a => a.PateintId == Request.PateintId &&
                a.AppointmentSlotsId == Request.AppointmentSlotsId;
                var existingAppointment = (_repositoryFactory.GetRepository<FirmAppointment>().Find(GetSpecification(expression))).ToList();
                if (existingAppointment.Count < 0)
                {
                    message = "Appointment Slot Not Available";
                }
                else
                {
                    appointment = existingappointment.FirstOrDefault();
                    _mapper.Map(Request, appointment);
                    if (await _repositoryFactory.GetRepository<FirmAppointment>().UpdateAsync(appointment))
                    {

                        if (appointment.IsMetMedExpert == true)
                        {
                            leadRequest.isActive = true;
                            leadRequest.UserId = appointment.PateintId;
                            leadRequest.Status = PatientLeadStatusEnum.Hot;
                            var result = await _leadStatus.UpsertAsync(leadRequest);
                        }
                        Response = _mapper.Map<FirmAppointment, FirmAppointmentResponse>(appointment);

                        Log.Information(" Updated Appointment Response {@Response}", Response);
                    }

                }

            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = appointment,
                EntityResponse = Response
            };
        }
    }
}
