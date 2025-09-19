using System.ComponentModel.DataAnnotations;

namespace WyckoffJoshuaSprint3.Data.Entities
{
    public class SessionType
    {
        [Key]
        public int SessTypeID { get; set; }

        public string SessTypeName { get; set; }
    }
}
