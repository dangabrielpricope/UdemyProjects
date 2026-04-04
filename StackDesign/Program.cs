using System;
using System.Collections;
using System.Collections.Generic;

namespace StackDesign
{
   
    
    class Stack<T>
    {
        private T[] _items;
        private int _top;
        public Stack(int capacity)
        {
            _items = new T[capacity];
            _top = -1;
        }
        public void Push(T item)
        {
            if (_top == _items.Length - 1)
                throw new InvalidOperationException("Stack is full.");
            _items[++_top] = item;
        }
        public T Pop()
        {
            if (_top == -1)
                throw new InvalidOperationException("Stack is empty.");
            return _items[_top--];
        }
        
        public bool IsEmpty()
        {
            return _top == -1;
        }
        public int Count()
        {
            return _top + 1;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            var stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
           

        }
    }
}
