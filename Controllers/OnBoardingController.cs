using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Security.Claims;
using WebApis.Model;
using WebApis.Repository;

namespace WebApis.Controllers
{
    
    [ApiController]
    public class OnBoardingController : ControllerBase
    {
        private readonly IOnboarding _onboardingrepo;

        public OnBoardingController(IOnboarding onboardingrepo)
        {
            _onboardingrepo = onboardingrepo;
        }

        
        [HttpPost]
        [Route("api/OnBoarding/CreateAdvisor")]
        [Authorize(Roles = "Admin")]
        public async  Task<IActionResult> CreateAdvisor(CreateAdvisorDTO dto)
        {
            int adminUserId = int.Parse(
                              User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                              );

            await _onboardingrepo.createAdvisor(dto, adminUserId);

            return Ok("Advisor created successfully");


        }

    }
}
