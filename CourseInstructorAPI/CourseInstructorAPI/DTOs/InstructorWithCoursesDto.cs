namespace CourseInstructorAPI.DTOs
{

    public class InstructorWithCoursesDto
    {
        public int Id { get; set; }               

        public string Name { get; set; }
        public List<CourseWithInstructorDto> Courses { get; set; }
    }
}
