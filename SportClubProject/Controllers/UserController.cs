using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportClubProject.Application.Common;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.DTOs.UserDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.Services;
using SportClubProject.Models.Entities;
using System.Security.Claims;
namespace SportClubProject.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly ITrainerService _trainerService;
        private readonly IAthleteService _athleteService;        
        private readonly IPasswordHasher<User> _passwordHasherUser;
        private readonly IPasswordHasher<Trainer> _passwordHasherTrainer;
        private readonly IPasswordHasher<Athlete> _passwordHasherAthlete;
        private readonly IMapper _mapper;

        private readonly IBranchService _branchService;

        public UserController(IUserService userService, ITrainerService trainerService, IAthleteService athleteService, IBranchService branchService, IMapper mapper)
        {
            _userService = userService;
            _trainerService = trainerService;
            _athleteService = athleteService;

            _passwordHasherUser = new PasswordHasher<User>();
            _passwordHasherTrainer=new PasswordHasher<Trainer>();
            _passwordHasherAthlete= new PasswordHasher<Athlete>();
            _mapper = mapper;

            _branchService = branchService;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login(string Username, string Password, string UserType)
        {
            if (UserType == "Trainer")
            {
                var loginUser = _trainerService.GetTrainerByUsername(Username);
                if (loginUser == null)
                    throw new Exception("Invalid credential");

                var mappedUser = _mapper.Map<Trainer>(loginUser);
                var hashedPassword = _passwordHasherTrainer.HashPassword(mappedUser, Password);
                var result = _passwordHasherTrainer.VerifyHashedPassword(mappedUser, hashedPassword, Password);
                if (result == PasswordVerificationResult.Failed)
                    throw new Exception("Invalid credential");

                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier,loginUser.Id.ToString()),
                    new Claim(ClaimTypes.Name,loginUser.UserName),
                    new Claim("Firstname",loginUser.FirstName),
                    new Claim("Lastname",loginUser.LastName),
                    new Claim(ClaimTypes.Role,"Trainer")
                };

                var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var claimPrincipal = new ClaimsPrincipal(claimIdentity);

                HttpContext.SignInAsync(claimPrincipal);

                return View();
            }
            else if (UserType == "User")
            {
                var loginUser = _userService.GetUserByUsername(Username);
                if (loginUser == null)
                    throw new Exception("Invalid credential");

                var mappedUser= _mapper.Map<User>(loginUser);
                var hashedPassword = _passwordHasherUser.HashPassword(mappedUser, Password);
                var result = _passwordHasherUser.VerifyHashedPassword(mappedUser, hashedPassword, Password);
                if (result==PasswordVerificationResult.Failed)
                    throw new Exception("Invalid credential");

                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier,loginUser.Id.ToString()),
                    new Claim(ClaimTypes.Name,loginUser.UserName),
                    new Claim("Firstname",loginUser.FirstName),
                    new Claim("Lastname",loginUser.LastName),
                    new Claim(ClaimTypes.Role,loginUser.Role)
                };

                var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var claimPrincipal = new ClaimsPrincipal(claimIdentity);

                HttpContext.SignInAsync(claimPrincipal);

                return View();
            }
            else if (UserType == "Athlete")
            {
                var loginUser = _athleteService.GetAthleteByUsername(Username);
                if (loginUser == null)
                    throw new Exception("Invalid credential");

                var mappedUser = _mapper.Map<Athlete>(loginUser);
                var hashedPassword = _passwordHasherAthlete.HashPassword(mappedUser, Password);
                var result = _passwordHasherAthlete.VerifyHashedPassword(mappedUser, hashedPassword, Password);
                if (result == PasswordVerificationResult.Failed)
                    throw new Exception("Invalid credential");

                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier,loginUser.Id.ToString()),
                    new Claim(ClaimTypes.Name,loginUser.UserName),
                    new Claim("Firstname",loginUser.FirstName),
                    new Claim("Lastname",loginUser.LastName),
                    new Claim(ClaimTypes.Role,"Athlete")
                };

                var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var claimPrincipal = new ClaimsPrincipal(claimIdentity);

                HttpContext.SignInAsync(claimPrincipal);

                return RedirectToAction("Index", "Athlete");
            }
            else
                throw new Exception("چنین نوع کاربری یافت نشد");            
        }

        [AllowAnonymous]
        public IActionResult RegisterUser()
        {
            ViewBag.BranchList = _branchService.ListBranch();
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult RegisterUser(CreateUserRequestDto createUserRequestDto)
        {
            var mappedUser=_mapper.Map<User>(createUserRequestDto);
            mappedUser.Role = "User";
            createUserRequestDto.Password = _passwordHasherUser.HashPassword(mappedUser, createUserRequestDto.Password);
            _userService.CreateUser(createUserRequestDto);
            return RedirectToAction("Login");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult RegisterAthlete()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult RegisterAthlete(CreateAthleteRequestDto createAthleteRequestDto)
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult RegisterTrainer()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult RegisterTrainer(CreateTrainerRequestDto createTrainerRequestDto)
        {
            return View();
        }

        /*******************************************************************/

        [HttpGet]
        public IActionResult ListUser([FromQuery] PagingParametersDto pagingParametersDto)
        {
            PagingResponseDto<UserResponseDto> users = _userService.ListUser(pagingParametersDto);
            return View(users);
        }
        
        //[HttpGet]
        //public IActionResult CreateUser()
        //{
        //    ViewBag.BranchList = _branchService.ListBranch();
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult CreateUser(CreateUserRequestDto user)
        //{
        //    _userService.CreateUser(user);
        //    return RedirectToAction("ListUser");
        //}


        public IActionResult UpdateUser(Guid Id)
        {
            ViewBag.BranchList = _branchService.ListBranch();
            UserResponseDto user = _userService.GetUserById(Id);
            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateUser(Guid Id, UpdateUserRequestDto user)
        {
            UserResponseDto currentUserInfo = _userService.UpdateUser(Id, user);
            return RedirectToAction("ListUser");
        }

        [HttpGet]
        public IActionResult DeleteUser(Guid Id)
        {
            UserResponseDto user = _userService.GetUserById(Id);
            return View(user);
        }

        [HttpPost]
        public IActionResult DeleteUser(Guid Id, string PhoneNumber)
        {
            _userService.DeleteUser(Id);
            return RedirectToAction("ListUser");
        }

        public IActionResult UserLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UserLogin(string username, string password)
        {
            var loginUser = _userService.Login(username, password);
            if (loginUser == null)
            {
                return View();
            }
            return RedirectToAction("Index, User");
        }

    }
}