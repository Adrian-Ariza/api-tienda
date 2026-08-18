using AutoMapper;
using API_TIENDA.Models;
using API_TIENDA.DTOs;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
    
        CreateMap<VentaDTO, Venta>();

        
    }
}

