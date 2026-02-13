
//using AuthPermissions.BaseCode.SetupCode;
//using Naava.Core.DTO;

//namespace Naava.WebAPI.PermissionsCode
//{
//    public static class NaavaAppAuthSetupData
//    {
//        public static readonly List<BulkLoadRolesDto> RolesDefinition = new()
//        {
//            //new("SuperAdmin", "Super admin - only use for setup", "AccessAll"),
//            //new("Practice Admin","practice admin support","UserRead"),
//            //new("Practice Manager","Administration of practice","UserRead,UserSync"),
//            //new("Lead Coordinator",)

//            new("Naava Admin", "Super admin - only use for setup", "AccessAll"),
//            new("Practice Admin", "Admin operations", "UserRead"),
//                //, UserSync, UserChange, UserRemove,ListDbsWithTenants, MoveTenantDatabase, ListDatabaseInfos, AddDatabaseInfo, UpdateDatabaseInfo, RemoveDatabaseInfo"),
//            new("Lead Coordinator","Communicating with leads","UserRead"),
//            new("Insurance Coordinator","Handling all the insurance related works","UserRead"),
//            new("Marketing Executive","Acquiring new Customers","UserRead"),
//            new("Medical Expert","Medical Care","UserRead"),
//            new("Medical Assistant","Supporting Medical Expert","UserRead"),
//            new("Case Coordinator","Handling Medical care plan","UserRead"),
//            new("Practice Manager","Administration of practice","UserRead,RoleRead"),
//            new("Practice Owner","Growth and Profitability of Practice","UserRead,InvoiceRead,InvoiceCreate"),
//            new("Patient","Patient page access","UserRead"),
//            new("New Joinee","New Joinee page access","UserRead"),
//            new("Test User","Test User page access","UserRead"),
//            new("Front Desk","Front Desk page access","UserRead"),
//        };

//        public static readonly List<SeedTenantDto> TenantDefinition = new()
//        {
//            new("Nuself",null,true,"Nuself")
//            //new("string",null,true,"string")
//        };

//        public static readonly List<BulkLoadUserWithRolesTenant> UsersRolesDefinition = new()
//        {
//            new ("Nickol1@gmail.com", null, "Naava Admin"),
//            new ("Linda1@gmail.com", null, "Practice Owner,Practice Manager,Practice Admin"),
//            new("John@gmail2.com", null, "Lead Coordinator, Insurance Coordinator,Case Coordinator"),
//            new ("Naava3@gmail.com", null, "Marketing Executive,Medical Expert,Medical Assistant"),
//            //Company admins.
//            //new ("Naavaadmin4@gmail.com", null,
//            //    "Practice Manager", tenantNameForDataKey: "Nuself"),
//            //new("Naavaadmin2@gmail.com", null,
//            //    "Tenant User, Tenant Admin", tenantNameForDataKey: "Apollo"),
//            //Company users.

//            new ("George6@gmail.com", null,
//                "Practice Owner", tenantNameForDataKey: "Nuself"),
//            new ("Steeve7@gmail.com", null,
//                "Lead Coordinator", tenantNameForDataKey: "Nuself"),
//            new ("Smith5@gmail.com", null,
//                "Insurance Coordinator", tenantNameForDataKey: "Nuself"),
//            new ("Abraham4@gmail.com", null,
//                "Medical Expert", tenantNameForDataKey: "Nuself"),
//            new ("Sarah4@gmail.com", null,
//                "New Joinee", tenantNameForDataKey: "Nuself"),
//            new ("Andrew8@gmail.com", null,
//                "Test User", tenantNameForDataKey: "Nuself"),
//            new ("Clara4@gmail.com", null,
//                "Front Desk", tenantNameForDataKey: "Nuself"),
//            new ("Peter7@gmail.com", null,
//               "Patient", tenantNameForDataKey: "Nuself"),
//            new ("Jack8@gmail.com", null, "Practice Manager", tenantNameForDataKey: "Nuself"),
//            new ("Henry9@gmail.com", null, "Medical Assistant", tenantNameForDataKey: "Nuself"),
//        };
//    }
//}
