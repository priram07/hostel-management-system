using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;

namespace HostelAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Room
            CreateMap<Room, RoomReadDTO>();
            CreateMap<RoomCreateDTO, Room>();
            CreateMap<RoomUpdateDTO, Room>();

            // Student
            CreateMap<Student, StudentReadDTO>();
            CreateMap<StudentCreateDTO, Student>();
            CreateMap<StudentUpdateDTO, Student>();

            // Allocation
            CreateMap<Allocation, AllocationReadDTO>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student != null ? s.Student.Name : string.Empty))
                .ForMember(d => d.RoomNo, o => o.MapFrom(s => s.Room != null ? s.Room.RoomNo : string.Empty))
                .ForMember(d => d.IsActive, o => o.MapFrom(s => s.ToDate == null || s.ToDate >= DateTime.Today));
            CreateMap<AllocationCreateDTO, Allocation>();
            CreateMap<AllocationUpdateDTO, Allocation>();

            // Payment
            CreateMap<Payment, PaymentReadDTO>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student != null ? s.Student.Name : string.Empty));
            CreateMap<PaymentCreateDTO, Payment>();
            CreateMap<PaymentUpdateDTO, Payment>();

            // Complaint
            CreateMap<Complaint, ComplaintReadDTO>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student != null ? s.Student.Name : string.Empty));
            CreateMap<ComplaintCreateDTO, Complaint>();
            CreateMap<ComplaintUpdateDTO, Complaint>();

            // Notice
            CreateMap<Notice, NoticeReadDTO>();
            CreateMap<NoticeCreateDTO, Notice>();
            CreateMap<NoticeUpdateDTO, Notice>();

            // User (password is hashed in UserService, never mapped)
            CreateMap<User, UserReadDTO>();
            CreateMap<UserCreateDTO, User>().ForMember(d => d.PasswordHash, o => o.Ignore());
            CreateMap<UserUpdateDTO, User>().ForMember(d => d.PasswordHash, o => o.Ignore());
        }
    }
}
