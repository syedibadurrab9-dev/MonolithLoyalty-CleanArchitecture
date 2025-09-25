using Microsoft.AspNetCore.Mvc;
using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Domain.Entities;

namespace MonolithLoyaltyAbstract.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoyaltyTokensController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoyaltyTokensController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetTokens(int userId)
        {
            var token = await _unitOfWork.LoyaltyTokens.GetTokenByUserIdAsync(userId);
            if (token == null) return NotFound("No tokens found for this user");
            return Ok(token);
        }

        [HttpPost]
        public async Task<IActionResult> AddToken([FromBody] LoyaltyToken token)
        {
            await _unitOfWork.LoyaltyTokens.AddAsync(token);
            await _unitOfWork.CompleteAsync();
            return Ok(token);
        }
    }
}
