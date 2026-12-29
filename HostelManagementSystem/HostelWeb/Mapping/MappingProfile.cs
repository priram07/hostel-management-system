using AutoMapper;
using HostelWeb.DTOs;

namespace HostelWeb.Mapping
{
    // Read DTO
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RoomReadDTO, RoomUpdateDTO>();

            CreateMap<StudentReadDTO, StudentUpdateDTO>();

            CreateMap<AllocationReadDTO, AllocationUpdateDTO>();

            CreateMap<PaymentReadDTO, PaymentUpdateDTO>();

            CreateMap<ComplaintReadDTO, ComplaintUpdateDTO>();

            CreateMap<NoticeReadDTO, NoticeUpdateDTO>();

            CreateMap<UserReadDTO, UserUpdateDTO>();
        }
    }
}
