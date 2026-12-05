using System;
using System.Collections.Generic;

class Program
{
    static T Max<T>(T a, T b, T c) where T : IComparable<T>
    {
        T max = a;

        if (b.CompareTo(max) > 0)
            max = b;

        if (c.CompareTo(max) > 0)
            max = c;

        return max;
    }

    static T Min<T>(T a, T b, T c) where T : IComparable<T>
    {
        T min = a;

        if (b.CompareTo(min) < 0)
            min = b;

        if (c.CompareTo(min) < 0)
            min = c;

        return min;
    }

    static T Sum<T>(T[] numbers)
    {
        dynamic sum = 0;

        foreach (T number in numbers)
        {
            sum += (dynamic)number;
        }

        return sum;
    }

    static List<T> FilterByTwoCriteria<T>(
        List<T> items,
        Predicate<T> first,
        Predicate<T> second)
    {
        List<T> result = new List<T>();

        foreach (T item in items)
        {
            if (first(item) && second(item))
                result.Add(item);
        }

        return result;
    }

    static void Main()
    {
        Console.WriteLine("max: " + Max(10, 25, 15));
        Console.WriteLine("max: " + Max(2.5, 8.7, 4.1));

        Console.WriteLine("min: " + Min(10, 25, 15));
        Console.WriteLine("min: " + Min(2.5, 8.7, 4.1));

        int[] numbers = { 1, 2, 3, 4, 5 };
        double[] values = { 1.5, 2.5, 3.5 };

        Console.WriteLine("sum: " + Sum(numbers));
        Console.WriteLine("sum: " + Sum(values));

        MyStack<int> stack = new MyStack<int>();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine("stack count: " + stack.Count);
        Console.WriteLine("stack peek: " + stack.Peek());
        Console.WriteLine("stack pop: " + stack.Pop());

        MyQueue<string> queue = new MyQueue<string>();

        queue.Enqueue("apple");
        queue.Enqueue("banana");
        queue.Enqueue("orange");

        Console.WriteLine("queue count: " + queue.Count);
        Console.WriteLine("queue peek: " + queue.Peek());
        Console.WriteLine("queue dequeue: " + queue.Dequeue());

        List<int> numbersList = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> filteredNumbers = FilterByTwoCriteria(
            numbersList,
            x => x % 2 == 0,
            x => x > 4
        );

        Console.WriteLine("filtered numbers:");
        foreach (int number in filteredNumbers)
            Console.Write(number + " ");

        Console.WriteLine();

        List<string> words = new List<string> { "apple", "car", "banana", "cat", "orange" };

        List<string> filteredWords = FilterByTwoCriteria(
            words,
            x => x.Length > 3,
            x => x.Contains("a")
        );

        Console.WriteLine("filtered words:");
        foreach (string word in filteredWords)
            Console.Write(word + " ");

        Console.WriteLine();
    }
}

class MyStack<T>
{
    private List<T> items = new List<T>();

    public int Count
    {
        get { return items.Count; }
    }

    public void Push(T value)
    {
        items.Add(value);
    }

    public T Pop()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("stack is empty");

        T value = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);

        return value;
    }

    public T Peek()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("stack is empty");

        return items[items.Count - 1];
    }
}
class MyQueue<T>
{
    private List<T> items = new List<T>();

    public int Count
    {
        get { return items.Count; }
    }

    public void Enqueue(T value)
    {
        items.Add(value);
    }

    public T Dequeue()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("queue is empty");

        T value = items[0];
        items.RemoveAt(0);

        return value;
    }

    public T Peek()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("queue is empty");

        return items[0];
    }
}