using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class CourseSubject
    {
        [Key]
        public int SubID { get; set; }

        public string SubName { get; set; }
        public int TopicID { get; set; }
    }
}
