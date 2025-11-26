namespace StudyingSystem;

public class BaseCourse : ICourse
{
    private readonly List<IStudent> _students;
    private ITeacher _teacher;

    protected BaseCourse(IList<IStudent> students, ITeacher teacher)
    {
        _students = students.ToList();
        _teacher = teacher;
    }
    
    public void EnrollStudent(IStudent student)
    {
        _students.Add(student);
    }

    public void DeductStudent(IStudent student)
    {
        if (!_students.Contains(student))
            throw new InvalidOperationException("No such student");

        _students.Remove(student);
    }

    public ITeacher GetTeacher()
    {
        return _teacher;
    }

    public void SetTeacher(ITeacher teacher)
    {
        _teacher = teacher;
    }

    public List<IStudent> GetStudents()
    {
        return _students;
    }
}