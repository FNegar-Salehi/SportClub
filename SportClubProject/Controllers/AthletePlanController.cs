using Microsoft.AspNetCore.Mvc;
using SportClubProject.Models.Entities;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.DTOs.AthletePlanDto;
using SportClubProject.Application.DTOs;
namespace SportClubProject.Controllers
{
    public class AthletePlanController : Controller
    {
        private readonly IAthletePlanService _athletePlanService;

        public AthletePlanController(IAthletePlanService athletePlanService)
        {
            _athletePlanService = athletePlanService;
        }

        [HttpGet]
        public IActionResult ListAthletePlan([FromQuery] PagingParametersDto pagingParametersDto)
        {
            PagingResponseDto<AthletePlanResponseDto> athletePlans = _athletePlanService.ListAthletePlan(pagingParametersDto);
            return View(athletePlans);
        }

        [HttpGet]
        public IActionResult CreateAthletePlan()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateAthletePlan(CreateAthletePlanRequestDto athletePlan)
        {
            _athletePlanService.CreateAthletePlan(athletePlan);
            return RedirectToAction("ListAthletePlan", new PagingParametersDto());
        }


        public IActionResult UpdateAthletePlan(Guid Id)
        {
            AthletePlanResponseDto athletePlan = _athletePlanService.GetAthletePlanById(Id);
            return View(athletePlan);
        }

        [HttpPost]
        public IActionResult UpdateAthletePlan(Guid Id, UpdateAthletePlanRequestDto athletePlan)
        {
            AthletePlanResponseDto currentAthletePlanInfo = _athletePlanService.UpdateAthletePlan(Id, athletePlan);
            return RedirectToAction("ListAthletePlan");
        }

        [HttpGet]
        public IActionResult DeleteAthletePlan(Guid Id)
        {
            AthletePlanResponseDto athletePlan = _athletePlanService.GetAthletePlanById(Id);
            return View(athletePlan);
        }

        [HttpPost]
        public IActionResult DeleteAthletePlan(Guid Id, string PhoneNumber)
        {
            _athletePlanService.DeleteAthletePlan(Id);
            return RedirectToAction("ListAthletePlan");
        }

        public IActionResult Index()
        {
            return View();
        }
  
    }
}