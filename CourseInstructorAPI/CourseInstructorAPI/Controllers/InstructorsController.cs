using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseInstructorAPI.Data;
using CourseInstructorAPI.DTOs;
using CourseInstructorAPI.Helpers;
using CourseInstructorAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace CourseInstructorAPI.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class InstructorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InstructorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("with-courses")]
        public async Task<ActionResult<GeneralResponse<List<InstructorWithCoursesDto>>>> GetInstructorsWithCourses()
        {
            var data = await _context.Instructors
                .Include(i => i.Courses)
                .Select(i => new InstructorWithCoursesDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Courses = i.Courses.Select(c => new CourseWithInstructorDto
                    {
                        CourseName = c.Name,
                        InstructorName = i.Name // ✅ نعين اسم المدرّس هنا بشكل مباشر
                    }).ToList()
                })
                .ToListAsync();

            return Ok(new GeneralResponse<List<InstructorWithCoursesDto>>
            {
                Success = true,
                Message = "Data retrieved successfully",
                Data = data
            });
        }


        [HttpPost]
        public async Task<ActionResult<GeneralResponse<InstructorWithCoursesDto>>> Create(InstructorWithCoursesDto dto)
        {
            var instructor = new Instructor
            {
                Name = dto.Name,
                Courses = dto.Courses.Select(c => new Course { Name = c.CourseName }).ToList()
            };

            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();

            //   DTO 
            var resultDto = new InstructorWithCoursesDto
            {
                Name = instructor.Name,
                Courses = instructor.Courses.Select(c => new CourseWithInstructorDto
                {
                    CourseName = c.Name,
                    InstructorName = instructor.Name
                }).ToList()
            };

            return Ok(new GeneralResponse<InstructorWithCoursesDto>
            {
                Success = true,
                Message = "Instructor created successfully",
                Data = resultDto
            });
        }


        // 
        
        [HttpPut("{id}")]
        public async Task<ActionResult<GeneralResponse<InstructorWithCoursesDto>>> UpdateInstructor(int id, InstructorWithCoursesDto updatedInstructor)
        {
            if (id != updatedInstructor.Id)
                return BadRequest(new GeneralResponse<string> { Success = false, Message = "Mismatched ID" });

            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound(new GeneralResponse<string> { Success = false, Message = "Instructor not found" });

            instructor.Name = updatedInstructor.Name;

            // تحديث الكورسات:
            instructor.Courses.Clear();
            foreach (var course in updatedInstructor.Courses)
            {
                instructor.Courses.Add(new Course { Name = course.CourseName });
            }

            await _context.SaveChangesAsync();

            var resultDto = new InstructorWithCoursesDto
            {
                Id = instructor.Id,
                Name = instructor.Name,
                Courses = instructor.Courses.Select(c => new CourseWithInstructorDto
                {
                    CourseName = c.Name,
                    InstructorName = instructor.Name
                }).ToList()
            };

            return Ok(new GeneralResponse<InstructorWithCoursesDto>
            {
                Success = true,
                Message = "Instructor updated",
                Data = resultDto
            });

        }

        //
        [HttpGet("{id}")]
        public async Task<ActionResult<GeneralResponse<InstructorWithCoursesDto>>> GetById(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound(new GeneralResponse<string> { Success = false, Message = "Instructor not found" });

            var dto = new InstructorWithCoursesDto
            {
                Id = instructor.Id,
                Name = instructor.Name,
                Courses = instructor.Courses.Select(c => new CourseWithInstructorDto
                {
                    CourseName = c.Name,
                    InstructorName = instructor.Name
                }).ToList()
            };

            return Ok(new GeneralResponse<InstructorWithCoursesDto>
            {
                Success = true,
                Message = "Instructor fetched successfully",
                Data = dto
            });
        }

        //

        [HttpDelete("{id}")]
        public async Task<ActionResult<GeneralResponse<string>>> DeleteInstructor(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound(new GeneralResponse<string> { Success = false, Message = "Instructor not found" });

            _context.Courses.RemoveRange(instructor.Courses); // حذف الكورسات المرتبطة
            _context.Instructors.Remove(instructor);          // حذف المدرّس
            await _context.SaveChangesAsync();

            return Ok(new GeneralResponse<string>
            {
                Success = true,
                Message = "Instructor and related courses deleted"
            });
        }

        
    }
}
