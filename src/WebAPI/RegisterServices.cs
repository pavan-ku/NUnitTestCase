using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Naava.Application.Interfaces;
using Naava.Application.Services;
using Naava.Application.Storage.Interface;
using Naava.Application.Storage.Service;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Services;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Naava.Infrastructure.UnitOfWork.Interfaces;
using Naava.Infrastructure.UnitOfWork.Services;
using Naava.WebAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

public static class RegisterServices
{
    public static void RegisterJwtSerilog(this WebApplicationBuilder builder)
    {



        // Configure Authentication using JWT token with refresh capability
        var jwtData = new JwtSetupData();
        builder.Configuration.Bind("JwtData", jwtData);
        //The solution to getting the nameidentifier claim to have the user's Id was found in https://stackoverflow.com/a/70315108/1434764
        JwtSecurityTokenHandler.DefaultOutboundClaimTypeMap.Clear();
        builder.Services.AddAuthentication(auth =>
        {
            auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration.GetSection("JwtData:Issuer").Value,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration.GetSection("JwtData:Audience").Value,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("JwtData:SigningKey").Value)),
                    ClockSkew = TimeSpan.Zero //The default is 5 minutes, but we want a quick expires for JTW refresh



                };
                //This code came from https://www.blinkingcaret.com/2018/05/30/refresh-tokens-in-asp-net-core-web-api/
                //It returns a useful header if the JWT Token has expired
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });
        var services = new ServiceCollection();



        var serviceProvider = services.BuildServiceProvider();





        //thanks to: https://www.c-sharpcorner.com/article/authentication-and-authorization-in-asp-net-5-with-jwt-and-swagger/
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Naava_API", Version = "v1" });



            var securitySchema = new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            c.AddSecurityDefinition("Bearer", securitySchema);

            // c.OperationFilter<FileOperationFilter>();

            var securityRequirement = new OpenApiSecurityRequirement
                        {
                    { securitySchema, new[] { "Bearer" } }
                        };



            c.AddSecurityRequirement(securityRequirement);
        });



    }


    public static void RegisterInterfaceServices(this WebApplicationBuilder builder)
    {


        #region Add services to the container.

        builder?.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        builder.Services.AddTransient(typeof(IMongoDbRepository<>), typeof(MongoDbRepository<>));
        builder.Services.AddTransient<INaavaDbContextFactory, NaavaDbContextFactory>();
        builder.Services.AddTransient<IRepositoryFactory, RepositoryFactory>();
        builder.Services.AddTransient<IStorageService, StorageService>();
        builder?.Services.AddTransient(typeof(ISpecification<>), typeof(BaseSpecification<>));
        builder.Services.AddTransient<ITenantService, TenantService>();
        builder.Services.AddTransient<IUserService, UserService>();
        builder.Services.AddTransient<IUserTenantService, UserTenantService>();
        builder.Services.AddTransient<IUserAddressService, UserAddressService>();
        builder.Services.AddTransient<ITaskForRoleService, TaskForRoleService>();
        builder.Services.AddTransient<INaavaTaskVideoService, NaavaTaskVideoService>();
        builder.Services.AddTransient<IEmployeeDetailService, EmployeeDetailService>();

        builder.Services.AddTransient<IPatientLeadStatusService, PatientLeadStatusService>();
        builder.Services.AddTransient<IUserIntakeService, UserIntakeService>();
        builder.Services.AddTransient<IIntakeAndFinanceService, IntakeAndFinanceService>();

        builder.Services.AddTransient<ISpecialitylistService, SpecialitylistService>();
        builder.Services.AddTransient<IPunchClockService, PunchClockService>();
        builder.Services.AddTransient<ITimeOffService, TimeOffService>();
        builder.Services.AddTransient<IProfessionalAssociateService, ProfessionalAssociateService>();
        builder.Services.AddTransient<IDiagnosisCodeService, DiagnosisCodesService>();
        builder.Services.AddTransient<IIncomeCategoriesService, IncomeCategoriesService>();
        builder.Services.AddTransient<IExpenditureCategoryService, ExpenditureCategoryService>();
        builder.Services.AddTransient<IPreOpActivityService, PreOpActivitiesService>();
        builder.Services.AddTransient<IComorbidityService, ComorbidityService>();
        builder.Services.AddTransient<IHolidayService, HolidayService>();
        builder.Services.AddTransient<IEmailSmsTemplateService, EmailSmsTemplateService>();
        builder.Services.AddTransient<IGoalForRoleService, GoalForRoleService>();
        builder.Services.AddTransient<IStateService, StateService>();
        builder.Services.AddTransient<IShiftService, ShiftService>();
        builder.Services.AddTransient<IHiringInitiativesService, HiringInitiativesService>();
        builder.Services.AddTransient<IInterviewDtailsService, InterviewDetailsService>();
        builder.Services.AddTransient<IJobService, JobService>();
        builder.Services.AddTransient<IBackgroundCheckService, BackgroungCheckService>();
        builder.Services.AddTransient<IUploadOfferLetterService, UploadOfferLetterService>();
        builder.Services.AddTransient<ICPTCodeService, CPTCodeService>();
        builder.Services.AddTransient<IMarketingCampaign, MarketingCampaignService>();
        builder.Services.AddTransient<ISocialMediaTemplateService, SocialMediaTemplateService>();
        builder.Services.AddTransient<IReferenceChecksService, ReferenceChecksService>();
        builder.Services.AddTransient<IAddressService, AddressService>();
        builder.Services.AddTransient<IInitiateTrainingService, InitiateTrainingService>();
        builder.Services.AddTransient<ILocationService, LocationService>();
        builder.Services.AddTransient<IPatientLeadNurturingService, PatientLeadNurturingService>();
        builder.Services.AddTransient<IPre_AuthorizationService, PreAuthorizationService>();
        builder.Services.AddTransient<IInsurerDatabaseService, InsurerDatabaseService>();
        builder.Services.AddTransient<IServicePricingDbService, ServicePricingDbService>();
        builder.Services.AddTransient<ISupplementaryProductMasterService, SupplementaryProductMasterService>();
        builder.Services.AddTransient<IUploadHireDocumentService, UploadHireDocumentService>();
        builder.Services.AddTransient<IVendorsService, VendorsService>();
        builder.Services.AddTransient<IAcknowledgeDocumentsService, AcknowledgeDocumentsService>();
        builder.Services.AddTransient<IMedicalDetailsService, MedicalDetailsService>();
        builder.Services.AddTransient<IAssignTaskService, AssignTaskService>();
        builder.Services.AddTransient<IReceivePaymentService, ReceivePaymentService>();
        builder.Services.AddTransient<IAttachNotesService, AttachNotesService>();
        builder.Services.AddTransient<IShopProductService, ShopProductService>();
        builder.Services.AddTransient<IBankDetailsService, BankDetailsService>();
        builder.Services.AddTransient<IClosureNotesService, ClosureNotesService>();
        builder.Services.AddTransient<IUserRoleService, UserRoleService>();
        builder.Services.AddTransient<IRoleService, RoleService>();
        builder.Services.AddTransient<IReceivedStock, ReceivedStockService>();
        builder.Services.AddTransient<IUploadHireDocumentService, UploadHireDocumentService>();
        builder.Services.AddTransient<INotesCategoryService, NotesCategoryService>();
        builder.Services.AddTransient<IOwnerNotesService, OwnerNotesService>();
        builder.Services.AddTransient<ISetGoalService, SetGoalService>();
        builder.Services.AddTransient<IPerformanceReviewService, PerformanceReviewService>();
        builder.Services.AddTransient<IPerformanceNotesService, PerformanceNotesService>();
        builder.Services.AddTransient<IControlParameterService, ControlParameterService>();
        builder.Services.AddTransient<IAppointmentSlotsService, AppointmentSlotsService>();
        builder.Services.AddTransient<IVoluntaryAppointment, VoluntaryAppointmentService>();
        builder.Services.AddTransient<IBusinessStateService, BusinessStateService>();
        builder.Services.AddTransient<IFeedBackService, FeedBackService>();
        builder.Services.AddTransient<ICareScheduleService, CareScheduleService>();
        builder.Services.AddTransient<IForecastChargesService, ForecastChargesService>();
        builder.Services.AddTransient<IBusinessStateService, BusinessStateService>();
        builder.Services.AddTransient<IMakePaymentService, MakePaymentService>();
        builder.Services.AddTransient<IChangeShiftService, ChangeShiftService>();
        builder.Services.AddTransient<IAttendanceReportService, AttendanceReportService>();
        builder.Services.AddTransient<ICustomerIntakeReportService, CustomerIntakeReportService>();
        builder.Services.AddTransient<IInvoicePaymentService, InvoicePaymentService>();
        builder.Services.AddTransient<IInsuranceEfficiencyReportService, InsuranceEfficiencyReportService>();
        builder.Services.AddTransient<IPreOpbyInsuranceandCareplanService, PreOpbyInsuranceandCareplanService>();
        builder.Services.AddTransient<IPreOpCompletedService, PreOpCompletedService>();
        builder.Services.AddTransient<IPreOpActivityReportService, PreOpActivityReportService>();
        builder.Services.AddTransient<ITaskReportService, TaskReportService>();
        builder.Services.AddTransient<IInvoicePaymentService, InvoicePaymentService>();
        builder.Services.AddTransient<ITaskReportService, TaskReportService>();
        builder.Services.AddTransient<IPipelineReportService, PipelineReportService>();
        builder.Services.AddTransient<IPipelineStagesReportService, PipelineStagesReportService>();
        builder.Services.AddTransient<IMarketingMetricsReportService, MarketingMetricsReportService>();
        builder.Services.AddTransient<ICustomerFeedbackReportService, CustomerFeedbackReportService>();
        builder.Services.AddTransient<IRevenueDetailsReportService, RevenueDetailsReportServices>();
        builder.Services.AddTransient<IAccumulatedLeaveService, AccumulatedLeaveService>();
        builder.Services.AddTransient<IServiceLineQuestionnaireService, ServiceLineQuestionnaireService>();

        builder.Services.AddTransient<INonRegisteredDeititanService, NonRegisteredDietitianService>();
        builder.Services.AddTransient<IFirmAppointmentService, FirmAppointmentService>();
        builder.Services.AddTransient<IScheduleSurgeryService, ScheduleSurgeryService>();

        builder.Services.AddTransient<IAuthenticateService, AuthenticateService>();
        builder.Services.AddTransient<IVideoCategoryService, VideoCategoryService>();
        builder.Services.AddTransient<IVideoService, VideoService>();
        builder.Services.AddTransient<ISurveyService, SurveyService>();
        builder.Services.AddTransient<IVOBService, VOBService>();
        builder.Services.AddTransient<IInsuranceBasicDetailService, InsuranceBasicDetailService>();
        builder.Services.AddTransient<IInsurancePlanService, InsurancePlanService>();
        builder.Services.AddTransient<ICompletedPreopService, CompletedPreopService>();
        builder.Services.AddTransient<IPreOpActivityInsurerCarePlan, PreopInsurercarePlanService>();
        builder.Services.AddTransient<ISignDocuments, SignDocumentsService>();
        builder.Services.AddTransient<IMedicalService, MedicalService>();
        builder.Services.AddTransient<ITenantBasicDetailService, TenantBasicDetailService>();
        builder.Services.AddTransient<IFacilityService, FacilityService>();
        builder.Services.AddTransient<ICarePlanService, CarePlanService>();
        builder.Services.AddTransient<ICommunicationDetailsService, CommunicationDetailsService>();
        builder.Services.AddTransient<IUserInfoForChatService, UserInfoForChatService>();
        builder.Services.AddTransient<IChatService, ChatService>();
        builder.Services.AddTransient<IStagesService, StagesService>();
        builder.Services.AddTransient<IInsurancePlanEfficiencyService, InsurancePlanEfficiencyServices>();
        builder.Services.AddTransient<IReceiveInvoicePaymentService, ReceiveInvoicePaymentService>();
        builder.Services.AddTransient<IIssueProductService, IssueProductService>();
        builder.Services.AddTransient<IVendorPerforamceService, VendorPerformanceService>();
        builder.Services.AddTransient<ISurveyQuestionsService, SurveyQuestionsService>();
        builder.Services.AddTransient<ISurveyAnswerService, SurveyAnswerService>();
        builder.Services.AddTransient<IPipelineService, PipelineService>();
        builder.Services.AddTransient<ICancellationChargesService, CancellationChargesService>();
        builder.Services.AddTransient<IModulesService, ModulesService>();
        builder.Services.AddTransient<IQuestionnairePatternService, QuestionnairePatternService>();
        builder.Services.AddTransient<IUserPipelineSevice, UserPipelineService>();
        builder.Services.AddTransient<IReadyAppointmentTemplate, ReadyAppointmentTemplateService>();
        builder.Services.AddTransient<IDailyTransactionService, DailyTransactionsService>();
        builder.Services.AddTransient<IFinancedashboardService, FinancedashboardService>();
        builder.Services.AddTransient<IMarketingTemplateService, MarketingTemplateService>();
        builder.Services.AddTransient<IRoleSpecificDocumentService, RoleSpecificDocumentService>();
        builder.Services.AddTransient<ISpecificDocumentService, SpecificDocumentService>();
        builder.Services.AddTransient<INaavaTaskService, NaavaTaskService>();
        builder.Services.AddTransient<ISendPostCareSurveyService, SendPostCareSurveyService>();
        builder.Services.AddTransient<IUserPreferanceService, UserThemePreferenceService>();
        builder.Services.AddTransient<IUserPreferanceService, UserThemePreferenceService>();
        builder.Services.AddTransient<ITenantThemePreferenceService, TenantThemePreferenceService>();
        builder.Services.AddTransient<ISuperBillService, SuperBillService>();
        builder.Services.AddTransient<ICountryService, CountryService>();
        builder.Services.AddTransient<IPaymentGatewayService, PaymentGatewayService>();
        builder.Services.AddTransient<IPaymentService, PaymentService>();
        builder.Services.AddTransient<IEmailService, EmailService>();
        builder.Services.AddTransient<IRegistrationOTPService, RegistrationOTPService>();

        builder.Services.AddTransient<ITenantPaymentNEmailDetailsService, TenantPaymentNEmailDetailsService>();
        builder.Services.AddTransient<IPredefinedQuestionnaireService, PredefinedQuestionnaireService>();
        builder.Services.AddTransient<ISlotAndFirmAppointmentService, SlotAndFirmAppointmentService>();
        builder.Services.AddTransient<ISentimentAnalysisService, SentimentAnalysisService>();
        builder.Services.AddSignalR();
        builder?.Services.AddSwaggerGen();

        #endregion
    }
}