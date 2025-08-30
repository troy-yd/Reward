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