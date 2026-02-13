using Naava.Core.Entities;

namespace Naava.Application.DTO.SetUp
{
    public record RoleDto
    {

        public RoleDto(string name, string code, string description, string shortlabel, RoleTypeEnum roletype)
        {
            Name = name;
            Code = code;
            Description = description;
            ShortLabel = shortlabel;
            RoleType = roletype;

        }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ShortLabel { get; set; }
        public RoleTypeEnum RoleType { get; set; }
    }
}
