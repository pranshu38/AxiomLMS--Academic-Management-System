public class Student
{
    public int Id { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;

    // ✔ PLAIN PASSWORD (no MD5)
    public string Password { get; set; } = string.Empty;

    public int Status { get; set; }
}
