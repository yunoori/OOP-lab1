namespace StudyingSystem;

public interface ISystem
{
    void AddCourse(ICourse course);

    void DeleteCourse(ICourse course);

    void AppointTeacher(ICourse course, ITeacher teacher);

    IReadOnlyCollection<ICourse> GetAllCoursesOfSystem();

    IReadOnlyCollection<ICourse> GetAllTeachersCourses(ITeacher teacher);

    IReadOnlyCollection<IStudent> GetAllCoursesStudents(ICourse course);
}