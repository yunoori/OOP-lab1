namespace StudyingSystem;

public interface ICourse
{
    void EnrollStudent(IStudent student);

    void DeductStudent(IStudent student);

    List<IStudent> GetStudents();

    ITeacher GetTeacher();

    void SetTeacher(ITeacher teacher);
}
