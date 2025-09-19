using WyckoffJoshuaSprint3.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace WyckoffJoshuaSprint3.Data
{
    public class MyApplicationDbContext : DbContext
    {
        public MyApplicationDbContext(DbContextOptions<MyApplicationDbContext> options) : base(options)
        { }

        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<ScheduledSession> ScheduledSession { get; set; }
        public DbSet<SessionType> SessionType { get; set; }
        public DbSet<CourseSubject> CourseSubject { get; set; }
        public DbSet<SubjectTopic> SubjectTopic { get; set; }
        public DbSet<Instructor> Instructor { get; set; }
        public DbSet<ParentInfo> ParentInfo { get; set; }
    }
}
