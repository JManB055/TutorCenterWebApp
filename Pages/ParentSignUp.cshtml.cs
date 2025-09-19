using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using WyckoffJoshuaSprint3.Data.Entities;
using WyckoffJoshuaSprint3.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WyckoffJoshuaSprint3.Pages
{
    public class ParentSignUpModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Please enter a First Name.")]
        public string ParFirstName { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Please enter a Last Name.")]
        public string ParLastName { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Please enter an Email.")]
        public string ParEmail { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Please enter a Birthdate.")]
        public DateOnly ParBirthDate { get; set; }

        public UserInfo UserInfo { get; set; }

        public string Message { get; set; }

        private readonly MyApplicationDbContext _myApplicationDbContext;


        //The following code injects our Database context into our Razor Page Model.
        public ParentSignUpModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostNewAccount()
        {
            //Checks to see if all info is input
            if (ParFirstName == null ||
                ParLastName == null ||
                ParEmail == null)
            {
                Message = "Some required field is empty.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            //Save input to UserMaster object
            

            var user = new UserMaster
            {
                UserName = getUserInfo.userInfo.Username,
                PasswordHash = getUserInfo.userInfo.PasswordHash,
                PasswordSalt = getUserInfo.userInfo.PasswordSalt,
                FirstName = getUserInfo.userInfo.FirstName,
                LastName = getUserInfo.userInfo.LastName,
                UserPhone = getUserInfo.userInfo.UserPhone,
                UserEmail = getUserInfo.userInfo.UserEmail,
                UserBirthDate = getUserInfo.userInfo.UserBirthDate,
                MemberID = 1
            };

            //Add user to database
            _myApplicationDbContext.UserMaster.Add(user);
            await _myApplicationDbContext.SaveChangesAsync();

            var userAdded = await _myApplicationDbContext.UserMaster.FirstOrDefaultAsync(u => u.UserName == user.UserName);

            //Add parent info to database
            var parent = new ParentInfo
            {
                ParFirstName = ParFirstName,
                ParLastName = ParLastName,
                ParEmail = ParEmail,
                ParBirthDate = ParBirthDate,
                UserID = user.UserID
            };
            _myApplicationDbContext.ParentInfo.Add(parent);
            await _myApplicationDbContext.SaveChangesAsync();

            return RedirectToPage("/Login");
        }

        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            //We will use existing classes to hash and salt.
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }
    }
}
