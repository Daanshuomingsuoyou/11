using System;

public enum ItemType
{
    Novel,
    Magazine,
    TextBook
}

public abstract class LibraryItem
{
    private readonly int id;
    private readonly string title;
    private readonly ItemType itemType;

    public int Id => id;
    public string Title => title;
    public ItemType Type => itemType;

    public LibraryItem(int id, string title, ItemType itemType)
    {
        this.id = id;
        this.title = title;
        this.itemType = itemType;
    }

    public abstract string GetDetails();
}