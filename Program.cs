using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace For_each_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] a = new int [10] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
            //foreach (int i in a)
            //{
            //    Console.WriteLine(i);
            //}
            //=====stack example-========
            Stack stack = new Stack();
            stack.Push("first");
            stack.Push("second");
            stack.Push("third");
            stack.Push("fourth");
            stack.Push("fifth");
            Console.WriteLine("statck elements are:");
            foreach(var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("pop an elemnts are :"+stack.Pop());
            foreach(var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("peek elements are:"+stack.Peek());
            foreach(var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("number of elements are:"+stack.Count);
            stack.Clear();
            Console.WriteLine("number of elements are:" + stack.Count);

        }
    }
}
