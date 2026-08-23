using ExpensesTrackerAPIV2.Datas;
using ExpensesTrackerAPIV2.DTOs;
using ExpensesTrackerAPIV2.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTrackerAPIV2.Controllers;

[Route("[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserDbContext dbContext;

    public AuthController(UserDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpPost("register")]
    public async Task<ActionResult> SignUp(SignUpUserDTO signUpUserDTO)
    {
        var passwordHasher = new PasswordHasher<User>();

        var user = new User()
        {
            Username = signUpUserDTO.Username,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        user.PasswordHash = passwordHasher.HashPassword(user, signUpUserDTO.Password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return Created();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(SignInUserDTO signInUserDTO)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Username == signInUserDTO.Username);

        if(user == null)
            return NotFound();

        var passwordHasher = new PasswordHasher<User>();
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, signInUserDTO.Password);

        if(result == PasswordVerificationResult.Failed)
            return Unauthorized();
        
        return Ok();
    }
}
