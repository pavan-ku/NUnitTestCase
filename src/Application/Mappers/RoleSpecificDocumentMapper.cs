using AutoMapper;
using Naava.Application.DTO.RoleSpecificDocument;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class RoleSpecificDocumentMapper : Profile
    {
        public RoleSpecificDocumentMapper()
        {
            CreateMap<RoleSpecificDocumentRequest, RoleSpecificDocuments>().ReverseMap();
            CreateMap<RoleSpecificDocuments, RoleSpecificDocumentResponse>().ReverseMap();
        }
    }
}
