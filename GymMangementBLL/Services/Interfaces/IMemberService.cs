using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementBLL.Services.ViewModels.MemberViewModels;

namespace GymMangementBLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMember(CreateMemberViewModel member);
        bool RemoveMember(int memberId);
        MemberViewModel? GetMemberViewDetails(int memberId);

        HealthRecordViewModel GetMemberHealthRecord(int memberId);
        bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel model);
        MemberToUpdateViewModel? GetMemberToUpdate(int memberId);

    }
}
