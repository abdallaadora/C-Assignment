using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberService (IUnitOfWork unitOfWork, IMapper mapper)
        {
          _unitOfWork = unitOfWork;
            _mapper = mapper;
        }



        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll();

            if (Members == null || !Members.Any()) return [];

            //Member - MemberViewModel =>Manual Mapping
            //var MemberViewModel = new List<MemberViewModel>();
            #region Way01
            //foreach (var Member in Members)
            //{

            //    var memberViewModel = new MemberViewModel()
            //    {
            //        Id = Member.Id,
            //        Name = Member.Name,
            //        Phone = Member.Phone,
            //        Email = Member.Email,
            //        Photo = Member.Photo,
            //        Gender = Member.Gender.ToString(),

            //    };
            //    MemberViewModel.Add(memberViewModel);
            //} 
            #endregion

            var MappedMembers = _mapper.Map<IEnumerable<MemberViewModel>>(Members);

            return MappedMembers;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                //Check Email Is Exist
                //Check Phone Is Exist

                if (IsEmailExists(createMember.Email) || IsPhoneExists(createMember.Phone)) return false;

                //CreateMemberViewModel - Member ==> Mapping
                var MappedMember = _mapper.Map<CreateMemberViewModel, Member>(createMember);
                _unitOfWork.GetRepository<Member>().Add(MappedMember);
                return _unitOfWork.SaveChanges()  > 0;
            }
            catch
            {
                return false;
            }

        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member == null) return null;

            // Member - MemberViewModel ==> Manual Mapping

            var MappedviewModel = _mapper.Map<MemberViewModel>(member);

            var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>()
                          .GetAll(X => X.MemberId == MemberId && X.Status == "Active").FirstOrDefault();

            if (ActiveMemberShip is not null)
            {
                MappedviewModel.MemberShipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                MappedviewModel.MemberShipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                MappedviewModel.PlanName = plan?.Name;

            }

            return MappedviewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord == null) return null;
            // HealthRecored - HealthrecordViewModel => mapping



            return _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);

        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member == null) return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {

                

                var MemberRepo = _unitOfWork.GetRepository<Member>();
                var emailExit = MemberRepo
                    .GetAll(X => X.Email == memberToUpdate.Email && X.Id != Id).Any();

                var phoneExit = MemberRepo
                  .GetAll(X => X.Phone == memberToUpdate.Phone && X.Id != Id).Any();

                if (emailExit || phoneExit) return false;

                var member = MemberRepo.GetById(Id);
                if (member == null) return false;

                _mapper.Map(memberToUpdate, member);


                MemberRepo.Update(member);
                return _unitOfWork.SaveChanges()> 0;


            }
            catch
            {
                return false;
            }
        }

        public bool RemoveMember(int MemberId)
        {
            try
            {
                var MemberRepo = _unitOfWork.GetRepository<Member>();
                var MemberShipRepo = _unitOfWork.GetRepository<MemberShip>();
                var member = MemberRepo.GetById(MemberId);
                if (member == null) return false;

                var SessionIds = _unitOfWork.GetRepository<MemberSession>().
                   GetAll(X => X.MemberId == MemberId).Select(X => X.SessionId);

                var HasActiveMemberSession = _unitOfWork.GetRepository<Session>()
                    .GetAll(X => SessionIds.Contains(X.Id) && X.StartDate > DateTime.Now ).Any();

                if (HasActiveMemberSession) return false;
                var MemberShips = MemberShipRepo.GetAll(X => X.MemberId == MemberId);

                if (MemberShips.Any())
                {
                    foreach (var membership in MemberShips)
                        MemberShipRepo.Delete(membership);
                }


                MemberRepo.Delete(member);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExists(string Email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == Email).Any();
        }

        private bool IsPhoneExists(string Phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == Phone).Any();
        }


        #endregion
    }
}
