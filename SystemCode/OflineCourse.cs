namespace StudyingSystem.StudyingSystemCode;

public class OflineCourse : BaseCourse
{
    public int AudienceNumber { get; }

    public OflineCourse(IList<IStudent> students, ITeacher teacher, int audienceNumber)
    : base(students, teacher) 
    { 
       AudienceNumber = audienceNumber;
    }
}