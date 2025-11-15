using System.ComponentModel.DataAnnotations;

namespace Ocian_Oana_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last name")]
        public string LastName { get; set; } = string.Empty;

        public ICollection<Book>? Books { get; set; }
    }
}
