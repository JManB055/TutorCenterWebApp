using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using WyckoffJoshuaSprint3.Data;
using WyckoffJoshuaSprint3.Data.Entities;

namespace WyckoffJoshuaSprint3.Pages
{
    //Creates a Session Info class to manage multiple sessions
    public class SessionInfo
    {
        public int SessionID;
        public DateOnly SessionDate;
        public TimeOnly SessionTime;
        public string SessionType;
        public string Subject;
        public string Instructor;
    }
    public class AccountModel : PageModel
    {
        //Declair global variables to display user info
        public string Username { get; set; }
        public string FirstName;
        public string LastName;
        public string UserEmail;
        public DateOnly UserBirthDate;
        public string MemberType;

        public ParentInfo Parent;

        public List<SessionInfo> ScheduledSessions = new List<SessionInfo>();

        private readonly MyApplicationDbContext _myApplicationDbContext;


        //The following code injects our Database context into our Razor Page Model.
        public AccountModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }

        public IActionResult OnGet()
        {
            //Gets all of the User and Session information from the database; Session info is stored in a list to allow multiple sessions displayed
            var user = _myApplicationDbContext.UserMaster.FirstOrDefault(u => u.UserName == User.Identity.Name);
            var Membership = _myApplicationDbContext.Membership.FirstOrDefault(u => u.MemberID == user.MemberID);
            Parent = _myApplicationDbContext.ParentInfo.FirstOrDefault(u => u.UserID == user.UserID);

            ScheduledSession session = _myApplicationDbContext.ScheduledSession.FirstOrDefault(u => u.UserID == user.UserID);
            bool hasSession = session != null;
            while (hasSession)
            {
                var type = _myApplicationDbContext.SessionType.FirstOrDefault(u => u.SessTypeID == session.SessTypeID);
                var inst = _myApplicationDbContext.Instructor.FirstOrDefault(u => u.InstID == session.InstID);
                var sub = _myApplicationDbContext.CourseSubject.FirstOrDefault(u => u.SubID == session.SubID);
                SessionInfo info = new SessionInfo
                {
                    SessionID = session.SessionID,
                    SessionDate = session.SessionDate,
                    SessionTime = session.SessionTime,
                    SessionType = type.SessTypeName,
                    Subject = sub.SubName,
                    Instructor = inst.InstName

                };
                ScheduledSessions.Add(info);
                session = _myApplicationDbContext.ScheduledSession.FirstOrDefault(u => (u.UserID == user.UserID) && (u.SessionID > session.SessionID));
                hasSession = session != null;
            }

            MemberType = Membership.MemberType;
            if (user == null) return RedirectToPage("/Login");
            Username = user.UserName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            UserEmail = user.UserEmail;
            UserBirthDate = user.UserBirthDate;
            return Page();
        }

        //Logic for the sign out button.
        public async Task<IActionResult> OnPostSignOut()
        {
            await HttpContext.SignOutAsync();

            return RedirectToPage("/Index");
        }
    }
}
