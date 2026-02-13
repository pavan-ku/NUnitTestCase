using AutoMapper;
using Naava.Application.DTO.AcknowledgeDocuments;
using Naava.Application.DTO.AssignTask;
using Naava.Application.DTO.AttachNotes;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BankDetails;
using Naava.Application.DTO.CareSchedule;
using Naava.Application.DTO.ClosureNotes;
using Naava.Application.DTO.Comorbidity;
using Naava.Application.DTO.ControlParameter;
using Naava.Application.DTO.Facility;
using Naava.Application.DTO.FirmAppointment;
using Naava.Application.DTO.ForecastCharges;
using Naava.Application.DTO.Holiday;
using Naava.Application.DTO.InitiateTraining;
using Naava.Application.DTO.InsurerDatabase;
using Naava.Application.DTO.MedicalService;
using Naava.Application.DTO.NaavaTaskVideo;
using Naava.Application.DTO.NonRegisteredDietitian;
using Naava.Application.DTO.NotesCategory;
using Naava.Application.DTO.OwnerNotes;
using Naava.Application.DTO.Panel;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.DTO.PreAuthorization;
using Naava.Application.DTO.ScheduleSurgery;
using Naava.Application.DTO.ServicePanel;
using Naava.Application.DTO.ServicePricingDB;
using Naava.Application.DTO.SpecificDocuments;
using Naava.Application.DTO.SupplementaryProductMaster;
using Naava.Application.DTO.TaskForRole;
using Naava.Application.DTO.Tenant;
using Naava.Application.DTO.TenantBasicDetails;
using Naava.Application.DTO.UploadHireDocument;
using Naava.Application.DTO.Vendors;
using Naava.Application.DTO.Video;
using Naava.Application.DTO.VideoCategory;
using Naava.Core.Entities;
using Naava.Core.Entities.BaseEntity;

namespace Naava.Application.Mappers
{
    public class AuditableMapperProfile : Profile
    {
        public AuditableMapperProfile()
        {
            CreateMap<AuditableEntity, AuditableRequest>().ReverseMap();
            CreateMap<AuditableEntity, AuditableResponse>().ReverseMap();

            CreateMap<MedicalServiceEntity, MedicalServiceRequest>().ReverseMap();
            CreateMap<MedicalServiceEntity, MedicalServiceResponse>().ReverseMap();

            CreateMap<TenantBasicDetail, TenantBasicDetailsRequest>().ReverseMap();
            CreateMap<TenantBasicDetail, TenantBasicDetailsResponse>().ReverseMap();

            CreateMap<Video, VideoRequest>().ReverseMap();
            CreateMap<Video, VideoResponse>().ReverseMap();

            CreateMap<VideoCategory, VideoCategoryRequest>().ReverseMap();
            CreateMap<VideoCategory, VideoCategoryResponse>().ReverseMap();

            CreateMap<TenantBasicDetail, CompanyRequest>().ReverseMap();
            // CreateMap<TenantBasicDetail, ContactRequest>().ReverseMap();

            CreateMap<Facility, FacilityRequest>().ReverseMap();
            CreateMap<Facility, FacilityResponse>().ReverseMap();

            CreateMap<NaavaTaskVideo, NaavaTaskVideoRequest>().ReverseMap();
            CreateMap<NaavaTaskVideo, NaavaTaskVideoResponse>().ReverseMap();

            CreateMap<InsurerDatabase, InsurerDatabaseRequest>().ReverseMap();
            CreateMap<InsurerDatabase, InsurerDatabaseResponse>().ReverseMap();

            CreateMap<ServicePricingDb, ServicePricingDbRequest>().ReverseMap();
            CreateMap<ServicePricingDb, ServicePricingDbResponse>().ReverseMap();

            CreateMap<SupplementaryProductMasterRequest, SupplementaryProductMaster>().ReverseMap();
            CreateMap<SupplementaryProductMaster, SupplementaryProductMasterResponse>().ReverseMap();

            CreateMap<UploadHireDocument, UploadHireDocumentRequest>().ReverseMap();
            CreateMap<UploadHireDocument, UploadHireDocumentResponse>().ReverseMap();

            CreateMap<Vendors, VendorsRequest>().ReverseMap();
            CreateMap<Vendors, VendorsResponse>().ReverseMap();

            CreateMap<Holiday, HolidayRequest>().ReverseMap();
            CreateMap<Holiday, HolidayResponse>().ReverseMap();

            CreateMap<Comorbidity, ComorbidityRequest>().ReverseMap();
            CreateMap<Comorbidity, ComorbidityResponse>().ReverseMap();

            CreateMap<NotesCategory, NotesCategoryRequest>().ReverseMap();
            CreateMap<NotesCategory, NotesCategoryResponse>().ReverseMap();

            CreateMap<OwnerNotes, OwnerNotesRequest>().ReverseMap();
            CreateMap<OwnerNotes, OwnerNotesResponse>().ReverseMap();

            CreateMap<ControlParameter, ControlParameterRequest>().ReverseMap();
            CreateMap<ControlParameter, ControlParameterResponse>().ReverseMap();

            CreateMap<Panel, PanelRequest>().ReverseMap();
            CreateMap<Panel, PanelResponse>().ReverseMap();

            CreateMap<ServicePanel, ServicePanelRequest>().ReverseMap();
            CreateMap<ServicePanel, ServicePanelResponse>().ReverseMap();

            CreateMap<Tenant, TenantRequest>().ReverseMap();
            CreateMap<Tenant, TenantResponse>().ReverseMap();

            CreateMap<InitiateTrainingRequest, InitiateTrainig>().ReverseMap();
            CreateMap<InitiateTrainig, InitiateTrainingResponse>().ReverseMap();

            CreateMap<SpecificDocumentsRequest, SpecificDocuments>().ReverseMap();
            CreateMap<SpecificDocuments, SpecificDocumentsResponse>().ReverseMap();

            CreateMap<AcknowledgeDocumentsRequest, AcknowledgeDocuments>().ReverseMap();
            CreateMap<AcknowledgeDocuments, AcknowledgeDocumentsResponse>().ReverseMap();
            CreateMap<UpdateAcknowledgeDocumentsRequest, AcknowledgeDocuments>().ReverseMap();

            CreateMap<PreAuthorizationRequest, PreAuthorization>().ReverseMap();
            CreateMap<PreAuthorization, PreAuthorizationResponse>().ReverseMap();
            CreateMap<PreAuthorization, PreAuthorizationFileResponse>().ReverseMap();

            CreateMap<CareSchedule, CareScheduleRequest>().ReverseMap();
            CreateMap<CareSchedule, CareScheduleResponse>().ReverseMap();

            CreateMap<ForecastCharges, ForecastChargesRequest>().ReverseMap();
            CreateMap<ForecastCharges, ForecastChargesResponse>().ReverseMap();

            CreateMap<AssignTask, AssignNaavaTaskRequest>().ReverseMap();
            CreateMap<AssignTask, AssignNaavaTaskResponse>().ReverseMap();

            CreateMap<AttachNotes, AttachNotesRequest>().ReverseMap();
            CreateMap<AttachNotes, AttachNotesResponse>().ReverseMap();

            CreateMap<BankDetailsRequest, BankDetail>().ReverseMap();
            CreateMap<BankDetail, BankDetailsResponse>().ReverseMap();

            CreateMap<ClosureNotesRequest, ClosureNotes>().ReverseMap();
            CreateMap<ClosureNotes, ClosureNotesResponse>().ReverseMap();

            CreateMap<NonRegisteredDietitianRequest, NonRegisteredDietitian>().ReverseMap();
            CreateMap<NonRegisteredDietitian, NonRegisteredDietitianResponse>().ReverseMap();

            CreateMap<FirmAppointmentRequest, FirmAppointment>().ReverseMap();
            CreateMap<FirmAppointment, FirmAppointmentResponse>().ReverseMap();

            CreateMap<ScheduleSurgeryRequest, ScheduleSurgery>().ReverseMap();
            CreateMap<ScheduleSurgery, ScheduleSurgeryResponse>().ReverseMap();

            CreateMap<PatientLeadStatus, PatientLeadStatusRequest>().ReverseMap();
            CreateMap<PatientLeadStatus, PatientLeadStatusResponse>().ReverseMap();

            CreateMap<TaskForRoleRequest, TaskForRole>().ReverseMap();
            CreateMap<TaskForRole, TaskForRoleResponse>().ReverseMap();
        }
    }
}
