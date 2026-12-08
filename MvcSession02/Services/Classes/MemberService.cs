using GymManagmentSystemG01.Repositories.Classes;
using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.Members;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Reflection.Metadata.Ecma335;

namespace GymManagmentSystemG01.Services.Classes
{
    public class MemberService: IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper, IMemberShipRepository memberShipRepository,IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
            _membershipRepository = MemberShipRepository;
        }

        private const string photosFolder = "MemberPictures";
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if(await _memberRepository.AnyAsync(m=> m.phone == model.Phone, ct))
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, photosFolder, ct);

            if (string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct) > 0;
                        return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var member = await _memberRepository.GetAllAsync(ct);
            var ViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return ViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMemberShipAsync(memberId, now, ct);
            if (member is null) return null;
            var viewModel = _mapper.map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FristOrDefault();

            if (membership is not null)
                viewModel.MemberShipStatus = membership.Status;
            return ViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberid, CancellationToken ct = default)
        {
            var member = await _memberRepository.FristOrDefaultAsync(m => m.Id == memberid, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberid, CancellationToken ct = default)
        {
            var member = await _memberRepository.FristOrDefaultAsync(m => m.Id == memberid, tracking: true, ct: ct);
            if (member is null) return false;
            var now = DateTime.Now;
            if (await _memberShipRepository.AnyAsync(m => m.memberId == memberid && m.EndDate > now, ct))
                return false;
            var result =  await _memberRepository.DeleteAsync(member, ct) > 0;

            if(result && member.photo is not null)
            {
                _attachmentService.Delete(member.photo, photosFolder);
            }
            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FristOrDefaultAsync(m => m.Id == id,tracking:true, ct: ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email &&m.id !=id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.phone == model.Phone && m.id !=id, ct))
                return false;

            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
