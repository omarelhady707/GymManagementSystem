using AutoMapper;
using GymManagementSystem.BLL.DTOS.Category;
using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.BLL.DTOS.Plan;
using GymManagementSystem.BLL.DTOS.Session;
using GymManagementSystem.BLL.DTOS.Trainer;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;

namespace GymManagementSystem.BLL.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
            MapTrainer();
            MapSession();
    }

        private void MapSession()
        {
            CreateMap<Session, SessionsDto>()
                .ForMember(dst => dst.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dst => dst.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName));
            CreateMap<CreateSessionDto, Session>();
            CreateMap<Trainer, TrainerDropDownListDto>();
            CreateMap<Category, CategoryDropDownListDto>();
            CreateMap<Session, EditSessionDto>().ReverseMap();


               


        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerDto>()
                   .ForMember(dst => dst.Address, opt => opt.MapFrom(
                       src => $"{src.Address.BuildingNumber}-{src.Address.City}-{src.Address.Street}-"
                  )).ForMember(dst => dst.DateOfBirth, opt => opt.MapFrom(src => src.DoB.ToShortDateString()));
            CreateMap<CreateTrainerDto, Trainer>()
                .ForMember(dst => dst.Address, opt => opt.MapFrom(src => new Address()
                {
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                }));
            CreateMap<Trainer, TrainerUpdateDto>()
              .ForMember(dst => dst.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
              .ForMember(dst => dst.City, opt => opt.MapFrom(src => src.Address.City))
              .ForMember(dst => dst.Street, opt => opt.MapFrom(src => src.Address.Street));
                

        }

        void MapMember()
        {
            CreateMap<CreateMemberDto, Member>()
                    .ForMember(
                     dest => dest.Address,
                     opt => opt.MapFrom(src => new Address()
                     {
                         BuildingNumber = src.BuildingNumber,
                         City = src.City,
                         Street = src.Street
                     })
                  ).ForMember(dst => dst.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordDto));
            CreateMap<HealthRecord, HealthRecordDto>().ReverseMap();
            CreateMap<Member, MembersDto>()
                .ForMember(dst => dst.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.City}-{src.Address.Street}"))
                .ForMember(dst => dst.DateOfBirth, opt => opt.MapFrom(src => src.DoB.ToShortDateString()));
            CreateMap<MemberShip, MembersDto>()
                .ForMember(dst => dst.MemberShipStartDate, opt => opt.MapFrom(src => src.CreateAt.ToShortDateString()))
                .ForMember(dst => dst.MemberShipEndDate, opt => opt.MapFrom(src => src.EndDate.ToShortDateString()));
            CreateMap<MemberToUpdateDto, Member>()
                  .ForPath(dst => dst.Address.BuildingNumber,
        opt => opt.MapFrom(src => src.BuildingNumber))
    .ForPath(dst => dst.Address.City,
        opt => opt.MapFrom(src => src.City))
    .ForPath(dst => dst.Address.Street,
        opt => opt.MapFrom(src => src.Street));
            CreateMap<Member, MemberToUpdateDto>()
                .ForMember(dst => dst.Name, opt => opt.Ignore())
                .ForMember(dst => dst.Photo, opt => opt.Ignore())
                .AfterMap((src, dst) =>
                {
                    dst.BuildingNumber = src.Address.BuildingNumber;
                    dst.City = src.Address.City;
                    dst.Street = src.Address.Street;
                }
                );

        }
    void MapPlan() {

            CreateMap < PlanDto,Plan>().ReverseMap();
               
        }
    }

}
