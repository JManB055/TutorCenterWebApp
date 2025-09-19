using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class ParentInfo
    {
        [Key]
        public int ParentId { get; set; }
        public string ParFirstName { get; set; }
        public string ParLastName { get; set; }
        public string ParEmail { get; set; }
        public DateOnly ParBirthDate { get; set; }

        public int UserID { get; set; }

    }
}
