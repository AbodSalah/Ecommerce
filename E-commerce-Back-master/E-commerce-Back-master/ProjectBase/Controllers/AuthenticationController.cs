using DataEntity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using ProjectBase.Core;
using ProjectBase.Generic;
using ProjectBase.Services.BackgroundServices;
using ProjectBase.Services.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Transactions;
using DataEntity.ViewModels;
using ProjectBase.Services.Services;
 using Microsoft.AspNetCore.RateLimiting;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly ProjectBaseContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAwsServices _awsServices;
        private readonly IUserProfileService _userProfileService;
        private readonly IStringLocalizer<AuthenticationController> _localizer;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly QueuedBackgroundService _backgroundService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IPasswordResetService _passwordResetService;
        private readonly ILogger<AuthenticationController> _logger;



        public AuthenticationController(IConfiguration configuration,
            ProjectBaseContext ProjectBaseContext,
            SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, IAwsServices awsServices,
            IUserProfileService userProfileService, IStringLocalizer<AuthenticationController> localizer,
            IHttpContextAccessor httpContextAccessor, QueuedBackgroundService backgroundService, IPasswordResetService passwordResetService,
            IEmailService emailService,
            ILogger<AuthenticationController> logger)
        {
            _context = ProjectBaseContext;
            _signInManager = signInManager;
            _userManager = userManager;
            _awsServices = awsServices;
            _userProfileService = userProfileService;
            _localizer = localizer;
            _httpContextAccessor = httpContextAccessor;
            _backgroundService = backgroundService;
            _configuration = configuration;
            _emailService = emailService;
            _passwordResetService = passwordResetService;
            _logger = logger;

        }

        //    [HttpPost("admin-login")]
        //    [EnableRateLimiting("login")]  
        //    public async Task<IActionResult> AdminLogin([FromBody] AuthViewModel model)
        //    {
        //        var user = await _userManager.FindByEmailAsync(model.Email);
        //        if (user == null)
        //            return Unauthorized("Invalid email or password");

        //        var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        //        if (!isPasswordValid)
        //            return Unauthorized("Invalid email or password");

        //        var roles = await _userManager.GetRolesAsync(user);
        //        if (!roles.Contains("Admin"))
        //            return Forbid("Access denied");

        //        var authClaims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.Name, user.Email),
        //    new Claim(ClaimTypes.NameIdentifier, user.Id),
        //    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        //};


        //        foreach (var role in roles)
        //        {
        //            authClaims.Add(new Claim(ClaimTypes.Role, role));
        //        }

        //        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

        //        var token = new JwtSecurityToken(
        //            issuer: _configuration["Jwt:Issuer"],
        //            audience: _configuration["Jwt:Audience"],
        //            expires: DateTime.Now.AddHours(2),
        //            claims: authClaims,
        //            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        //        );

        //        return Ok(new
        //        {
        //            token = new JwtSecurityTokenHandler().WriteToken(token),
        //            expiration = token.ValidTo,
        //            role = roles.FirstOrDefault()
        //        });
        //    }


        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] AuthViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User with email {Email} not found.", model.Email);
                return Unauthorized("Invalid email or password");
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
            {
                _logger.LogWarning("Login failed: Invalid password for user {Email}", model.Email);
                return Unauthorized("Invalid email or password");
            }

            var roles = await _userManager.GetRolesAsync(user);

            // Check if the roles list is empty.
            string userRole = roles.Any() ? roles.FirstOrDefault() : null;

            var (token, expiry) = GenerateJwtToken(user, roles);

            _logger.LogInformation("User {Email} logged in successfully. Role: {Role}", model.Email, userRole ?? "No Role");

            return Ok(new
            {
                token = token,
                expiration = expiry,
                role = userRole
            });
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.FailedResponse("Invalid Registration"));
            var userExistsResponse = await CheckIfUserExists(model.Email);
            if (userExistsResponse != null)
                return userExistsResponse;

            var userEmailExistResponse = await CheckIfEmailExists(model);
            if (userEmailExistResponse != null) return userEmailExistResponse;

            // var profileImagePath = await UploadProfileImage(model.Photo);
            const string profileImagePath = Constants.Urls.profileImagePath;
            var registrationResult = await CreateUserAndProfile(model, profileImagePath);

            if (!registrationResult.IsSuccess)
                return BadRequest(ApiResponse<string>.FailedResponse(registrationResult.Message));


            return Ok(ApiResponse<dynamic>.SuccessResponse(new { registrationResult.data },
                "Registration successful"));
        }

        #region Register

        private async Task<(bool IsSuccess, string Message, UserProfile data)> CreateUserAndProfile(
            RegisterViewModel model, string? profileImagePath)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                // Create Identity User
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = false
                };

                var identityResult = await _userManager.CreateAsync(user, model.Password);
                if (!identityResult.Succeeded)
                {
                    var errorMessages = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                    return (false, $"Failed to create user: {errorMessages}", null);
                }

                // Create UserProfile
                var userProfile = new UserProfile
                {
                    Username = model.Email,
                    Email = model.Email,
                    CreatedOn = DateTime.UtcNow,
                    Status = (int)GeneralEnums.StatusEnum.Active,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                };

                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmationLink = Url.Action(nameof(ConfirmEmail), "Authentication",
                    new { userId = user.Id, token }, protocol: HttpContext.Request.Scheme);
                const string subject = "Verify Your Email";
                var body = EmailContent.GenerateEmailBody(confirmationLink);
                _backgroundService.QueueWorkItemAsync(async token =>
                {
                    try
                    {
                        await _emailService.SendEmailAsync(model.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Background email sending failed: {ex.Message}");
                    }
                });
                await _context.UserProfiles.AddAsync(userProfile);
                await _context.SaveChangesAsync();
                // await _emailService.SendEmailAsync(model.Email, subject, body);
                transactionScope.Complete();

                return (true, "User registered successfully, please check your Email", userProfile);
            }
            catch (Exception ex)
            {
                return (false, $"Transaction failed: {ex.Message}. Inner: {ex.InnerException?.Message}", null);
            }
        }

        private async Task<string?> UploadProfileImage(IFormFile photo)
        {
            if (photo == null)
                return null;

            return await _awsServices.UploadToS3("", photo);
        }

        private async Task<IActionResult?> CheckIfUserExists(string username)
        {
            var usernameExists = await _userProfileService.UsernameExistsAsync(username);
            return usernameExists
                ? Conflict(ApiResponse<string>.FailedResponse($"User UserName: '{username}' already exists."))
                : null;
        }

        private async Task<IActionResult?> CheckIfEmailExists(RegisterViewModel model)
        {
            var emailExists = await _userProfileService.EmailExistsAsync(model.Email);
            return emailExists
                ? Conflict(ApiResponse<string>.FailedResponse($"Email: '{model.Email}' already exists."))
                : null;
        }


        #endregion

        [HttpGet("verify")]
        public async Task<IActionResult> ConfirmEmail(string? userId, string? token)
        {
            if (userId == null || token == null)
            {
                return BadRequest(ApiResponse<object>.FailedResponse("Invalid Registration"));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return BadRequest(ApiResponse<object>.FailedResponse("User Not Found"));
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return Redirect(Constants.Urls.LoginPage);
            }

            return BadRequest(ApiResponse<object>.FailedResponse("Confirm Email Failed"));

        }
        [HttpPost("request-password-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] PasswordResetRequestViewModel model)
        {
            await _passwordResetService.RequestPasswordResetAsync(model.Email);
            return Ok(ApiResponse<object>.SuccessResponse("If the email exists, a reset token has been sent."));

        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordViewModel model)
        {
            var success = await _passwordResetService.ResetPassword(
                model.Email,
                model.Token,
                model.NewPassword
            );

            return success
             ? Ok(ApiResponse<object>.SuccessResponse("Password reset successfully."))

                : BadRequest("Invalid token or user.");
        }

        private (string Token, DateTime Expiry) GenerateJwtToken(IdentityUser user, IList<string> roles)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.NameIdentifier, user.Id)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var expiry = DateTime.UtcNow.AddHours(2);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                signingCredentials: credentials,
                expires: expiry
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            return (tokenHandler.WriteToken(token), expiry);
        }

    }
}