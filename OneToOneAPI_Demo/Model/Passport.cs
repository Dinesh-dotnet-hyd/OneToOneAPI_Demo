using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Model
{
    public class Passport
    {
        [ForeignKey("PersonId")]
        public int PersonId {  get; set; }
        [Key]
        public int PassportNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpireDate { get; set; }
        public Person Person { get; set; }
    }
}
