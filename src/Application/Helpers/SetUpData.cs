using Naava.Application.DTO.SetUp;
using Naava.Application.DTO.Tenant;
using Naava.Core.Entities;

namespace Naava.Application.Helpers
{
    public class SetUpData
    {
        public static readonly TenantRequest TenantDefinition = new("Nuself", "Nuself", "WestCoastServer");
        public static readonly List<RoleDto> RoleDefinition = new()
        {
            new("Naava Admin","1","","Ad",RoleTypeEnum.HiddenFromClient),
            new("Marketing Executive", "2","","ME",RoleTypeEnum.Normal),
            new("Lead Coordinator", "3"," ","LC",RoleTypeEnum.Normal),
            new("Insurance Coordinator", "4","","LC", RoleTypeEnum.Normal ),
            new("Front Desk", "5","","FD",RoleTypeEnum.Normal),
            new("Patient", "6","","P", RoleTypeEnum.Normal),
            new("Medical Expert", "7"," ","ME",RoleTypeEnum.Normal),
            new("Medical Assistant", "8","","MA",RoleTypeEnum.Normal),
            new("Case Coordinator", "9","","CC",RoleTypeEnum.Normal),
            new("Practice Admin", "10","","PA",RoleTypeEnum.Normal),
            new("Practice Manager", "11","","PM",RoleTypeEnum.Normal),
            new("Practice Owner", "12","","PO",RoleTypeEnum.Normal),
            new("New Joinee", "13", "", "NJ", RoleTypeEnum.Normal ),
            new("Test User", "14", "", "TU", RoleTypeEnum.Normal  )
        };

        public static readonly List<UserDto> UserDefinition = new()
        {
            new("Nickol1@gmail.com","Nikol","Naava Admin", null),
            new("Linda1@gmail.com","Linda","Practice Admin",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("John@gmail2.com","John","Case Coordinator",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("George6@gmail.com","George","Practice Owner",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Steeve7@gmail.com","Steeve","Lead Coordinator",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Smith5@gmail.com","Smith","Insurance Coordinator",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Abraham4@gmail.com","Abraham","Medical Expert",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Sarah4@gmail.com","Sarah","New Joinee",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Jack8@gmail.com","Jack","Practice Manager",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Naava3@gmail.com","Naava","Marketing Executive",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Clara4@gmail.com","Clara","Front Desk",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Peter7@gmail.com","Peter","Patient",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Sk7@gmail.com","Sharath","Patient",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
            new("Andrew8@gmail.com","Andrew","Test User",new Guid("a42404b7-c693-4a97-b707-661432b23d01")),
        };

    }
}
