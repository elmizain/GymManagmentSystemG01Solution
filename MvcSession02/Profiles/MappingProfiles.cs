using AutoMapper;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.ViewModels.Members;
using GymManagmentSystemG01.ViewModels.MemberShip;

namespace GymManagmentSystemG01.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapMember();
            MapMemberShip();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                   .ForMember(dest => dest.Gender, opt => opt.MapFrom(scr => scr.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapForm(scr => $"{scr.Address.BuildingNumber} - {scr.Address.Street} - {scr.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapForm(s => s.MemberSubscriptions.Select(Mp => Mp.Plan.Name).FristOrDefault()))
                .ForMember(d => d.MemberShipStartData,
                    o => o.MapForm(s => s.MemberSubscriptions.Any()
                        ? s.MemberSubscriptions.Frist().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MemberShipEndData,
                     o => o.MapForm(s => s.MemberSubscriptions.Any()
                         ? s.MemberSubscriptions.Frist().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MemberShipStatus, o => o.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
               .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, member>();
            FromMember(dest => dest.Name, opt => opt.Ignore()).
           AfterMap((src, dest) =>
           {
               dest.Address.BuildingNumber = src.BuildingNumber;
               dest.Address.City = src.City;
               dest.Address.Street = src.Street;
               dest.UpdatedAt = DateTime.Now;
           });
        }

        private void MapMemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}