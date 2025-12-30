using AutoMapper;
using Company.Resources.Core.DTO;
using Company.Resources.Core.Entities;
using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ГОСТ
            CreateMap<Gost, GostDto>();
            CreateMap<CreateGostDto, Gost>();
            CreateMap<UpdateGostDto, Gost>();

            // Ресурс
            CreateMap<Resource, ResourceDto>()
            .ForMember(dest => dest.GostName, opt => opt.MapFrom(src => src.Gost.Name));
            CreateMap<CreateResourceDto, Resource>();
            CreateMap<UpdateResourceDto, Resource>();

            // Потоки ресурсов
            CreateMap<ResourceFlow, ResourceFlowDto>()
            .ForMember(dest => dest.ResourceName, opt => opt.MapFrom(src => src.Resource.Name));
            CreateMap<CreateResourceFlowDto, ResourceFlow>();
            CreateMap<UpdateResourceFlowDto, ResourceFlow>();

        }
    }
}
