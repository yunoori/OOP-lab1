using System.Collections.ObjectModel;

namespace StudyingSystem;

public interface ICourseBuilder
{
    ICourseBuilder WithStudent(IStudent student);

    ICourseBuilder WithStudents(Collection<IStudent> students);

    ICourse Build();
}

//сложные объекты
//изоляция сборки от внутрянки
//различные представления