using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WyckoffJoshuaSprint3.Data;
using WyckoffJoshuaSprint3.Data.Entities;

namespace WyckoffJoshuaSprint3.Pages
{
    [Authorize]
    public class CourseSignUpModel : PageModel
    {
        //Create data types for all form information
        [BindProperty]
        public DateOnly SessionDate { get; set; }
        [BindProperty]
        public TimeOnly SessionTime { get; set; }
        [BindProperty]
        public int SessTypeID { get; set; }
        [BindProperty]
        public int SubID { get; set; }
        [BindProperty]
        public int InstID { get; set; }
        [BindProperty]
        public int UserID { get; set; }

        public SelectList listofsessiontypes { get; set; }
        public SelectList listofsubjects { get; set; }
        public SelectList listofinstructors { get; set; }

        public string Message { get; set; }

        private readonly MyApplicationDbContext _myApplicationDbContext;

        public CourseSignUpModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }

        public IActionResult OnGet()
        {
            //Populates drop down lists
            listofsessiontypes = new SelectList(_myApplicationDbContext.SessionType, "SessTypeID", "SessTypeName");
            listofsubjects = new SelectList(_myApplicationDbContext.CourseSubject, "SubID", "SubName");
            listofinstructors = new SelectList(_myApplicationDbContext.Instructor, "InstID", "InstName");
            return Page();
        }

        //Adds information to database
        public async Task<IActionResult> OnPostScheduleSession()
        {
            //If nothing is selected from any drop down, throw error
            if (SessTypeID == 0 ||
                SubID == 0 ||
                InstID == 0)
            {
                Message = "Some required field is empty.";
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                listofsessiontypes = new SelectList(_myApplicationDbContext.SessionType, "SessTypeID", "SessTypeName");
                listofsubjects = new SelectList(_myApplicationDbContext.CourseSubject, "SubID", "SubName");
                listofinstructors = new SelectList(_myApplicationDbContext.Instructor, "InstID", "InstName");
                return Page();
            }

            //Save input to UserMaster object
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            var user = await _myApplicationDbContext.UserMaster.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            //Save input to ScheduledSession object
            var session = new ScheduledSession
            {
                SessionDate = SessionDate,
                SessionTime = SessionTime,
                SessTypeID = SessTypeID,
                SubID = SubID,
                InstID = InstID,
                UserID = user.UserID
            };

            //Add to the database
            _myApplicationDbContext.ScheduledSession.Add(session);
            await _myApplicationDbContext.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
    }
}
