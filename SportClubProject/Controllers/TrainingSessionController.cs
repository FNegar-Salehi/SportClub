using Microsoft.AspNetCore.Mvc;
using SportClubProject.Models.Entities;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.DTOs.TrainingSessionDto;
using SportClubProject.Application.DTOs;
namespace SportClubProject.Controllers
{
    public class TrainingSessionController : Controller
    {
        private readonly ITrainingSessionService _trainingSessionService;

        public TrainingSessionController(ITrainingSessionService trainingSessionService)
        {
            _trainingSessionService = trainingSessionService;
        }

        [HttpGet]
        public IActionResult ListTrainingSession([FromQuery]PagingParametersDto pagingParametersDto)
        {
            var trainingSessions = _trainingSessionService.ListTrainingSession(pagingParametersDto);
            return View(trainingSessions);
        }

        [HttpGet]
        public IActionResult CreateTrainingSession()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateTrainingSession(CreateTrainingSessionRequestDto trainingSession)
        {
            _trainingSessionService.CreateTrainingSession(trainingSession);
            return RedirectToAction("ListTrainingSession");
        }


        public IActionResult UpdateTrainingSession(Guid Id)
        {
            TrainingSessionResponseDto trainingSession = _trainingSessionService.GetTrainingSessionById(Id);
            return View(trainingSession);
        }

        [HttpPost]
        public IActionResult UpdateTrainingSession(Guid Id, UpdateTrainingSessionRequestDto trainingSession)
        {
            TrainingSessionResponseDto currentTrainingSessionInfo = _trainingSessionService.UpdateTrainingSession(Id, trainingSession);
            return RedirectToAction("ListTrainingSession");
        }

        [HttpGet]
        public IActionResult DeleteTrainingSession(Guid Id)
        {
            TrainingSessionResponseDto trainingSession = _trainingSessionService.GetTrainingSessionById(Id);
            return View(trainingSession);
        }

        [HttpPost]
        public IActionResult DeleteTrainingSession(Guid Id, string PhoneNumber)
        {
            _trainingSessionService.DeleteTrainingSession(Id);
            return RedirectToAction("ListTrainingSession");
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}