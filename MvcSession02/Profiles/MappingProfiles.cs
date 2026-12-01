using AutoMapper;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.ViewModels.Members;

namespace GymManagmentSystemG01.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            MapMember()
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
        }
    }
