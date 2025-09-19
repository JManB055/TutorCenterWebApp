using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class Instructor
    {
        [Key]
        public int InstID { get; set; }

        public string InstName { get; set; }
        public string InstEmail { get; set; }
    }
}
