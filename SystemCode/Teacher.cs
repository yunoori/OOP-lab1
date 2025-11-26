namespace StudyingSystem;

public class Teacher : ITeacher
{
    private string _name;
    private readonly List<ICourse> _courses;

    public Teacher(string name)
    {
        _name = name;
        _courses = new List<ICourse>();
    }

    public string GetName()
    {
        return _name;
    }

    public void BecomeCourseTeacher(ICourse course)
    {
        _courses.Add(course);
    }

    public IReadOnlyCollection<ICourse> GetAllCourses()
    {
        return _courses;
    }
}
