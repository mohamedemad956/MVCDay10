using AutoMapper;
using Day02.Models;
using Day02.ViewModels;

namespace Day02.Profiles
{
    public class TeacherProfile : Profile
    {
        public TeacherProfile()
        {
            // 🟢 التحويل من Model إلى ViewModel
            CreateMap<Teacher, TeacherViewModel>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name));

            // 🔵 التحويل من ViewModel إلى Model
            CreateMap<TeacherViewModel, Teacher>();
        }
    }
}
