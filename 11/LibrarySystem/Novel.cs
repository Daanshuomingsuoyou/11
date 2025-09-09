public class Novel : LibraryItem
{
    private readonly string author;
    public string Author => author;

    public Novel(int id, string title, string author) : base(id, title, ItemType.Novel)
    {
        this.author = author;
    }

    public override string GetDetails()
    {
        return $"Novels: {Title}, Author: {Author}";
    }
}