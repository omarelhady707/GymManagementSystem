using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MembersDto>>GetMembersDtosAsync(CancellationToken cancellationToken);
        public Task<bool>AddMemberDtosAsync(CreateMemberDto member,CancellationToken cancellationToken);
        public Task<MembersDto?>GetMemberByIdsAsync(int id,CancellationToken cancellationToken);
        public Task<MemberToUpdateDto?>GetMemberToUpdatesAsync(int id,CancellationToken cancellationToken);
        public Task<bool>UpdateMemberAsync(int id,MemberToUpdateDto member,CancellationToken cancellationToken);
        public Task<bool>DeleteMemberAsync(int id,CancellationToken cancellationToken);
        public Task<HealthRecordDto?>GetHealthRecordByMemberIdsAsync(int id,CancellationToken cancellationToken);
    }
}
