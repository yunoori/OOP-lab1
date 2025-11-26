using System.Collections.ObjectModel;
using StudyingSystem.StudyingSystemCode;

namespace StudyingSystem;

public class OflineCourseBuilder : ICourseBuilder
{
    private readonly List<IStudent> _students;

    private readonly ITeacher _teacher;

    private int _audienceNumber;

    public OflineCourseBuilder(ITeacher teacher)
    {
        _students = new List<IStudent>();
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

    public ICourseBuilder WithAudienceNumber(int audienceNumber)
    {
        _audienceNumber = audienceNumber;

        return this;
    }
    
    public ICourse Build()
    {
        ICourse course = new OflineCourse(_students, _teacher, _audienceNumber);
        _teacher.BecomeCourseTeacher(course);

        return course;
    }
}