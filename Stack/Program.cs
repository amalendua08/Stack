using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        Console.WriteLine("Stack Contents Are:");
        foreach(int item in stack)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("Count is:" + stack.Count);

        Console.WriteLine("Peek:" + stack.Peek());
        /*
        Console.WriteLine("Pop:" + stack.Pop());
        Console.WriteLine("Pop:"+ stack.Pop());
        Console.WriteLine("Stack Contents after pop Are:");
        foreach (int item in stack)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("Count is:" + stack.Count);
        Console.WriteLine("Contains 1:" + stack.Contains(1));

        stack.Clear();
        Console.WriteLine("Count after Clear is:" + stack.Count);*/

        int[] myArray = stack.ToArray();
        Console.WriteLine("Array Contents Are:");
        foreach (int item in myArray)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("Count:"+ stack.Count);

    }
}
