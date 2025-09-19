using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class ScheduledSession
    {
        [Key]
        public int SessionID { get; set; }

        public DateOnly SessionDate { get; set; }
        public TimeOnly SessionTime { get; set; }
        public int SessTypeID { get; set; }
        public int SubID { get; set; }
        public int InstID { get; set; }
        public int UserID { get; set; }
    }
}
