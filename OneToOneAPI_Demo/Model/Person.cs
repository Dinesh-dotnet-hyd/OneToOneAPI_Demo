using System.ComponentModel.DataAnnotations;

namespace OneToOneAPI_Demo.Model
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }
        public string Name { get; set; }
        public Passport Passport {  get; set; }
    }
}
