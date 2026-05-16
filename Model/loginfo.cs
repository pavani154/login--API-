using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace login.Model
{
    [Table("loginfo")]
    public class loginfo
    {
        internal object login;

        [Key]
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
    }
}
