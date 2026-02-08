using AutoMapper;
using FinanceTracker.Api.DTOs;
using FinanceTracker.Domain.Entities;

namespace FinanceTracker.Application.Services;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Transaction, TransactionDto>()
            .ForMember(dest => dest.CategoryName,
                       opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<CreateTransactionDto, Transaction>();
        CreateMap<UpdateTransactionDto, Transaction>();
    }
}
 