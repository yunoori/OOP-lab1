using StudyingSystem;
using StudyingSystem.StudyingSystemCode;
using Xunit;

public class StudyingSystemTests
{
    [Fact]
    public void AddCourseTest()
    {
        // Arrange
        ITeacher teacher = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacher);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ISystem system = systemBuilder.Build();

        //Act
        system.AddCourse(onlineCourse);

        // Assert
        Assert.Single(system.GetAllCoursesOfSystem());
    }

    [Fact]
    public void DeleteCourseTest()
    {
        // Arrange
        ITeacher teacher = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacher);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ISystem system = systemBuilder.WithCourse(onlineCourse).Build();

        //Act
        system.DeleteCourse(onlineCourse);

        // Assert
        Assert.Empty(system.GetAllCoursesOfSystem());
    }

    [Fact]
    public void EnrollStudentTest()
    {
        // Arrange
        ITeacher teacher = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacher);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ISystem system = systemBuilder.WithCourse(onlineCourse).Build();

        //Act
        onlineCourse.EnrollStudent(new Student("Bob"));

        // Assert
        Assert.Single(system.GetAllCoursesStudents(onlineCourse));
    }

    [Fact]
    public void DeductStudentTest()
    {
        // Arrange
        ITeacher teacher = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacher);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ISystem system = systemBuilder.WithCourse(onlineCourse).Build();
        IStudent studentBob = new Student("Bob");
        onlineCourse.EnrollStudent(studentBob);

        //Act
        onlineCourse.DeductStudent(studentBob);

        // Assert
        Assert.Empty(system.GetAllCoursesStudents(onlineCourse));
    }

    [Fact]
    public void GetStudentNameTest()
    {
        // Arrange
        ITeacher teacher = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacher);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ISystem system = systemBuilder.WithCourse(onlineCourse).Build();

        //Act
        onlineCourse.EnrollStudent(new Student("Bob"));

        // Assert
        Assert.Equal("Bob", system.GetAllCoursesStudents(onlineCourse).ElementAt(0).Name);
    }

    [Fact]
    public void TeachersCoursesTest()
    {
        // Arrange
        ITeacher teacherBen = new Teacher("Ben");
        ISystemBuilder systemBuilder = new SystemBuilder();
        ICourseBuilder onlineCourseBuilder = new OnlineCourseBuilder(teacherBen);
        ICourseBuilder oflineCourseBuilder = new OflineCourseBuilder(teacherBen);
        ICourse onlineCourse = onlineCourseBuilder.Build();
        ICourse oflineCourse = oflineCourseBuilder.Build();
        ISystem system = systemBuilder.WithCourse(onlineCourse).WithCourse(oflineCourse).Build();
        
        //Act 
        IReadOnlyCollection<ICourse> bensCourses = system.GetAllTeachersCourses(teacherBen);        

        //Arrange
        Assert.True(bensCourses.ElementAt(0) == onlineCourse);
        Assert.True(bensCourses.ElementAt(1) == oflineCourse);
    }
    
}