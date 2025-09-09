using System.Collections.Generic;

public class Member
{
    private readonly string name;
    private readonly List<LibraryItem> borrowedItems;

    public string Name => name;
    public List<LibraryItem> BorrowedItems => borrowedItems;

    public Member(string name)
    {
        this.name = name;
        this.borrowedItems = new List<LibraryItem>();
    }

    public string BorrowItem(LibraryItem item)
    {
        if (borrowedItems.Count >= 3)
        {
            return "You cannot borrow more than 3 items.";
        }
        borrowedItems.Add(item);
        return $"{item.Title} has been added to {Name}'s borrowing list.";
    }

    public string ReturnItem(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            return $"{item.Title} has been successfully returned.";
        }
        return "This item is not in the borrowing list.";
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return borrowedItems;
    }
}