namespace Week4_StudentCrud;

public static class StudentValidator
{
    // Returns null if valid, otherwise an error message
    public static string? Validate(string name, string course, string yearText, out int year)
    {
        year = 0;

        if (string.IsNullOrWhiteSpace(name))
            return "Full name is required.";
        if (name.Trim().Length > 100)
            return "Full name must be 100 characters or fewer.";

        if (string.IsNullOrWhiteSpace(course))
            return "Course is required.";
        if (course.Trim().Length > 20)
            return "Course must be 20 characters or fewer.";

        if (!int.TryParse(yearText, out year))
            return "Year level must be a number.";
        if (year < 1 || year > 4)
            return "Year level must be between 1 and 4.";

        return null;
    }
}