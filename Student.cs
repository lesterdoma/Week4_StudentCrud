namespace Week4_StudentCrud;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = "";
    public string Course { get; set; } = "";
    public int YearLevel { get; set; }

    // Makes the ListBox show readable text
    public override string ToString() =>
        $"{StudentId} | {FullName} | {Course} | Year {YearLevel}";
}