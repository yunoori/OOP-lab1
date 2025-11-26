namespace StudyingSystem.StudyingSystemCode;

public class Student : IStudent
{ 
    public string Name { get; }

    public Student(string name)
    {
        Name = name;
    }
}
