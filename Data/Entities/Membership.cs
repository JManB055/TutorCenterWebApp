using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class Membership
    {
        [Key]
        public int MemberID { get; set; }

        public string MemberType { get; set; }
    }
}
