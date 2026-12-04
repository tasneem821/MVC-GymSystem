using AutoMapper;
using MVC_GymSystem.ViewModels.Members;
using MVC_GymSystem.Entities;
namespace MVC_GymSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            // From Member to Model View
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        }
    }
}
