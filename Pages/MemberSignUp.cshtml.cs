using WyckoffJoshuaSprint3.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using WyckoffJoshuaSprint3.Data.Entities;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace WyckoffJoshuaSprint3.Pages
{
    [Authorize]
    public class MemberSignUpModel : PageModel
    {
        [BindProperty]
        public int MemberID { get; set; }
        //[BindProperty]
        //public string MemberType { get; set; }

        public SelectList listofmembertypes { get; set; }

        public string Message { get; set; }

        private readonly MyApplicationDbContext _myApplicationDbContext;

        public MemberSignUpModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }


        public IActionResult OnGet()
        {
            listofmembertypes = new SelectList(_myApplicationDbContext.Membership, "MemberID", "MemberType");
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStatus()
        {
            //Throws error if nothing is selected.
            if (MemberID == 0)
            {
                Message = "Some required field is empty.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                listofmembertypes = new SelectList(_myApplicationDbContext.Membership, "MemberID", "MemberType");
                return Page();
            }

            //Save input to UserMaster object
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            //Find the record in the database
            var user = await _myApplicationDbContext.UserMaster.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            user.MemberID = MemberID;

            //Update the membership status
            _myApplicationDbContext.UserMaster.Update(user);
            await _myApplicationDbContext.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
    }
}
