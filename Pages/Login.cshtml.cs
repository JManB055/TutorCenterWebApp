using WyckoffJoshuaSprint3.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace WyckoffJoshuaSprint3.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Please enter your username.")]
        public string UserName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your password.")]
        public string Password { get; set; }

        public string Message { get; set; }


        private readonly MyApplicationDbContext _myApplicationDbContext;


        //The following code injects our Database context into our Razor Page Model.
        public LoginModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }
        public void OnGet()
        {
        }

        //Verify password by hashing input and comparing to database
        public bool VerifyPasswordHash(string pass, byte[] storedHash, byte[] storedSalt)
        {
            using (var hmac = new HMACSHA512(storedSalt))
            {
                byte[] computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pass));
                return (computedHash.SequenceEqual(storedHash));
            }
        }


        public async Task<IActionResult> OnPostLogIn()
        {
            if (UserName == null || Password == null)
            {
                Message = "Some required field is empty.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            //Create a variable for the user record
            var user = await _myApplicationDbContext.UserMaster.FirstOrDefaultAsync(u => u.UserName == UserName);

            //Check if the user variable is null or if it is not verified with a valid password.
            if (user == null || !VerifyPasswordHash(Password, user.PasswordHash, user.PasswordSalt))
            {
                Message = "Invalid login, please try again.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            //If we made it here, the username and password are matched in the database.

            //Create a claim to identify the user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("UserID", user.UserID.ToString()) //this is a custom claim
            };

            //Create our authenticated cookie for our logged in user
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, //This keeps user logged in after browser closes
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(1), //For testing purposes
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToPage("/Index");
        }
    }
}
