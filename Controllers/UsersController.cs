using ApiNet.Models.Dtos;
using ApiNet.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiNet.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize (Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    public UsersController(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    [HttpGet] //api/users
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetAllUsers()
    {
        var users = _userRepository.GetUsers();
        var usersDto = _mapper.Map<List<UserDto>>(users);
        return Ok(usersDto);
    }

    [HttpGet("{id:int}", Name = "GetUser")] //api/users/1
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetUser(int id)
    {
        var user = _userRepository.GetUser(id);
        if (user == null)
        {
            return NotFound($"User with Id = {id} not found");
        }
        var userDto = _mapper.Map<UserDto>(user);
        return Ok(userDto);
    }

    [HttpPost("register")] //api/users/register
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto createUserDto)
    {
        if (createUserDto == null || ModelState.IsValid == false)
        {
            return BadRequest(ModelState);
        }

        if (string.IsNullOrWhiteSpace(createUserDto.Username))
        { 
            return BadRequest("Username is required");
        }

        if (!_userRepository.IsUniqueUser(createUserDto.Username))
        {
            return BadRequest("Username already exists");
        }

        var user = await _userRepository.Register(createUserDto);
        if (user == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Error creating user");
        }

        var userDto = _mapper.Map<UserDto>(user);
        return CreatedAtRoute("GetUser", new { id = user.Id }, userDto);
    }

    [HttpPost("login")] //api/users/
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LoginUser([FromBody] UserLoginDto userLoginDto)
    {
        if (userLoginDto == null || ModelState.IsValid == false)
        {
            return BadRequest(ModelState);
        }

        var user = await _userRepository.Login(userLoginDto);
        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(user);
    }

}