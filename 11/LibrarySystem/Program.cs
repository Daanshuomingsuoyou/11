using System;

class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = new LibraryManager();

        library.AddItem(new Novel(1, "One Hundred Years of Solitude", "Gabriel García Márquez"));
        library.AddItem(new Magazine(2, "National Geographic", 202));
        library.AddItem(new TextBook(3, "C# Programming Guide", "Tsinghua University Press"));
        library.AddItem(new Novel(4, "To Live", "Yu Hua"));

        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        library.RegisterMember(alice);
        library.RegisterMember(bob);

        library.ShowCatalog();

        Console.WriteLine("\nBorrowing Operations:");

        var item1 = library.FindItemById(1);
        if (item1 != null) Console.WriteLine(alice.BorrowItem(item1));

        var item2 = library.FindItemById(2);
        if (item2 != null) Console.WriteLine(alice.BorrowItem(item2));

        var item3 = library.FindItemById(3);
        if (item3 != null) Console.WriteLine(alice.BorrowItem(item3));

        var item4 = library.FindItemById(4);
        if (item4 != null) Console.WriteLine(alice.BorrowItem(item4));

        Console.WriteLine($"\n{alice.Name}'s Borrowed Items:");
        foreach (var item in alice.GetBorrowedItems())
        {
            Console.WriteLine($"- {item.GetDetails()}");
        }

        if (item1 != null) Console.WriteLine(alice.ReturnItem(item1));

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}