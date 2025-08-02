using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Grade { get; set; }

        public string Department { get; set; }

        
        public string CollegeName { get; set; }
        public string City { get; set; }

        public string Address { get; set; }

        public string Gender { get; set; }


        public string Branch { get; set; }
        public string Mobile { get; set; }

        public int Age { get; set; }

       
    }
}
