using AutoMapper;
using Naava.Application.DTO.SignDocuments;
using Naava.Core.Entities;


namespace Naava.Application.Mappers
{
    public class SignDocumentsMapperProfile : Profile
    {
        public SignDocumentsMapperProfile()
        {
            CreateMap<SignDocumentsRequest, SignDocuments>();
            CreateMap<SignDocuments, SignDocumentsResponse>().IncludeAllDerived().ReverseMap();

        }
    }
}
