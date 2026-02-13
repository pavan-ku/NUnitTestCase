using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Naava.Core.Entities;
using Naava.Core.Entities.BaseEntity;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Naava.Infrastructure.Context
{
    public partial class UserDbContext : IdentityDbContext<
         User, Role, Guid,
         UserClaim, UserRole, UserLogin,
         RoleClaim, UserToken>
    {
        private readonly string _connectionString = string.Empty;
        private const string PredefinedQuestionnaireJsonFile = "Predefinedquestionnaire.json";
        private const string CountryJsonFile = "Country.json";

        public UserDbContext()
        {

        }
        public UserDbContext(DbContextOptions<UserDbContext> options)
            : base(options)
        {

        }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<UserTenant> UserTenants { get; set; }
        public DbSet<CommunicationDetail> CommunicationDetails { get; set; }
        public DbSet<EmployeeDetail> EmployeeDetails { get; set; }
        public DbSet<BankDetail> BankDetails { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<States> States { get; set; }
        public DbSet<Modules> Modules { get; set; }
        public DbSet<PredefinedQuestionnaire> predefinedQuestionnaires { get; set; }
        public DbSet<MedicalServiceEntity> MedicalServices { get; set; }
        public DbSet<TenantBasicDetail> TenantBasicDetail { get; set; }
        public DbSet<Facility> Facility { get; set; }
        public DbSet<UserThemePreference> ApplicationUserPreferances { get; set; }
        public DbSet<TenantThemePreference> TenantThemePreferences { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<TenantPaymentNEmailDetails> TenantPaymentNEmailDetails { get; set; }
        public DbSet<PreviousPassword> PreviousPasswords { get; set; }
        public DbSet<RegistrationOTP> RegistrationOTPs { get; set; }
        public DbSet<UserOTP> UserOTPs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                    .WithOne(e => e.User)
                    .HasForeignKey(uc => uc.UserId)
                    .IsRequired();

                // Each User can have many UserLogins
                b.HasMany(e => e.Logins)
                    .WithOne(e => e.User)
                    .HasForeignKey(ul => ul.UserId)
                    .IsRequired();

                // Each User can have many UserTokens
                b.HasMany(e => e.Tokens)
                    .WithOne(f => f.User)
                    .HasForeignKey(ut => ut.UserId)
                    .IsRequired();

                // Each User can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(f => f.User)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();

                b.HasMany(e => e.UserTenants)
                .WithOne(f => f.User)
                .HasForeignKey(g => g.UserId);

                b.HasMany(e => e.UserAddresses)
                .WithOne(f => f.User)
                .HasForeignKey(g => g.UserId);

                b.HasMany(e => e.CommunicationDetails)
                .WithOne(f => f.User)
                .HasForeignKey(g => g.UserId);

                b.HasMany(y => y.EmployeeDetails)
                .WithOne(a => a.User)
                .HasForeignKey(s => s.UserId);

                b.HasMany(y => y.BankDetails)
               .WithOne(a => a.User)
               .HasForeignKey(s => s.UserId);

                b.HasMany(y => y.PreviousPasswords)
             .WithOne(a => a.User)
             .HasForeignKey(s => s.UserId);

                b.HasOne(y => y.UserOTP)
                .WithOne(a => a.User)
                .HasForeignKey<UserOTP>(s => s.UserId);

            });

            modelBuilder.Entity<Role>(b =>
            {
                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                // Each Role can have many associated RoleClaims
                b.HasMany(e => e.RoleClaims)
                    .WithOne(e => e.Role)
                    .HasForeignKey(rc => rc.RoleId)
                    .IsRequired();
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.ToTable("Address");
                entity.HasOne(s => s.State).WithMany(a => a.Addresses).HasForeignKey(fk => fk.StateId);
                entity.HasOne(s => s.UserAddress).WithOne(a => a.Address).HasForeignKey<UserAddress>(fk => fk.AddressId);
            });

            modelBuilder.Entity<Facility>(entity =>
            {
                entity.ToTable("Facility");
                entity.HasOne(x => x.TenantBasicDetail).WithMany(x => x.Facility).HasForeignKey(fk => fk.TenantBasicDetailId);
            });

            modelBuilder.Entity<TenantBasicDetail>(entity =>
            {
                entity.ToTable("TenantBasicDetails");
                entity.HasOne(x => x.Tenant).WithMany(x => x.TenantBasicDetails).HasForeignKey(fk => fk.TenantId);
            });

            modelBuilder.Entity<UserThemePreference>(entity =>
            {
                entity.ToTable("ApplicationUserPreferance");
                entity.HasOne(sd => sd.User).WithOne(s => s.ApplicationUserPreferance).HasForeignKey<UserThemePreference>(sd => sd.UserId);

            });
            modelBuilder.Entity<TenantThemePreference>(entity =>
            {
                entity.ToTable("TenantThemePreference");
                entity.HasOne<Tenant>(sd => sd.Tenant).WithOne(s => s.TenantThemePreference).HasForeignKey<TenantThemePreference>(sd => sd.TenantId);

            });
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("Tenants");
                entity.HasMany(x => x.UserTenants).WithOne(y => y.Tenant).HasForeignKey(z => z.TenantId);
            });
            modelBuilder.Entity<TenantPaymentNEmailDetails>(entity =>
            {
                entity.ToTable("PaymentGatewayDetails");
                entity.HasOne(x => x.Tenant).WithOne(y => y.TenantPaymentNEmailDetails).HasForeignKey<TenantPaymentNEmailDetails>(z => z.TenantId);
            });

            OnModelCreatingPartial(modelBuilder);

        }



        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        public async Task SeedData()
        {

            if (!await this.States.AnyAsync())
            {
                await this.States.AddRangeAsync(new List<States>()
                {
                    new States(){Name="Alabama",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new States(){Name="Alaska", IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new States(){Name="Arizona",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Arkansas",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new States(){Name="California",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                     new States(){Name="Colorado",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                     new States() {Name="Connecticut",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                    new States(){Name="Delaware",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Florida",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new  States(){Name="Georgia",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")  },
                   new States(){Name="Hawaii",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Idaho",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Illinois",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Indiana",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Iowa",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Kansas",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Kentucky",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Louisiana",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                   new States(){Name="Maine",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Maryland",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy= new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Massachusetts",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Michigan",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy= new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Minnesota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Mississippi",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Missouri",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Montana",IsDeleted=false,CreatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7"),UpdatedBy=new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Nebraska",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Nevada",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="New Hampshire",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="New Jersey",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="New Mexico",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="New York",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="North Carolina",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="North Dakota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Ohio",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Oklahoma",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Oregon",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Pennsylvania",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Rhode Island",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="South Carolina",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="South Dakota",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Tennessee",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Texas",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Utah",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Vermont",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="Virginia",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States()  {Name="Washington",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States() {Name="West Virginia",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Wisconsin",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                  new States(){Name="Wyoming",IsDeleted=false,CreatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7"), UpdatedBy = new Guid("863a9c70-5b44-427c-b765-08db946380d7")},
                });
                await SaveChangesAsync();
            }
            if (!await this.Countries.AnyAsync())
            {
                var countries = new List<Country>();
                string jsonfile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CountryJsonFile);
                using (StreamReader r = new StreamReader(jsonfile))
                {
                    string json = await r.ReadToEndAsync();
                    countries = JsonConvert.DeserializeObject<List<Country>>(json);
                }
                await this.Countries.AddRangeAsync(countries);
                await SaveChangesAsync();

            }
            if (!this.predefinedQuestionnaires.Any())
            {
                PredefinedQuestionnaire questionnaire = new();
                var filename = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PredefinedQuestionnaireJsonFile);
                if (File.Exists(filename))
                {
                    questionnaire.Questionnaire = File.ReadAllText(filename);
                    this.AddRange(questionnaire);
                    await SaveChangesAsync();
                }
            }
            if (!await this.ApplicationUserPreferances.AnyAsync())
            {
                var alluser = await this.Users.ToListAsync();
                foreach (var user in alluser)
                {
                    var seedData = new List<UserThemePreference>
                    {
                        new UserThemePreference
                        {
                            UserId=user.Id,
                            PreferedTheme="[{\"themeName\":\"naava-light-one-theme\", \"name\":\"mycustomtheme\",\"primaryColor\":\"#ff1744\",\"accentColor\":\"#d500f9\",\"warnColor\":\"#76ff03\",\"isActive\":\"true\"},{\"themeName\":\"naava-light-second-theme\", \"name\":\"My-Theme-Second\",\"primaryColor\":\"#ffea00\",\"accentColor\":\"#8d6e63\",\"warnColor\":\"#ff1744\",\"isActive\":\"false\"},{\"themeName\":\"naava-dark-one-theme\", \"name\":\"My-Theme-Third\",\"primaryColor\":\"#ff80ab\",\"accentColor\":\"#7c4dff\",\"warnColor\":\"#ffea00\",\"isActive\":\"false\"},{\"themeName\":\"naava-dark-second-theme\", \"name\":\"My-Theme-Four\",\"primaryColor\":\"#d500f9\",\"accentColor\":\"#3d5afe\",\"warnColor\":\"#ff9100\",\"isActive\":\"false\"}]",
                             IsActive=true,
                             CreatedBy=user.Id,
                             UpdatedBy=user.Id

                        }
                    };
                    await this.ApplicationUserPreferances.AddRangeAsync(seedData);
                }
                await SaveChangesAsync();

            }
            if (!await this.TenantThemePreferences.AnyAsync())
            {
                var AllTenants = await this.Tenants.ToListAsync();
                foreach (var item in AllTenants)
                {
                    var seedtenantTheme = new List<TenantThemePreference>
                    {
                        new TenantThemePreference
                        {
                            TenantId=item.TenantId,
                            PreferedTheme="[{\"themeName\":\"naava-light-one-theme\", \"name\":\"mycustomtheme\",\"primaryColor\":\"#ff1744\",\"accentColor\":\"#d500f9\",\"warnColor\":\"#76ff03\",\"isActive\":\"true\"},{\"themeName\":\"naava-light-second-theme\", \"name\":\"My-Theme-Second\",\"primaryColor\":\"#ffea00\",\"accentColor\":\"#8d6e63\",\"warnColor\":\"#ff1744\",\"isActive\":\"false\"},{\"themeName\":\"naava-dark-one-theme\", \"name\":\"My-Theme-Third\",\"primaryColor\":\"#ff80ab\",\"accentColor\":\"#7c4dff\",\"warnColor\":\"#ffea00\",\"isActive\":\"false\"},{\"themeName\":\"naava-dark-second-theme\", \"name\":\"My-Theme-Four\",\"primaryColor\":\"#d500f9\",\"accentColor\":\"#3d5afe\",\"warnColor\":\"#ff9100\",\"isActive\":\"false\"}]",
                            IsActive= true,
                            CreatedBy=item.TenantId,
                            UpdatedBy= item.TenantId

                        }
                    };
                    await this.TenantThemePreferences.AddRangeAsync(seedtenantTheme);

                }
                await SaveChangesAsync();

            }

        }



        public IHttpContextAccessor httpContextAccessor { get; set; }
        private void UpdateAuditEntitiesProperties()
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(x => x.Entity is IAuditableEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));
            foreach (var entry in modifiedEntries)
            {
                var entity = (IAuditableEntity)entry.Entity;
                DateTime now = DateTime.UtcNow;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedDate = now;
                    entity.UpdatedDate = now;
                    if (httpContextAccessor != null)
                    {
                        entity.CreatedBy = httpContextAccessor.HttpContext != null ? string.IsNullOrEmpty(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) ? Guid.Empty : new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) : Guid.Empty;
                        entity.UpdatedBy = httpContextAccessor.HttpContext != null ? string.IsNullOrEmpty(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) ? Guid.Empty : new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) : Guid.Empty;
                    }
                }
                else
                {
                    entity.UpdatedDate = now;
                    if (httpContextAccessor != null)
                    {
                        entity.UpdatedBy = httpContextAccessor.HttpContext != null ? string.IsNullOrEmpty(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) ? Guid.Empty : new Guid(httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value) : Guid.Empty;
                    }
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
