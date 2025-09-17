using AutoMapper;
using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberDto>();
            CreateMap<CreateMemberDto, Member>();
            CreateMap<UpdateMemberDto, Member>();
            
            CreateMap<PointTransaction, PointTransactionDto>()
                .ForMember(dest => dest.TransactionTypeName, opt => opt.MapFrom(src => GetTransactionTypeName(src.TransactionType)));
            
            CreateMap<CreatePointTransactionDto, PointTransaction>();

            // Product mappings
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>();

            // Sale mappings
            CreateMap<Sale, CheckoutResponseDto>()
                .ForMember(dest => dest.IsSuccess, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.Message, opt => opt.MapFrom(src => "結帳成功"))
                .ForMember(dest => dest.SaleId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PointsEarned, opt => opt.MapFrom(src => src.PointsEarned))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount));
        }

        private static string GetTransactionTypeName(int transactionType)
        {
            return transactionType switch
            {
                1 => "加點",
                2 => "扣點",
                3 => "兌換",
                _ => "未知"
            };
        }
    }
}