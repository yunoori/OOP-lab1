using System.Collections.ObjectModel;

namespace StudyingSystem.StudyingSystemCode;

public class SystemBuilder : ISystemBuilder
{
    Collection<ICourse> courses = [];

    public ISystemBuilder WithCourse(ICourse course)
    {
        courses.Add(course);

        return this;
    }

    public ISystem Build()
    {
        return new SystemController(courses);
    }
}