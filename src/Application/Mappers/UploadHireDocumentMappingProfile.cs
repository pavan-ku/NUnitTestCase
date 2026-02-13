using AutoMapper;
using Naava.Application.DTO.UploadHireDocument;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class UploadHireDocumentMappingProfile : Profile
    {
        public UploadHireDocumentMappingProfile()
        {
            CreateMap<UploadHireDocumentRequest, UploadHireDocument>();

            CreateMap<UploadHireDocument, UploadHireDocumentFileResponse>()
                .ForMember(dest => dest.HireDocuments, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Deserialize<List<CretificateFileDetails>>(src.HireDocuments)));

            CreateMap<UploadHireDocument, UploadHireDocumentResponse>();
        }
    }
}
