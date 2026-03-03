using System;

class Program
{
    static void Main()
    {
        // ArrayIntList
        Console.WriteLine("Level 1: ArrayIntList (int[])");

        ArrayIntList list = new ArrayIntList(10);

        list.Insert(10);
        list.Insert(20);
        list.Insert(30);
        list.Insert(40);
        list.Insert(50);

        Console.Write("After insert: ");
        list.Print();

        int removed1 = list.DeleteAt(1);
        int removed2 = list.DeleteAt(2);

        Console.WriteLine("Removed: " + removed1 + ", " + removed2);

        Console.Write("After delete: ");
        list.Print();

        //DoublyStringList
        Console.WriteLine();
        Console.WriteLine("Level 2: DoublyStringList (string)");

        DoublyStringList d = new DoublyStringList();

        // вставка
        d.Insert("10");
        d.Insert("20");
        d.Insert("30");
        d.Insert("40");
        d.Insert("50");

        Console.Write("After insert (forward): ");
        d.PrintForward();

        Console.Write("After insert (backward): ");
        d.PrintBackward();

        //видалимо перший елемент (head)
        string r1 = d.DeleteAt(0);

        // 2) видалимо елемент з середини
        string r2 = d.DeleteAt(1);

        Console.WriteLine("Removed: " + r1 + ", " + r2);

        Console.Write("After delete (forward): ");
        d.PrintForward();

        Console.Write("After delete (backward): ");
        d.PrintBackward();
    }
}