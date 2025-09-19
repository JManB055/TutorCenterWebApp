using WyckoffJoshuaSprint3.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using WyckoffJoshuaSprint3.Data.Entities;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace WyckoffJoshuaSprint3.Pages
{

    //UserInfo class and getUserInfo used to transfer data between pages.
    public class UserInfo
    {
        public string Username;
        public byte[] PasswordHash;
        public byte[] PasswordSalt;
        public string FirstName;
        public string LastName;
        public string UserPhone;
        public string UserEmail;
        public DateOnly UserBirthDate;
        public int MemberID;
    }
    public static class getUserInfo
    {
        public static UserInfo userInfo = new UserInfo();
    }
    public class NewUserModel : PageModel
    {
        //Declare all variables for the form
        [BindProperty]
        [Required(ErrorMessage = "Please enter a Username.")]
        public string Username { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter a Password.")]
        public string Password { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your First Name.")]
        public string FirstName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your Last Name.")]
        public string LastName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your Last Name.")]
        public string UserPhone { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your Email.")]
        public string UserEmail { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your Birth Date.")]
        public DateOnly UserBirthDate { get; set; }

        public string Message { get; set; }

        private readonly MyApplicationDbContext _myApplicationDbContext;


        //The following code injects our Database context into our Razor Page Model.
        public NewUserModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostNewAccount()
        {
            //Checks to see if all fields are filled
            if (Username == null ||
                Password == null ||
                FirstName == null ||
                LastName == null ||
                UserEmail == null ||
                UserPhone == null)
            {
                Message = "Some required field is empty.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            //Check if Phone and Email are valid using RegEx
            string emailPattern = @"\w+@\w+\.\w+"; //text@text.text
            string phonePattern1 = @"\d\d\d\d\d\d\d\d\d\d"; //5555555555
            string phonePattern2 = @"\(\d\d\d\)\d\d\d\-\d\d\d\d"; //(555)555-5555
            string phonePattern3 = @"\(\d\d\d\)\s\d\d\d\-\d\d\d\d"; //(555) 555-5555
            string phonePattern4 = @"\d\d\d\s\d\d\d\s\d\d\d\d"; //555 555 5555

            if (!(Regex.IsMatch(UserEmail, emailPattern)))
            {
                Message = "E-mail is invalid.";
                return Page();
            }

            if (Regex.IsMatch(UserPhone, phonePattern1))
            {

            }
            else if (Regex.IsMatch(UserPhone, phonePattern2))
            {
                UserPhone = UserPhone.Substring(1, 3) + UserPhone.Substring(5, 3) + UserPhone.Substring(9, 4);
            }
            else if (Regex.IsMatch(UserPhone, phonePattern3))
            {
                UserPhone = UserPhone.Substring(1, 3) + UserPhone.Substring(6, 3) + UserPhone.Substring(10, 4);
            }
            else if (Regex.IsMatch(UserPhone, phonePattern4))
            {
                UserPhone = UserPhone.Substring(0, 3) + UserPhone.Substring(4, 3) + UserPhone.Substring(8, 4);
            }
            else
            {
                Message = "Phone Number is invalid. Use one of the following formats:\n" +
                    "\t5555555555;" +
                    "\t(555)555-5555;" +
                    "\t(555) 555-5555;" +
                    "\t555 555 5555";
                return Page();
            }

            /*Checks to see if password is valid; Must be:
             * At least 5 characters
             * Cannot contain white space characters
             * Must contain special character
             * Must contain a number
             */
            //If password is too short
            if (Password.Length < 5)
            {
                Message = "Password must contain at least 5 characters.";
                return Page();
            }
            //If password contains white space character
            if (Regex.IsMatch(Password, @"\s"))
            {
                Message = "Password contains invalid character.";
                return Page();
            }
            //If password doesn't contain a special character
            if (!Regex.IsMatch(Password, @"\W"))
            {
                Message = "Password must contain special character.";
                return Page();
            }
            //If password doesn't contain a number
            if (!Regex.IsMatch(Password, @"\d"))
            {
                Message = "Password must contain a number.";
                return Page();
            }

            //Checks if username is taken
            var userCheck = await _myApplicationDbContext.UserMaster.FirstOrDefaultAsync(u => u.UserName == Username);
            if (userCheck != null)
            {
                Message = "Username is already taken.";
                return Page();
            }

            //Used to check if parent info is required. If it is, user is redirected to input the info.
            DateOnly ageLimit = DateOnly.FromDateTime(DateTime.Now);
            ageLimit = ageLimit.AddYears(-18);



            //Hash and Salt the password entered on the form.
            CreatePasswordHash(Password, out byte[] passwordHash, out byte[] passwordSalt);

            if (UserBirthDate > ageLimit)
            {
                getUserInfo.userInfo.Username = Username;
                getUserInfo.userInfo.PasswordHash = passwordHash;
                getUserInfo.userInfo.PasswordSalt = passwordSalt;
                getUserInfo.userInfo.FirstName = FirstName;
                getUserInfo.userInfo.LastName = LastName;
                getUserInfo.userInfo.UserEmail = UserEmail;
                getUserInfo.userInfo.UserPhone = UserPhone;
                getUserInfo.userInfo.UserBirthDate = UserBirthDate;
                getUserInfo.userInfo.MemberID = 1;



                return RedirectToPage("/ParentSignUp");
            }

            //Save input to UserMaster object
            var user = new UserMaster
            {
                UserName = Username,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                FirstName = FirstName,
                LastName = LastName,
                UserPhone = UserPhone,
                UserEmail = UserEmail,
                UserBirthDate = UserBirthDate,
                MemberID = 1
            };

            //Add to the database

            _myApplicationDbContext.UserMaster.Add(user);
            await _myApplicationDbContext.SaveChangesAsync();

            return RedirectToPage("/Login");
        }

        //Salts and Hashes password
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
