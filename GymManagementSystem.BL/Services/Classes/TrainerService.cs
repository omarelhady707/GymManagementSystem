using AutoMapper;
using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.BLL.DTOS.Trainer;
using GymManagementSystem.BLL.Services.interfaces;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper; 

        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork= unitOfWork;
            _mapper  = mapper;
        }

        public async Task<bool> AddTrainer(CreateTrainerDto createtrainerdto, CancellationToken ct = default)
        {
            var isexist= await _unitOfWork.GetRepo<Trainer>().AnyAsync(t=>t.Email ==  createtrainerdto.Email && t.Phone == createtrainerdto.Phone );
            if (isexist)
                return false;
            var trainer =  _mapper.Map<Trainer>(createtrainerdto);
              _unitOfWork.GetRepo<Trainer>().ADD(trainer);
            var res = await _unitOfWork.SaveChangesAsync(ct);
             return res;
        }

        public async Task<bool> DeleteTrainer(int id, CancellationToken cancellationToken)
        {
            var idexist = await _unitOfWork.GetRepo<Trainer>().AnyAsync(t => t.Id == id);
            if (!idexist)
                return false;
            var existsessions= await _unitOfWork.GetRepo<Session>().AnyAsync(s=>s.TrainerId==id && s.StartDate > DateTime.Now);
            if(existsessions)
                return false;
            var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIDAsync(id,cancellationToken);
            _unitOfWork.GetRepo<Trainer>().Delete(trainer);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> EditTrainer(int id,TrainerUpdateDto trainerDto, CancellationToken ct = default)
        {
            var idexist = await _unitOfWork.GetRepo<Trainer>().AnyAsync(t=>t.Id ==  id );
            if (!idexist)
                return false;
            var trainer  = await _unitOfWork.GetRepo<Trainer>().GetByIDAsync(id,ct);
            if (trainer ==null)
                return false;
          var exist=  await _unitOfWork.GetRepo<Trainer>().AnyAsync(t=>(t.Phone == trainerDto.Phone  || t.Email ==trainerDto.Email) && t.Id!= id);
            if(exist)
                return false;
            trainer.Address.BuildingNumber = trainerDto.BuildingNumber;
            trainer.Address.City = trainerDto.City;
            trainer.Address.Street = trainerDto.Street;
            trainer.Phone = trainerDto.Phone;
            trainer.Specialties = trainerDto.Specialties;
            trainer.Email = trainerDto.Email;

             _unitOfWork.GetRepo<Trainer>().Update(trainer);
          var res=  await _unitOfWork.SaveChangesAsync(ct);
            return res;
        }

        public async Task<IEnumerable<TrainerDto>> GetAllTrainers(bool traking = false, CancellationToken ct = default)
        {
         var trainers =  await _unitOfWork.GetRepo<Trainer>().GetAllAsync(traking, ct);
            return _mapper.Map< IEnumerable< TrainerDto > >(trainers);         
        }

        public async Task<TrainerDto?> GetTrainerById(int id, CancellationToken ct = default)
        {
            var isexist= await _unitOfWork.GetRepo<Trainer>().AnyAsync(t=>t.Id == id );
            if (!isexist)
                return default;
            var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIDAsync(id,ct);
            return _mapper.Map<TrainerDto>(trainer);
        }

        public async Task<TrainerUpdateDto?> GetTrainerToUpdatesAsync(int id, CancellationToken cancellationToken)
        {

            var isexist = await _unitOfWork.GetRepo<Trainer>().AnyAsync(t => t.Id == id);
            if (!isexist)
                return default;
            var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIDAsync(id, cancellationToken);
            return _mapper.Map<TrainerUpdateDto>(trainer);
        }
    }
}
