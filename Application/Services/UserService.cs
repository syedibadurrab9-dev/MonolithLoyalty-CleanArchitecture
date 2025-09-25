using MonolithLoyaltyAbstract.Application.DTOs;
using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Entities;

namespace MonolithLoyaltyAbstract.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(u => new UserDto { Id = u.Id, Name = u.Name, Email = u.Email });
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto { Id = user.Id, Name = user.Name, Email = user.Email };
        }

        public async Task<UserDto> CreateAsync(UserDto userDto)
        {
            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            return new UserDto { Id = user.Id, Name = user.Name, Email = user.Email };
        }

        public async Task<UserDto?> UpdateAsync(int id, UserDto userDto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return null;

            user.Name = userDto.Name;
            user.Email = userDto.Email;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();

            return new UserDto { Id = user.Id, Name = user.Name, Email = user.Email };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return false;

            _unitOfWork.Users.Remove(user);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
