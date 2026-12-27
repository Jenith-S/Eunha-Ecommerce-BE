using AutoMapper;
using Eunha.Applications.DTOs;
using Eunha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Applications.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<OrderItemDto, OrderItem>();


        }
    }
}
