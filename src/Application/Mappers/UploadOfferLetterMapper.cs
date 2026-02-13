using AutoMapper;
using Naava.Application.DTO.UploadOfferLetter;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class UploadOfferLetterMapper : Profile
    {
        public UploadOfferLetterMapper()
        {
            CreateMap<UploadOfferLetterRequest, UploadOfferLetter>();
            CreateMap<UploadOfferLetter, UploadOfferLetterResponse>();
            CreateMap<UploadOfferLetter, UploadOfferLetterFileResponse>().ForMember(dest => dest.document, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Deserialize<List<HireFile>>(src.Document)));
        }
    }
}
