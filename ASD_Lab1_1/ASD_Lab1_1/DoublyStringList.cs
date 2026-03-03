using System;

public class DoublyStringList
{
    private sealed class Node
    {
        public string Value;
        public Node? Prev;
        public Node? Next;

        public Node(string value)
        {
            Value = value;
            Prev = null;
            Next = null;
        }
    }

    private Node? head;
    private Node? tail;

    public DoublyStringList()
    {
        head = null;
        tail = null;
    }

    public bool IsEmpty()
    {
        return head == null;
    }

    public bool Insert(string value)
    {
        if (value == null) return false;

        Node n = new Node(value);

        if (IsEmpty())
        {
            head = n;
            tail = n;
        }
        else
        {
            n.Prev = tail;
            tail!.Next = n;
            tail = n;
        }

        return true;
    }

    public string DeleteAt(int index)
    {
        if (IsEmpty()) throw new InvalidOperationException("List is empty");
        if (index < 0) throw new ArgumentOutOfRangeException("index");

        Node? cur = head;
        int i = 0;

        while (cur != null && i < index)
        {
            cur = cur.Next;
            i++;
        }

        if (cur == null) throw new ArgumentOutOfRangeException("index");

        return Unlink(cur);
    }

    private string Unlink(Node node)
    {
        string removed = node.Value;

        Node? p = node.Prev;
        Node? n = node.Next;

        if (p == null)
            head = n;
        else
            p.Next = n;

        if (n == null)
            tail = p;
        else
            n.Prev = p;

        node.Prev = null;
        node.Next = null;

        return removed;
    }

    public void PrintForward()
    {
        Console.Write("[");
        Node? cur = head;
        while (cur != null)
        {
            Console.Write(cur.Value);
            if (cur.Next != null) Console.Write(", ");
            cur = cur.Next;
        }
        Console.WriteLine("]");
    }

    public void PrintBackward()
    {
        Console.Write("[");
        Node? cur = tail;
        while (cur != null)
        {
            Console.Write(cur.Value);
            if (cur.Prev != null) Console.Write(", ");
            cur = cur.Prev;
        }
        Console.WriteLine("]");
    }
}