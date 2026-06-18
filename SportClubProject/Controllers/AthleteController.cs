using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.Services;
using SportClubProject.Models.Entities;
namespace SportClubProject.Controllers
{
    [Authorize]
    public class AthleteController : Controller
    {
        private readonly IAthleteService _athleteService;
        private readonly ITrainingSessionService _trainingSessionService;

        public AthleteController(IAthleteService athleteService, ITrainingSessionService trainingSessionService)
        {
            _athleteService = athleteService;
            _trainingSessionService = trainingSessionService;
        }

        [Authorize("Athlete")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles ="Athlete")]
        [HttpGet]
        public IActionResult ListTrainingSession([FromQuery] PagingParametersDto pagingParametersDto)
        {
            var trainingSessions = _trainingSessionService.ListTrainingSession(pagingParametersDto);
            return View(trainingSessions);
        }

        /****************************************************************/
        [HttpGet]
        public IActionResult ListAthlete([FromQuery] PagingParametersDto pagingParametersDto)
        {
            PagingResponseDto<AthleteResponseDto> athletes = _athleteService.ListAthlete(pagingParametersDto);
            return View(athletes);
        }

        [HttpGet]
        public IActionResult CreateAthlete()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateAthlete(CreateAthleteRequestDto athlete)
        {
            _athleteService.CreateAthlete(athlete);
            return RedirectToAction("ListAthlete",new PagingParametersDto());
        }


        public IActionResult UpdateAthlete(Guid Id)
        {
            AthleteResponseDto athlete = _athleteService.GetAthleteById(Id);
            return View(athlete);
        }

        [HttpPost]
        public IActionResult UpdateAthlete(Guid Id, UpdateAthleteRequestDto athlete)
        {
            AthleteResponseDto currentAthleteInfo = _athleteService.UpdateAthlete(Id, athlete);
            return RedirectToAction("ListAthlete");
        }

        [HttpGet]
        public IActionResult DeleteAthlete(Guid Id)
        {
            AthleteResponseDto athlete = _athleteService.GetAthleteById(Id);
            return View(athlete);
        }

        [HttpPost]
        public IActionResult DeleteAthlete(Guid Id, string PhoneNumber)
        {
            _athleteService.DeleteAthlete(Id);
            return RedirectToAction("ListAthlete");
        }

        public IActionResult AthleteLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AthleteLogin(string username, string password)
        {
            var loginAthlete = _athleteService.Login(username, password);
            if (loginAthlete == null)
            {
                return View();
            }
            return RedirectToAction("Index, Athlete");
        }


        public IActionResult Athlete()
        {
            return View();
        }
    }
}