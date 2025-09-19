using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class UserMaster
    {
        [Key]
        public int UserID { get; set; }

        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserPhone { get; set; }
        public string UserEmail { get; set; }
        public DateOnly UserBirthDate { get; set; }
        public int MemberID { get; set; }
    }
}
