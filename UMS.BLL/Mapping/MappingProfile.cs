using AutoMapper;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, Registration>()
                .ForMember(d => d.Id,
                    o => o.Ignore())
                .ForMember(d => d.RowVersion,
                    o => o.Ignore())
                .ForMember(d => d.Student,
                    o => o.Ignore())
                .ForMember(d => d.Course,
                    o => o.Ignore())
                .ForMember(d => d.Semester,
                    o => o.Ignore())
                .ForMember(d => d.RegistrationDate,
                    o => o.Ignore())
                .ForMember(d => d.CreatedBy,
                    o => o.Ignore())
                .ForMember(d => d.CreationDate,
                    o => o.Ignore())
                .ForMember(d => d.ModifiedBy,
                    o => o.Ignore())
                .ForMember(d => d.ModificationDate,
                    o => o.Ignore());

            CreateMap<Registration, RegistrationResponseDto>()
                .ForMember(d => d.StudentName,
                    o => o.MapFrom(s =>
                        s.Student.Fname + " " + s.Student.Lname))
                .ForMember(d => d.CourseName,
                    o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.CourseCode,
                    o => o.MapFrom(s => s.Course.Code))
                .ForMember(d => d.Credits,
                    o => o.MapFrom(s => s.Course.Credits))
                .ForMember(d => d.Day,
                    o => o.MapFrom(s => s.Course.Day))
                .ForMember(d => d.StartTime,
                    o => o.MapFrom(s => s.Course.StartTime))
                .ForMember(d => d.EndTime,
                    o => o.MapFrom(s => s.Course.EndTime))
                .ForMember(d => d.SemesterName,
                    o => o.MapFrom(s => s.Semester.Name));
        }
    }
}