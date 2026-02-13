using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Core.Entities;
using Naava.Core.Entities.BaseEntity;
using System.Security.Claims;

namespace Naava.Infrastructure.Context
{
    public class DataContext : DbContext
    {
        public IHttpContextAccessor httpContextAccessor { get; set; }

        public DataContext()
        {
        }

        public DataContext(DbContextOptions<DataContext> options)
        : base(options)
        {
        }

        public int CurrentUserId { get; set; }
        public DbSet<VideoCategory> VideoCategories { get; set; }
        public DbSet<ProfessionalAssociates> ProfessionalAssociates { get; set; }
        public DbSet<InsurerDatabase> InsurerDatabases { get; set; }
        public DbSet<ServiceLineQuestionnaire> ServiceLineQuestionnaires { get; set; }
        public DbSet<ServicePricingDb> ServicePricingDb { get; set; }
        public DbSet<SupplementaryProductMaster> SupplementaryProductMaster { get; set; }
        public DbSet<UploadHireDocument> UploadHireDocuments { get; set; }
        public DbSet<Vendors> Vendors { get; set; }
        public DbSet<Survey> surveys { get; set; }
        public DbSet<InsuranceBasicDetail> insuranceBasicDetails { get; set; }
        public DbSet<InsurancePlan> insurancePlans { get; set; }
        public DbSet<VOB> VOBs { get; set; }
        public DbSet<Video> videos { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<Comorbidity> Comorbidities { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<HiringInitiatives> HiringInitiatives { get; set; }
        public DbSet<InterviewDetails> InterviewDetails { get; set; }
        public DbSet<BackgroundCheck> backgroundChecks { get; set; }
        public DbSet<NaavaTask> NaavaTasks { get; set; }
        public DbSet<SetGoal> SetGoals { get; set; }
        public DbSet<MedicalDetails> MedicalDetails { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<PerformanceNotes> PerformanceNotes { get; set; }
        public DbSet<AcknowledgeDocuments> AcknowledgeDocuments { get; set; }
        public DbSet<UploadOfferLetter> uploadOfferLetters { get; set; }
        public DbSet<CareSchedule> careSchedules { get; set; }
        public DbSet<ForecastCharges> ForecastCharges { get; set; }
        public DbSet<ReferenceCheck> referenceChecks { get; set; }
        public DbSet<ScheduleSurgery> scheduleSurgeries { get; set; }
        public DbSet<IncomeCategories> IncomeCategories { get; set; }
        public DbSet<ExpenditureCategory> ExpenditureCategories { get; set; }
        public DbSet<DiagnosisCodes> DiagnosisCodes { get; set; }
        public DbSet<PreOpActivity> PreOpActivity { get; set; }
        public DbSet<EmailSmsTemplate> EmailSmsTemplate { get; set; }
        public DbSet<SocialMediaTemplate> SocialMediaTemplates { get; set; }
        public DbSet<GoalsForRole> GoalsForRoles { get; set; }
        public DbSet<MarketingCampaign> marketingCampaigns { get; set; }
        public DbSet<PatientLeadNurturing> patientLeadNurturings { get; set; }
        public DbSet<PreAuthorization> PreAuthorizations { get; set; }
        public DbSet<NotesCategory> NotesCategories { get; set; }
        public DbSet<OwnerNotes> OwnerNotes { get; set; }
        public DbSet<QuestionnairePattern> QuestionnairePatterns { get; set; }
        public DbSet<ControlParameter> ControlParameters { get; set; }
        public DbSet<CarePlan> CarePlans { get; set; }
        public DbSet<ReceivedStock> ReceivedStocks { get; set; }
        public DbSet<InitiateTrainig> InitiateTrainigs { get; set; }
        public DbSet<AppointmentSlots> AppointmentSlots { get; set; }
        public DbSet<VoluntaryAppointment> VoluntaryAppointments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<NonRegisteredDietitian> nonRegisteredDietitians { get; set; }
        public DbSet<FirmAppointment> FirmAppointments { get; set; }
        public DbSet<CompletedPreOp> CompletedPreOps { get; set; }
        public DbSet<PreOpActivityInsurerCarePlan> PreOpActivityInsurerCarePlans { get; set; }
        public DbSet<SignDocuments> SignDocuments { get; set; }
        public DbSet<BusinessStates> BusinessStates { get; set; }
        public DbSet<BusinessAddress> BusinessAddress { get; set; }
        public DbSet<SpecificDocuments> SpecificDocuments { get; set; }
        public DbSet<AssignTask> AssignTask { get; set; }
        public DbSet<ReceivePayment> ReceivePayment { get; set; }

        public DbSet<SuperBill> SuperBills { get; set; }
        public DbSet<NaavaTaskVideo> NaavaTaskVideos { get; set; }
        public DbSet<AttachNotes> AttachNotes { get; set; }
        public DbSet<ShopProduct> ShopProduct { get; set; }
        public DbSet<FeedBack> FeedBack { get; set; }
        public DbSet<CPTCodes> CPTCodes { get; set; }
        public DbSet<Stages> Stages { get; set; }
        public DbSet<ReadyAppointmentTemplate> ReadyAppointmentTemplates { get; set; }
        public DbSet<ClosureNotes> ClosureNotes { get; set; }
        public DbSet<MakePayment> makePayments { get; set; }
        public DbSet<InvoicePayment> InvoicePayment { get; set; }
        public DbSet<IntakeAndFinance> IntakeAndFinances { get; set; }
        public DbSet<Payment> Payments { get; set; }
        // public DbSet<Message> Messages { get; set; }
        public DbSet<ChangeShift> ChangeShift { get; set; }
        public DbSet<InsurancePlanEfficiency> InsurancePlanEfficiency { get; set; }
        public DbSet<ReceiveInvoicePayment> ReceiveInvoicePayments { get; set; }
        public DbSet<IssueProducts> IssueProducts { get; set; }
        public DbSet<PreOpbyInsuranceandCareplan> preOpbyInsuranceandCareplans { get; set; }
        public DbSet<PreOpCompleted> PreOpCompleted { get; set; }
        public DbSet<TimeOff> TimeOff { get; set; }
        public DbSet<AccumulatedLeave> AccumulatedLeaves { get; set; }
        public DbSet<UserPipeline> UserPipeline { get; set; }
        public DbSet<PunchClock> PunchClock { get; set; }
        public DbSet<VendorPerformance> VendorPerformances { get; set; }
        public DbSet<PatientLeadStatus> patientLeads { get; set; }
        public DbSet<SurveyQuestions> SurveyQuestions { get; set; }
        public DbSet<SurveyAnswer> SurveyAnswer { get; set; }
        public DbSet<Pipeline> Pipeline { get; set; }
        public DbSet<MarketingTemplate> MarketingTemplate { get; set; }
        public DbSet<CancellationCharges> CancellationCharges { get; set; }
        public DbSet<DailyTransactions> DailyTransactions { get; set; }
        public DbSet<SendPostCareSurvey> SendPostCareSurveys { get; set; }
        public DbSet<RoleSpecificDocuments> RoleSpecificDocuments { get; set; }
        public DbSet<TaskForRole> TaskForRoles { get; set; }
        public DbSet<Specialitylist> Specialitylists { get; set; }
        public DbSet<UserIntake> UserIntakes { get; set; }
        public DbSet<RPPayment> RPPayments { get; set; }


        public DbSet<SlotAndFirmAppointment> SlotAndFirmAppointment { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shift>(entity =>
            {
                entity.ToTable("Shifts");
                modelBuilder.Entity<Shift>().Property(e => e.ArrivalTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<Shift>().Property(e => e.ExitTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<Shift>().Property(e => e.LunchBreakEndTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<Shift>().Property(e => e.LunchBreakStartTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
            });

            modelBuilder.Entity<FirmAppointment>(entity =>
            {
                entity.ToTable("FirmAppointments");
                modelBuilder.Entity<FirmAppointment>().Property(e => e.ConsultationEndTime).HasConversion(v => v.HasValue ? new TimeSpan(v.Value.Hour, v.Value.Minute, v.Value.Second) : (TimeSpan?)null,
                 v => v != null ? TimeOnly.FromDateTime(DateTime.MinValue.Add(v.Value)) : (TimeOnly?)null);
                modelBuilder.Entity<FirmAppointment>().Property(e => e.ConsultationStatTime).HasConversion(v => v.HasValue ? new TimeSpan(v.Value.Hour, v.Value.Minute, v.Value.Second) : (TimeSpan?)null,
                v => v != null ? TimeOnly.FromDateTime(DateTime.MinValue.Add(v.Value)) : (TimeOnly?)null);
                modelBuilder.Entity<FirmAppointment>().Property(e => e.ConsultationNotes).HasMaxLength(5000);
            });
            modelBuilder.Entity<TimeOff>(entity =>
            {
                entity.ToTable("TimeOff");
                modelBuilder.Entity<TimeOff>().Property(e => e.StartTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second), v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));

                modelBuilder.Entity<TimeOff>().Property(e => e.EndTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second), v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));


            });

            modelBuilder.Entity<AppointmentSlots>(entity =>
            {
                entity.ToTable("AppointmentSlots");

                modelBuilder.Entity<AppointmentSlots>().Property(e => e.StartTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<AppointmentSlots>().Property(e => e.EndTime).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<AppointmentSlots>().Property(e => e.SlotDate).HasColumnType("date").HasConversion(v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v.Date));


            });
            modelBuilder.Entity<ScheduleSurgery>(entity =>
            {
                entity.ToTable("scheduleSurgeries");
                modelBuilder.Entity<ScheduleSurgery>().Property(e => e.Time).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                    v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
                modelBuilder.Entity<ScheduleSurgery>().Property(e => e.LengthOfProcedure).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                    v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));
            });
            modelBuilder.Entity<InterviewDetails>(entity =>
            {
                entity.ToTable("InterviewDetails");
                modelBuilder.Entity<InterviewDetails>().Property(e => e.Time).HasConversion(v => new TimeSpan(v.Hour, v.Minute, v.Second),
                    v => TimeOnly.FromDateTime(DateTime.MinValue.Add(v)));

            });
            modelBuilder.Entity<InitiateTrainig>(entity =>
            {
                entity.ToTable("InitiateTrainigs");
                modelBuilder.Entity<InitiateTrainig>().Property(i => i.Status);
                modelBuilder.Entity<InitiateTrainig>().Property(i => i.EmployeeId);
                modelBuilder.Entity<InitiateTrainig>().Property(i => i.TaskId);
                modelBuilder.Entity<InitiateTrainig>().HasOne(t => t.NaavaTask).WithOne(i => i.InitiateTrainig).HasForeignKey<InitiateTrainig>(f => f.TaskId);
            });
            modelBuilder.Entity<EmailSmsTemplate>(entity =>
            {
                entity.ToTable("EmailSmsTemplate");
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.TypeTemplate).HasMaxLength(50);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.Name).HasMaxLength(50);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.Subject).HasMaxLength(50);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.Description).HasMaxLength(200);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.VersionNumber).HasMaxLength(50);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.EffectiveStartDate);
                modelBuilder.Entity<EmailSmsTemplate>().Property(e => e.EffectiveEndDate);


            });
            modelBuilder.Entity<SocialMediaTemplate>(entity =>
            {
                entity.ToTable("SocialMediaTemplate");
                modelBuilder.Entity<SocialMediaTemplate>().Property(e => e.TypeofTemplate).HasMaxLength(100);
                modelBuilder.Entity<SocialMediaTemplate>().Property(e => e.ShortName).HasMaxLength(50);
                modelBuilder.Entity<SocialMediaTemplate>().Property(e => e.Description).HasMaxLength(200);
                modelBuilder.Entity<SocialMediaTemplate>().Property(e => e.TemplateDetails);
            });

            modelBuilder.Entity<Video>(entity =>
            {
                entity.ToTable("videos");
                entity.HasOne(d => d.VideoCategory).WithMany(e => e.Videos).HasForeignKey(d => d.CategoryId);
            });

            modelBuilder.Entity<SurveyAnswer>(entity =>
            {
                entity.ToTable("SurveyAnswers");
                entity.HasOne(d => d.SurveyQuestions).WithMany(e => e.SurveyAnswers).HasForeignKey(d => d.QuestionId);
            });

            modelBuilder.Entity<SendPostCareSurvey>(entity =>
            {
                entity.ToTable("SendPostCareSurvey");
                entity.HasOne(d => d.Survey).WithMany(e => e.SendPostCareSurveys).HasForeignKey(d => d.SurveyId);

            });
            modelBuilder.Entity<CompletedPreOp>(entity =>
            {
                entity.ToTable("CompletedPreOp");
                entity.HasOne(d => d.PreOpActivityInsurerCarePlan).WithMany(e => e.CompletedPreOps).HasForeignKey(d => d.PreopId);
            });

            modelBuilder.Entity<VOB>(entity =>
            {
                entity.ToTable("VOBs");
                entity.HasOne(d => d.InsuranceBasicDetail).WithOne(e => e.VOB).HasForeignKey<VOB>(f => f.InsuranceId);
            });

            modelBuilder.Entity<VoluntaryAppointment>(entity =>
            {
                entity.ToTable("VoluntaryAppointment");
                entity.HasOne(s => s.AppointmentSlots).WithMany(a => a.VoluntaryAppointments).HasForeignKey(f => f.AppointmentSlotId);
                //entity.Property(e => e.Date).HasConversion(v => new TimeSpan(v.Day, 0, 0, 0),
                // v => DateOnly.FromDateTime(DateTime.MinValue.Add(v))); ;
            });

            modelBuilder.Entity<OwnerNotes>(entity =>
            {
                entity.ToTable("OwnerNotes");
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.CategoryId).IsRequired(false);
                entity.HasOne(d => d.NotesCategory).WithMany(e => e.OwnerNotes).HasForeignKey(f => f.CategoryId);
            });



            modelBuilder.Entity<CarePlan>(entity =>
            {
                entity.ToTable("CarePlans");
                entity.Property(e => e.InvestigationDetails).IsRequired();
                entity.Property(e => e.CareDetails).IsRequired();
            });
            modelBuilder.Entity<ReceiveInvoicePayment>(entity =>
            {
                entity.ToTable("ReceiveInvoicePayment");
                entity.HasOne<ReceivePayment>(sc => sc.ReceivePayment)
                .WithMany(s => s.ReceiveInvoicePayments)
                .HasForeignKey(sc => sc.ReceivePaymentId);


                entity.HasOne<InvoicePayment>(sc => sc.InvoicePayment)
                    .WithMany(s => s.ReceiveInvoicePayments)
                    .HasForeignKey(sc => sc.InvoicePaymentId);
            });

            modelBuilder.Entity<RoleSpecificDocuments>(entity =>
            {
                entity.ToTable("RoleSpecificDocuments");
                entity.HasOne(a => a.SpecificDocument).WithMany(b => b.RoleSpecificDocuments).HasForeignKey(c => c.SpecificDocumentId);
            });
            modelBuilder.Entity<NaavaTask>(entity =>
            {
                entity.ToTable("NaavaTasks");
                entity.HasKey(e => e.Id);
                entity.HasMany(a => a.TaskForRole).WithOne(b => b.Task).HasForeignKey(c => c.TaskId);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payments");
                entity.HasKey(e => e.Id);
                entity.HasMany(y => y.RPPayments).WithOne(a => a.Payment).HasForeignKey(s => s.PaymentId);
            });
            modelBuilder.Entity<ReceivePayment>(entity =>
            {
                entity.ToTable("ReceivePayment");
                entity.HasKey(e => e.Id);
                entity.HasMany(y => y.RPPayments).WithOne(a => a.ReceivePayment).HasForeignKey(s => s.ReceivePaymentId);
            });
            modelBuilder.Entity<UserIntake>(entity =>
            {
                entity.ToTable("userIntakes");

            });
            modelBuilder.Entity<RPPayment>(entity =>
            {
                entity.ToTable("RPPayments");

            });

        }

        public async Task SeedDataAsync()
        {
            if (!await this.BusinessStates.AnyAsync())
            {
                await this.BusinessStates.AddRangeAsync(new List<BusinessStates>()
                {
                    new BusinessStates(){Id=1,Name="Alabama",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new BusinessStates(){Id=2,Name="Alaska", IsDeleted=false,CreatedBy=  new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new BusinessStates(){Id=3,Name="Arizona",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=4,Name="Arkansas",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new BusinessStates(){Id=5,Name="California",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                     new BusinessStates(){Id=6,Name="Colorado",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                     new BusinessStates() {Id=7,Name="Connecticut",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new BusinessStates(){Id=8,Name="Delaware",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=9,Name="Florida",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=10,Name="Georgia",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=11,Name="Hawaii",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=12,Name="Idaho",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=13,Name="Illinois",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=14,Name="Indiana",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=15,Name="Iowa",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=16,Name="Kansas",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=17,Name="Kentucky",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=18,Name="Louisiana",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new BusinessStates(){Id=19,Name="Maine",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=20,Name="Maryland",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=21,Name="Massachusetts",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=22,Name="Michigan",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=23,Name="Minnesota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=24,Name="Mississippi",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=25,Name="Missouri",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=26,Name="Montana",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=27,Name="Nebraska",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=28,Name="Nevada",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=29,Name="New Hampshire",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=30,Name="New Jersey",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=31,Name="New Mexico",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=32,Name="New York",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=33,Name="North Carolina",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=34,Name="North Dakota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=35,Name="Ohio",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=36,Name="Oklahoma",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=37,Name="Oregon",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=38,Name="Pennsylvania",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=39,Name="Rhode Island",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=40,Name="South Carolina",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=41,Name="South Dakota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=42,Name="Tennessee",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=43,Name="Texas",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=44,Name="Utah",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=45,Name="Vermont",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=46,Name="Virginia",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates()  {Id=47,Name="Washington",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates() {Id=48,Name="West Virginia",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=49,Name="Wisconsin",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new BusinessStates(){Id=50,Name="Wyoming",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                });
                SaveChanges();
            }

            if (!await this.BusinessAddress.AnyAsync())
            {
                await this.BusinessAddress.AddRangeAsync(new List<BusinessAddress>()
                {
                    new BusinessAddress(){Id=1,Street="11851 Jollyville Rd STE 104",City="Austin",Zip="TX 78759",StateId=43,IsActive=true},
                    new BusinessAddress(){Id=2,Street="500 W Whitestone Boulevard, Suite 100",City="Cedar Park",Zip="TX 78613",StateId=43,IsActive=true},
                    new BusinessAddress(){Id=3,Street="7201 Menchaca Rd, Ste B-1",City="South Austin",Zip="TX 78745",StateId=43,IsActive=true}
                });
                await SaveChangesAsync();
            }
            if (!await this.Locations.AnyAsync())
            {
                await this.Locations.AddRangeAsync(new List<Location>()
                {
                    new Location(){Id=1,LocationName="Austin",Longitude=null,Latitude=null,BusinessAddressId=1,Phone= "512-952-0341",IsActive=true},
                    new Location(){Id=2,LocationName="Cedar Park",Longitude=null,Latitude=null,BusinessAddressId=2,Phone="737-222-1325",IsActive=true},
                    new Location(){Id=3,LocationName=" South Austin",Longitude=null,Latitude=null,BusinessAddressId=3,Phone=" 512-952-0341",IsActive=true}
                });
                await SaveChangesAsync();
            }
            if (!await this.CPTCodes.AnyAsync())
            {
                await this.CPTCodes.AddRangeAsync(new List<CPTCodes>()
                {
                    new CPTCodes(){Id=1,Code="43500",IsActive=true},
                    new CPTCodes(){Id=2,Code="43605", IsActive=true},
                    new CPTCodes(){Id=3,Code="43644",IsActive=true},
                    new CPTCodes(){Id=4,Code="43752",IsActive=true}
                });
                await SaveChangesAsync();

            }
            if (!await this.DiagnosisCodes.AnyAsync())
            {
                await this.DiagnosisCodes.AddRangeAsync(new List<DiagnosisCodes>()
                {
                    new DiagnosisCodes(){Id=1,Code="Z41",IsActive=true},
                    new DiagnosisCodes(){Id=2,Code="Z42", IsActive=true},
                    new DiagnosisCodes(){Id=3,Code="Z43",IsActive=true},
                    new DiagnosisCodes(){Id=4,Code="Z44",IsActive=true}


                });
                await SaveChangesAsync();

            }
            if (!await this.Comorbidities.AnyAsync())
            {
                await this.Comorbidities.AddRangeAsync(new List<Comorbidity>()
                {
                    new Comorbidity(){Id=1,Name="Obesity",IsActive=true},
                    new Comorbidity(){Id=2,Name="Unhealthy diet", IsActive=true},
                    new Comorbidity(){Id=3,Name="Diabetes",IsActive=true},
                });
                await SaveChangesAsync();
            }
            if (!await this.Stages.AnyAsync())
            {
                await this.Stages.AddRangeAsync(new List<Stages>()
                {
                    new Stages(){StageTitle="Acquire Customer",Description="AC",StageCode="AC",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                    new Stages(){StageTitle="Educate Customer",Description="EC",StageCode="EC",IsDeleted = false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                    new Stages(){StageTitle="Register Customer",Description="RS",StageCode = "RS", IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                    new Stages(){StageTitle="Check Affordability",Description="CA",StageCode="CA",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                    new Stages(){StageTitle="Plan Medical Services",Description="PMS",StageCode="PMS",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                    new Stages(){StageTitle="Prepare Patient",Description="PP",StageCode="PP",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                     new Stages(){StageTitle="Provide Care",Description="PC",StageCode="PC",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true},
                      new Stages(){StageTitle="Provide After care",Description="PAC",StageCode="PAC",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"),IsActive=true}
                });
                await SaveChangesAsync();
            }
            if (!await this.Pipeline.AnyAsync())
            {
                await this.Pipeline.AddRangeAsync(new List<Pipeline>()
                {
                   new Pipeline(){Id=1,
                                  PipelineTitle="Medical WeightLoss",
                                  AssociatedStages="[{\"StageId\":1,\"stageTitle\":\"Acquire Customer\",\"stageCode\":\"AC\"},{\"StageId\":2,\"stageTitle\":\"Educate Customer\",\"stageCode\":\"EC\"},{\"StageId\":3,\"stageTitle\":\"Register Customer\",\"stageCode\":\"RS\"}]",
                                  IsActive=true,
                                  CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")

                   },
                   new Pipeline(){Id=2,
                                  PipelineTitle="LapBand Surgery",
                                  AssociatedStages="[{\"StageId\":1,\"stageTitle\":\"Acquire Customer\",\"stageCode\":\"AC\"},{\"StageId\":2,\"stageTitle\":\"Educate Customer\",\"stageCode\":\"EC\"},{\"StageId\":3,\"stageTitle\":\"Register Customer\",\"stageCode\":\"RS\"},{\"StageId\":4,\"stageTitle\":\"Check Affordability\",\"stageCode\":\"CA\"},{\"StageId\":5,\"stageTitle\":\"Plan Medical Services\",\"stageCode\":\"PMS\"},{\"StageId\":6,\"stageTitle\":\"Prepare Patient\",\"stageCode\":\"PP\"},{\"StageId\":7,\"stageTitle\":\"Provide Care\",\"stageCode\":\"pC\"},{\"StageId\":8,\"stageTitle\":\"Provide After care\",\"stageCode\":\"PAC\"}]",
                                  IsActive=true,
                                  CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")
                   }
                });
                await SaveChangesAsync();
            }
            if (!await this.patientLeadNurturings.AnyAsync())
            {
                await this.patientLeadNurturings.AddRangeAsync(new List<PatientLeadNurturing>()
                {
                   new PatientLeadNurturing(){Id=1,LeadNurturinglist="Identify and move to Top of Mailbox",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Warm="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]",Cold="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]"},
                   new PatientLeadNurturing(){Id=2,LeadNurturinglist="Show up in Manager's Inbox",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Cold="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]"},
                   new PatientLeadNurturing(){Id=3,LeadNurturinglist="Show up in Leadership Inbox",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Cold="[{\"Type\":1,\"IsActive\":false,\"value\":\"null\"}]"},
                   new PatientLeadNurturing(){Id=4,LeadNurturinglist="Offer free Consultancy with medical Expert",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Cold="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]"},
                   new PatientLeadNurturing(){Id=5,LeadNurturinglist="Share Sucess stories",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Cold="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]"},
                   new PatientLeadNurturing(){Id=6,LeadNurturinglist="Send free Supplements",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]",Cold="[{\"Type\":1,\"IsActive\":true,\"value\":\"null\"}]"},
                    new PatientLeadNurturing(){Id=7,LeadNurturinglist="Offer Program discount",IsActive=true,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),
                                              Hot="[{\"Type\":2,\"IsActive\":false,\"value\":\"null\"}]",Warm="[{\"Type\":1,\"IsActive\":true,\"value\":\"20%\"}]",Cold="[{\"Type\":1,\"IsActive\":true,\"value\":\"20%\"}]"}
                });
                await SaveChangesAsync();
            }
        }
        private void UpdateAuditEntitiesProperties()
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(x => x.Entity is AuditableEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));
            foreach (var entry in modifiedEntries)
            {
                var entity = (AuditableEntity)entry.Entity;
                DateTime now = DateTime.UtcNow;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedDate = now;
                    entity.UpdatedDate = now;
                    if (httpContextAccessor != null)
                    {
                        entity.CreatedBy = httpContextAccessor.HttpContext != null ? new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) : Guid.Empty;
                        entity.UpdatedBy = httpContextAccessor.HttpContext != null ? new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) : Guid.Empty;
                    }
                }
                else
                {
                    entity.UpdatedDate = now;
                    entity.UpdatedBy = new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                }
            }
        }
        public override int SaveChanges()
        {
            UpdateAuditEntitiesProperties();
            return base.SaveChanges();
        }

        public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditEntitiesProperties();
            var returnVal = await base.SaveChangesAsync();
            ChangeTracker.Clear();
            return returnVal;
        }

    }
}
