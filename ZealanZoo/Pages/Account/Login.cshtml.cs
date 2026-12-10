using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using ZealandZooLib.repo;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using ZealandZooLib.model;


namespace ZealanZoo.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly UserRepo _userRepo;
        private readonly IPasswordHasher<User> _passwordHasher;

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        public LoginModel(UserRepo userRepo, IPasswordHasher<User> passwordHasher)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate the submitted form - Guard Clause
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //Retrive the user from the database
            var user = _userRepo.GetUserByEmail(Email);

            //check wheater user exists
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            //Verify the submitted password
            PasswordVerificationResult result;

            try
            {
                result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);
            }
            catch (FormatException)
            {
                result = PasswordVerificationResult.Failed;
            }

            // Reject an invalid password
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            // Create claims for the authenticated user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Create the user's identity
            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Create the authenticated principal
            var principal = new ClaimsPrincipal(identity);

            // Sign in the user and create an authentication cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Redirect the user to the home page
            return RedirectToPage("/Index");
        }
    }
}
