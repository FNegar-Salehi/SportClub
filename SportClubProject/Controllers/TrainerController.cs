using Microsoft.AspNetCore.Mvc;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.Services;
using SportClubProject.Models.Entities;
namespace SportClubProject.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public IActionResult ListTrainer([FromQuery] PagingParametersDto pagingParametersDto)
        {
            PagingResponseDto<TrainerResponseDto> trainers = _trainerService.ListTrainer(pagingParametersDto);
            return View(trainers);
        }

        [HttpGet]
        public IActionResult CreateTrainer()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateTrainer(CreateTrainerRequestDto trainer)
        {
            _trainerService.CreateTrainer(trainer);
            return RedirectToAction("ListTrainer");
        }


        public IActionResult UpdateTrainer(Guid Id)
        {
            TrainerResponseDto trainer = _trainerService.GetTrainerById(Id);
            return View(trainer);
        }

        [HttpPost]
        public IActionResult UpdateTrainer(Guid Id, UpdateTrainerRequestDto trainer)
        {
            TrainerResponseDto currentTrainerInfo = _trainerService.UpdateTrainer(Id, trainer);
            return RedirectToAction("ListTrainer");
        }

        [HttpGet]
        public IActionResult DeleteTrainer(Guid Id)
        {
            TrainerResponseDto trainer = _trainerService.GetTrainerById(Id);
            return View(trainer);
        }

        [HttpPost]
        public IActionResult DeleteTrainer(Guid Id, string PhoneNumber)
        {
            _trainerService.DeleteTrainer(Id);
            return RedirectToAction("ListTrainer");
        }

        public IActionResult TrainerLogin()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}