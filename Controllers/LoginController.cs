using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssetManagementApp.Controllers
{
    /// <summary>
    /// API controller for handling user authentication operations.
    /// Provides endpoints for login and logout functionality.
    /// Works in conjunction with the Blazor login page for seamless authentication.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class LoginController : ControllerBase
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        /// <summary>
        /// Initializes a new instance of the LoginController class.
        /// </summary>
        /// <param name="signInManager">The sign-in manager for handling authentication</param>
        /// <param name="userManager">The user manager for user operations</param>
        public LoginController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        /// <summary>
        /// Handles user login requests from the Blazor login page.
        /// Authenticates users and redirects appropriately based on success/failure.
        /// </summary>
        /// <param name="request">The login request containing email, password, and remember me option</param>
        /// <returns>Redirect to dashboard on success, or back to login with error message on failure</returns>
        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginRequest request)
        {
            try
            {
                var result = await _signInManager.PasswordSignInAsync(
                    request.Email, 
                    request.Password, 
                    request.RememberMe, 
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return Redirect("/");
                }
                else
                {
                    // Redirect back to login with error
                    return Redirect("/login?error=Invalid email or password");
                }
            }
            catch (Exception ex)
            {
                return Redirect($"/login?error=An error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles user logout requests.
        /// Signs out the current user and redirects to the login page.
        /// </summary>
        /// <returns>Redirect to login page on success or failure</returns>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return Redirect("/login");
            }
            catch (Exception ex)
            {
                return Redirect($"/login?error=Logout failed: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Represents a login request from the client.
    /// Contains the necessary information for user authentication.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Gets or sets the user's email address for authentication.
        /// </summary>
        public string Email { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the user's password for authentication.
        /// </summary>
        public string Password { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets a value indicating whether to remember the user's login.
        /// When true, the authentication cookie will persist across browser sessions.
        /// </summary>
        public bool RememberMe { get; set; }
    }
}
