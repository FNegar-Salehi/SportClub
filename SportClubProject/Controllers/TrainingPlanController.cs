using Microsoft.AspNetCore.Mvc;
using SportClubProject.Models.Entities;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.DTOs.TrainingPlanDto;
using SportClubProject.Application.DTOs;
namespace SportClubProject.Controllers
{
    public class TrainingPlanController : Controller
    {
        private readonly ITrainingPlanService _trainingPlanService;

        public TrainingPlanController(ITrainingPlanService trainingPlanService)
        {
            _trainingPlanService = trainingPlanService;
        }

        [HttpGet]
        public IActionResult ListTrainingPlan([FromQuery] PagingParametersDto pagingParametersDto)
        {
            var trainingPlans = _trainingPlanService.ListTrainingPlan(pagingParametersDto);
            return View(trainingPlans);
        }

        [HttpGet]
        public IActionResult CreateTrainingPlan()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateTrainingPlan(CreateTrainingPlanRequestDto trainingPlan)
        {
            _trainingPlanService.CreateTrainingPlan(trainingPlan);
            return RedirectToAction("ListTrainingPlan");
        }


        public IActionResult UpdateTrainingPlan(Guid Id)
        {
            TrainingPlanResponseDto trainingPlan = _trainingPlanService.GetTrainingPlanById(Id);
            return View(trainingPlan);
        }

        [HttpPost]
        public IActionResult UpdateTrainingPlan(Guid Id, UpdateTrainingPlanRequestDto trainingPlan)
        {
            TrainingPlanResponseDto currentTrainingPlanInfo = _trainingPlanService.UpdateTrainingPlan(Id, trainingPlan);
            return RedirectToAction("ListTrainingPlan");
        }

        [HttpGet]
        public IActionResult DeleteTrainingPlan(Guid Id)
        {
            TrainingPlanResponseDto trainingPlan = _trainingPlanService.GetTrainingPlanById(Id);
            return View(trainingPlan);
        }

        [HttpPost]
        public IActionResult DeleteTrainingPlan(Guid Id, string PhoneNumber)
        {
            _trainingPlanService.DeleteTrainingPlan(Id);
            return RedirectToAction("ListTrainingPlan");
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}