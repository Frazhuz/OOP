namespace LibrarySystem.Models;

public sealed class Field
{
    public Field(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }

    public string Name { get; }

    public override string ToString() => Name;
}
