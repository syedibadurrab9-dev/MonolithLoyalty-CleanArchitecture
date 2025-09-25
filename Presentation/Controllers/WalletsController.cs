using Microsoft.AspNetCore.Mvc;
using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Domain.Entities;

namespace MonolithLoyaltyAbstract.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public WalletsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Wallets
        [HttpGet]
        public async Task<IActionResult> GetAllWallets()
        {
            var wallets = await _unitOfWork.Wallets.GetAllAsync();
            return Ok(wallets);
        }

        // GET: api/Wallets/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWalletById(int id)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(id);
            if (wallet == null)
                return NotFound();

            return Ok(wallet);
        }

        // POST: api/Wallets
        [HttpPost]
        public async Task<IActionResult> CreateWallet(Wallet wallet)
        {
            await _unitOfWork.Wallets.AddAsync(wallet);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetWalletById), new { id = wallet.Id }, wallet);
        }

        // PUT: api/Wallets/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWallet(int id, Wallet wallet)
        {
            if (id != wallet.Id)
                return BadRequest();

            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        // DELETE: api/Wallets/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWallet(int id)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(id);
            if (wallet == null)
                return NotFound();

            _unitOfWork.Wallets.Remove(wallet);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}
