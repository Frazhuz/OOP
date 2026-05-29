namespace LibrarySystem.Models;

public sealed class Scientist
{
    public Scientist(int id, string fullName, string organization)
    {
        Id = id;
        FullName = fullName;
        Organization = organization;
    }

    public int Id { get; }

    public string FullName { get; }

    public string Organization { get; }

    public override string ToString() => $"{FullName}, {Organization}";
}
