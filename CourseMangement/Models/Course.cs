using System.ComponentModel.DataAnnotations;

namespace CourseMangement.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string? Crs_name { get; set; } 
        public string? Crs_desc { get; set; }
        public int? Duration { get; set; } 

    }
}


