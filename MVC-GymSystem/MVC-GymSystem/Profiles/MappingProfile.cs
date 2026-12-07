using AutoMapper;
using MVC_GymSystem.ViewModels.Members;
using MVC_GymSystem.Entities;
using MVC_GymSystem.ViewModels.MemberShip;
namespace MVC_GymSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
        }
        private void MapMember()
        {
            // From Member to Model View
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            // from Member to Member Details View
            CreateMap<Member, MemberDetailsViewModel>()
                    .ForMember(d => d.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNo} - {s.Address.Street} - {s.Address.City}"))
                    .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.MemberSubscription.Select(m => m.Plan.Name)))
                    .ForMember(d => d.MemberShipStartDate, opt => opt.MapFrom(s => s.MemberSubscription.Any()
                    ? s.MemberSubscription.First().StartDate.ToShortDateString() : null))
                    .ForMember(d => d.MemberShipEndDate, opt => opt.MapFrom(s => s.MemberSubscription.Any()
                    ? s.MemberSubscription.First().EndDate.ToShortDateString() : null))
                    .ForMember(d => d.MemberShipStatus, opt => opt.Ignore());

            // from create member view model to Member
            CreateMap<CreateMemberViewModel, Member>()
                    .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address
                    {
                        BuildingNo = s.BuildingNumber,
                        City = s.City,
                        Street = s.Street,
                    }
                        ));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNo))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNo = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapMemberShip()
        {
            CreateMap<Membership, MemberShipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plans, PlanSelectListViewModel>();
        }


    }
}
