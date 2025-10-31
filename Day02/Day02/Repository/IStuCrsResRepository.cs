using Day02.Models;

namespace Day02.Repository
{
    public interface IStuCrsResRepository
    {
        public StuCrsRes? GetStudentCourseResult(int studentId, int courseId);
    }
}
