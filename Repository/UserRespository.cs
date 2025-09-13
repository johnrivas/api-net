using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiNet.Models;
using ApiNet.Models.Dtos;
using ApiNet.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public class UserRespository : IUserRepository
{
    public readonly ApplicationDbContext _db;
    private string? secretkey;
    public UserRespository(ApplicationDbContext db, IConfiguration configuration)
    {
        _db = db;
        secretkey = configuration.GetValue<string>("ApiSettings:SecretKey");
            Console.WriteLine($"[REPO] SecretKey: '{secretkey}'");
    }


    public User? GetUser(int userId)
    {
        return _db.Users.FirstOrDefault(u => u.Id == userId);
    }

    public ICollection<User> GetUsers()
    {
        return _db.Users.OrderBy(u => u.Name).ToList();
    }

    public bool IsUniqueUser(string username)
    {
        return !_db.Users.Any(u => u.UserName.ToLower().Trim() == username.ToLower().Trim());
    }

    public async Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto)
    {
        if (string.IsNullOrEmpty(userLoginDto.Username))
        {
            return new UserLoginResponseDto()
            {
                Token = "",
                User = null,
                Message = "Username is required"
            };
        }

        var user = await _db.Users.FirstAsync<User>(u => u.UserName.ToLower().Trim() == userLoginDto.Username.ToLower().Trim());

        if (user == null)
        {
            return new UserLoginResponseDto()
            {
                Token = "",
                User = null,
                Message = "Username does not exist"
            };
        }

        if (!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.Password))
        {
            return new UserLoginResponseDto()
            {
                Token = "",
                User = null,
                Message = "Incorrect credentials"
            };
        }

        //Generate JWT Token
        var tokenHandler = new JwtSecurityTokenHandler();
        if (string.IsNullOrEmpty(secretkey))
        {
            throw new InvalidOperationException("Secret key is not configured");
        }

        var key = Encoding.UTF8.GetBytes(secretkey);
    
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim("username", user.UserName),
                new Claim(ClaimTypes.Role, user.Role ?? "")
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return new UserLoginResponseDto()
        {
            Token = tokenHandler.WriteToken(token),
            User = new UserRegisterDto()
            {
                Name = user.Name,
                Username = user.UserName,
                Role = user.Role,
                Password = user.Password ?? "",
            },
            Message = "Login successful"
        };
    }

    public async Task<User> Register(CreateUserDto createUserDto)
    {
        var encriptedPassword = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);
        var user = new User
        {
            Name = createUserDto.Name,
            UserName = createUserDto.Username ?? "No Username",
            Password = encriptedPassword,
            Role = createUserDto.Role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}