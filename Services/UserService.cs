using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Data;
using TaskManager.DTOs.RequestDTO;
using TaskManager.DTOs.ResponseDTO;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;
        private readonly TokenService _tokenService;

        public UserService(ApplicationDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // Register new user (Create)
        public async Task<ResSignup> RegisterAsync(RegisterDto dto)
        {
            var email = await _context.Users.AnyAsync(u => u.Email == dto.Email);

            if (email)
            {
                throw new Exception("Eamil already registered");
            }

            CreatePasswordHash(dto.Password, out byte[] passwordHash, out byte[] passwordSalt);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = dto.Role
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return new ResSignup
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };
        }

        // Login Verification
        public async Task<ResLogin> LoginAsync(ReqLoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return null;

            if (!VerifyPasswordHash(dto.Password, user.PasswordHash, user.PasswordSalt)){
                return null;
            }

            var token = _tokenService.CreateToken(user);

            return new ResLogin
            {
                Id = user.Id,
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
            };
        }

        // Hash Method
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key; // random salt
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using (var hmac = new HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(storedHash);
            }
        }
    }
}
