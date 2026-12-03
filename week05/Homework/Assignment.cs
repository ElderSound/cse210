
public class Assignment
{
    private string _studentName;
    private string _topic;

    // Constructor
    public Assignment(string studentName, string topic)
    {
        _studentName = studentName;
        _topic = topic;
    }

    // Return the student's name
    public string GetStudentName()
    {
        return _studentName;
    }

    // Return the assignment topic
    public string GetTopic()
    {
        return _topic;
    }

    // Return a summary of the assignment
    public string GetSummary()
    {
        return $"{_studentName} - {_topic}";
    }
}
