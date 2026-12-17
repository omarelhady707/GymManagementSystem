using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.BLL.DTOS.Trainer;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerDto>> GetAllTrainers(bool traking=false,CancellationToken ct= default);
        public Task<TrainerDto?> GetTrainerById(int id,CancellationToken ct= default);
        public Task<bool> AddTrainer(CreateTrainerDto trainerDto,CancellationToken ct= default);
        public Task<bool> EditTrainer(int id,TrainerUpdateDto trainerDto,CancellationToken ct= default);
        public Task<TrainerUpdateDto?> GetTrainerToUpdatesAsync(int id, CancellationToken cancellationToken);
        public Task<bool> DeleteTrainer(int id, CancellationToken cancellationToken);

    }
}
