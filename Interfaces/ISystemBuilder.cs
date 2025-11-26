namespace StudyingSystem.StudyingSystemCode;

public interface ISystemBuilder
{
    ISystemBuilder WithCourse(ICourse course);

    ISystem Build();
}