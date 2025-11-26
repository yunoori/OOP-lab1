namespace StudyingSystem;

public class OnlineCourse : BaseCourse, ICourse
{
    public string WebsiteOfCourse { get; }

    public OnlineCourse(IList<IStudent> students, ITeacher teacher, string websiteOfCourse)
    : base(students, teacher) 
    { 
        WebsiteOfCourse = websiteOfCourse;
    }
}