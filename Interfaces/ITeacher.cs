namespace StudyingSystem;

public interface ITeacher
{
    void BecomeCourseTeacher(ICourse course);

    IReadOnlyCollection<ICourse> GetAllCourses();

    string GetName();
}