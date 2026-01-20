using AutoMapper;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() 
        {
            CreateMap<Account, AuthenticateResponse>();
            CreateMap<Account, AccountResponse>();
        }
    }
}
