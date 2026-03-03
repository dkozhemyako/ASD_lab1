using System;

public class ArrayIntList
{
    private readonly int[] _data;
    private int _size; 

    public ArrayIntList(int capacity)
    {
        if (capacity <= 0) throw new ArgumentException("capacity must be > 0");
        _data = new int[capacity];
        _size = 0;
    }

    public bool IsFull()
    {
        return _size == _data.Length;
    }

    public bool IsEmpty()
    {
        return _size == 0;
    }

    public bool Insert(int value)
    {
        if (IsFull()) return false;

        _data[_size] = value;
        _size++;
        return true;
    }

    public int DeleteAt(int index)
    {
        if (IsEmpty()) throw new InvalidOperationException("List is empty");
        if (index < 0 || index >= _size) throw new Exception("Index is out of range");

        int removed = _data[index];

        for (int i = index; i < _size - 1; i++)
            _data[i] = _data[i + 1];

        _size--;
        return removed;
    }

    public void Print()
    {
        Console.Write("[");
        for (int i = 0; i < _size; i++)
        {
            Console.Write(_data[i]);
            if (i < _size - 1) Console.Write(", ");
        }
        Console.WriteLine("]");
    }
}