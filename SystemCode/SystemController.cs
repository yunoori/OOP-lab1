namespace StudyingSystem.StudyingSystemCode;

public class SystemController: ISystem
{
    private readonly List<ICourse> _courses; //можно изменить коллекцию

    public SystemController(IList<ICourse> courses) //сама учебная система, как некий фасад, который всё контолирует
    {
        _courses = courses.ToList();
    }

    public void AddCourse(ICourse course)
    {
        _courses.Add(course);
    }

    public void DeleteCourse(ICourse course)
    {
        if (!_courses.Contains(course))
            throw new InvalidOperationException("no such course");

        _courses.Remove(course);
    }

    public IReadOnlyCollection<ICourse> GetAllCoursesOfSystem() //нельзя
    {
        return _courses;
    }
 
    public void AppointTeacher(ICourse course, ITeacher teacher)
    {
        course.SetTeacher(teacher);
        teacher.BecomeCourseTeacher(course);
    }

    public IReadOnlyCollection<ICourse> GetAllTeachersCourses(ITeacher teacher)
    {
        return teacher.GetAllCourses();
    }

    public IReadOnlyCollection<IStudent> GetAllCoursesStudents(ICourse course)
    {
        return course.GetStudents();
    }
    
}