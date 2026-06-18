using Microsoft.AspNetCore.Mvc;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.DTOs.BranchDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.Services;
using SportClubProject.Models.Entities;
namespace SportClubProject.Controllers
{
    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;

        public BranchController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpGet]
        public IActionResult ListBranch([FromQuery] PagingParametersDto pagingParametersDto)
        {
            List<BranchResponseDto> branches = _branchService.ListBranch();
            return View(branches);
        }

        [HttpGet]
        public IActionResult CreateBranch()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBranch(CreateBranchRequestDto branch)
        {
            _branchService.CreateBranch(branch);
            return RedirectToAction("ListBranch");
        }


        public IActionResult UpdateBranch(Guid Id)
        {
            BranchResponseDto branch = _branchService.GetBranchById(Id);
            return View(branch);
        }

        [HttpPost]
        public IActionResult UpdateBranch(Guid Id, UpdateBranchRequestDto branch)
        {
            BranchResponseDto currentBranchInfo = _branchService.UpdateBranch(Id, branch);
            return RedirectToAction("ListBranch");
        }

        [HttpGet]
        public IActionResult DeleteBranch(Guid Id)
        {
            BranchResponseDto branch = _branchService.GetBranchById(Id);
            return View(branch);
        }

        [HttpPost]
        public IActionResult DeleteBranch(Guid Id, string PhoneNumber)
        {
            _branchService.DeleteBranch(Id);
            return RedirectToAction("ListBranch");
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}