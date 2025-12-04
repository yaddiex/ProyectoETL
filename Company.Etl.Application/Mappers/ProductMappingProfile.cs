using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using AutoMapper;
using Company.Etl.Domain.Entities;
using System.Globalization;

namespace Company.Etl.Application.Mappers
{

    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<RawProduct, DomainProduct>()
                .ForMember(
                    dest => dest.ProductCode,
                    opt => opt.MapFrom(src => src.ProductId) // Mapeo directo/normalización de nombre
                )
                .ForMember(
                    dest => dest.UnitPrice,
                    opt => opt.MapFrom(src => ParseDecimal(src.PriceString)) // Conversión y manejo de errores
                )
                .ForMember(
                    dest => dest.Stock,
                    opt => opt.MapFrom(src => ParseInt(src.StockQuantity)) // Conversión
                )
                .ForMember(dest => dest.EtlBatchId, opt => opt.Ignore()) // Ignorado, se setea en el Transformer
                .ForMember(dest => dest.EtlTimestamp, opt => opt.Ignore())
                .ForMember(dest => dest.SourceSystem, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore()); // Regla de negocio, se setea en el Transformer
        }

        // Función auxiliar para parsear decimales de forma robusta
        private decimal ParseDecimal(string value)
        {
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }
            return 0m; // Valor por defecto en caso de error de parseo
        }

        // Función auxiliar para parsear enteros
        private int ParseInt(string value)
        {
            if (int.TryParse(value, out var result))
            {
                return result;
            }
            return 0;
        }
    }
}
