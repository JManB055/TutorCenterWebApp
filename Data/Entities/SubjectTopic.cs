using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class SubjectTopic
    {
        [Key]
        public int TopicID { get; set; }

        public string TopicName { get; set; }
    }
}
