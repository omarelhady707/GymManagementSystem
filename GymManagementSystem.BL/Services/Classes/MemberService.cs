using AutoMapper;
using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.BLL.Services.interfaces;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _mapper;
        
        public MemberService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _mapper= mapper;
            _unitofwork=unitOfWork;
        }

        public async Task<bool> AddMemberDtosAsync(CreateMemberDto member, CancellationToken cancellationToken)
        {
            var EmailExist = await _unitofwork.GetRepo<Member>().AnyAsync(t => t.Email == member.Email,cancellationToken);
            var PhoneExist = await _unitofwork.GetRepo<Member>().AnyAsync(t => t.Phone == member.Phone,cancellationToken);
            if(EmailExist || PhoneExist)
            {
                return false;
            }
            var newmember = _mapper.Map<Member>(member);
                
            
            
              _unitofwork.GetRepo<Member>().ADD(newmember);
            var res = await _unitofwork.SaveChangesAsync(cancellationToken);

            return res;
            

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _unitofwork.GetRepo<Member>().GetByIDAsync(id, cancellationToken,traking:true);
            if(member == null)
                return false;
            var booking =await _unitofwork.GetRepo<Booking>().AnyAsync(b => b.MemberId==member.Id&& b.Session.StartDate >= DateTime.Now);
            if (booking)
                return false;
            _unitofwork.GetRepo<Member>().Delete(member);
            var res = await _unitofwork.SaveChangesAsync(cancellationToken);
            return res;
        }

        public async Task<HealthRecordDto?> GetHealthRecordByMemberIdsAsync(int id, CancellationToken cancellationToken)
        {
            var member =await _unitofwork.GetRepo<Member>().FirstOrDefualt(m => m.Id == id, cancellationToken);
            Console.WriteLine(id);
            //Console.WriteLine(member?.Id);
            
            if (member==null)
                return null;
            var healthrec = await _unitofwork.GetRepo<HealthRecord>().FirstOrDefualt(h => h.Id == member.HealthRecordId);
            return _mapper.Map<HealthRecordDto?>(healthrec);
            
        }

        public async Task<MembersDto?> GetMemberByIdsAsync(int  id, CancellationToken cancellationToken)
        {
        var isExist = await _unitofwork.GetRepo<Member>().AnyAsync(m=>m.Id ==id,cancellationToken);
        
            if (!isExist)
                return null;
            var res = await _unitofwork.GetRepo<Member>().GetByIDAsync(id, cancellationToken);
            var mem = _mapper.Map<MembersDto>(res);
            var memberShip = await _unitofwork.GetRepo<MemberShip>().FirstOrDefualt(m => m.MemberId == res.Id && m.CreateAt < DateTime.Now);
            if(memberShip != null)
            {
                mem.MemberShipStartDate=memberShip.CreateAt.ToShortDateString();
                mem.MemberShipEndDate=memberShip.EndDate.ToShortDateString();
                mem.PlanName = memberShip.Plan.Name;
            }

            
            return mem;

        }

        public async Task<IEnumerable<MembersDto>> GetMembersDtosAsync(CancellationToken cancellationToken)
        {
            var members =await _unitofwork.GetRepo<Member>().GetAllAsync(ct: cancellationToken);
            if (!members.Any())
                return [];
            var membersDto = _mapper.Map< IEnumerable< MembersDto> >(members);
            return membersDto;
        }

        public async Task<MemberToUpdateDto?> GetMemberToUpdatesAsync(int id, CancellationToken cancellationToken)
        {
            var mem = await _unitofwork.GetRepo<Member>().GetByIDAsync(id, cancellationToken);
            if (mem == null)
            {
                return null;
            }
            return _mapper.Map<MemberToUpdateDto>(mem);
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateDto member, CancellationToken cancellationToken)
        {
            var mem = await _unitofwork.GetRepo<Member>().GetByIDAsync(id, cancellationToken);
            var emailexist= await _unitofwork.GetRepo<Member>().AnyAsync(m=>m.Email == member.Email && m.Id!=mem.Id);
            var phoneexist= await _unitofwork.GetRepo<Member>().AnyAsync(m=>m.Phone == member.Phone && m.Id!=mem.Id);
            if(emailexist || phoneexist)
            {
                return false;
            }
            mem.Email = member.Email;
            mem.Address.BuildingNumber = member.BuildingNumber;
            mem.Address.City = member.City;
            mem.Address.Street = member.Street;
            mem.Phone = member.Phone;
            _unitofwork.GetRepo<Member>().Update(mem);
            var res =await  _unitofwork.SaveChangesAsync(cancellationToken);
            return res;

        }
    }
}
