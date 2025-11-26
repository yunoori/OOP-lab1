using System.Collections.ObjectModel;

namespace StudyingSystem;

public class OnlineCourseBuilder : ICourseBuilder
{
    private readonly Collection<IStudent> _students;

    private readonly ITeacher _teacher;

    private string _website = "no website yet";

    public OnlineCourseBuilder(ITeacher teacher)
    {
        _students = new Collection<IStudent>();
        _teacher = teacher;
    }

    public ICourseBuilder WithStudent(IStudent student)
    {
        _students.Add(student);

        return this;
    }

    public ICourseBuilder WithStudents(Collection<IStudent> students)
    {
        foreach (IStudent student in students)
        {
            _students.Add(student);
        }

        return this;
    }

    public ICourseBuilder WithWebsite(string websiteName)
    {
        _website = websiteName; 

        return this;   
    }
    
    public ICourse Build()
    {
        ICourse course = new OnlineCourse(_students, _teacher, _website);
        _teacher.BecomeCourseTeacher(course);
        
        return course;
    }
}