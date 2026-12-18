using AutoMapper;
using MVC_GymSystem.Entities;
using MVC_GymSystem.ViewModels.Members;
using MVC_GymSystem.ViewModels.MemberShip;
using MVC_GymSystem.ViewModels.Sessions;
using MVC_GymSystem.ViewModels.Trainers;
namespace MVC_GymSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
            MapTrainer();
            MapSession();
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
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModels>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.ToString()))
                .ForMember(d => d.HiredDate, o => o.MapFrom(s => s.HiredDate.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNo} - {s.Address.Street} - {s.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.ToString()))
                .ForMember(d => d.HiredDate, o => o.MapFrom(s => s.HiredDate.ToShortDateString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNo} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.UpcomingSessionsCount, o => o.MapFrom(s =>
                    s.Session != null ? s.Session.Count(x => x.StartDate > DateTime.Now) : 0));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNo = s.BuildingNumber,
                    City = s.City,
                    Street = s.Street
                }))
                .ForMember(d => d.HiredDate, o => o.MapFrom(_ => DateTime.Now))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.Now))
                .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.Now));

            CreateMap<Trainer, UpdateTrainerViewModel>()
              .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNo))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.DateOfBirth, o => o.Ignore())
                .ForMember(d => d.Gender, o => o.Ignore())
                .ForMember(d => d.HiredDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address ??= new Address();
                    dest.Address.BuildingNo = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.Now))
                .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.Now))
                .ForMember(d => d.Trainer, o => o.Ignore());

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Trainer, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.UpdatedAt = DateTime.Now;
                });

            CreateMap<Trainer, TrainerSelectListViewModel>();
        }

    }
}
