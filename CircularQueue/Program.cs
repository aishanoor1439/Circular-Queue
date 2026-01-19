using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircularQueue
{
    internal class Program
    {
        static int N = 5; 
        static int[] A = new int[N];
        static int front = -1;
        static int rear = -1;

        static bool IsEmpty()
        {
            return (front == -1 && rear == -1);
        }

        static bool IsFull()
        {
            if ((rear + 1) % N == front)
            {
                Console.WriteLine("Queue is full");
                return true;
            }
            return false;
        }

        static void Enqueue(int x)
        {
            if (IsFull())
                return;
            else if (IsEmpty())
            {
                front = 0;
                rear = 0;
                A[rear] = x;
            }
            else
            {
                rear = (rear + 1) % N;
                A[rear] = x;
            }
            Console.WriteLine($"{x} enqueued successfully.");
        }

        static void Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is empty");
                return;
            }
            else if (front == rear)
            {
                Console.WriteLine($"Dequeued element: {A[front]}");
                front = rear = -1;
            }
            else
            {
                Console.WriteLine($"Dequeued element: {A[front]}");
                front = (front + 1) % N;
            }
        }

        static void Peek()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is empty");
                return;
            }
            Console.WriteLine($"Front element: {A[front]}");
        }

        static void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is empty");
                return;
            }

            Console.Write("Queue elements: ");
            int i = front;
            while (true)
            {
                Console.Write(A[i] + " ");
                if (i == rear)
                    break;
                i = (i + 1) % N;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Enqueue(10);
            Enqueue(20);
            Enqueue(30);
            Enqueue(40);
            Enqueue(50); 

            Display();

            Peek();

            Dequeue();
            Dequeue();

            Display();

            Enqueue(60);
            Enqueue(70);

            Display();

            Peek();

            Console.ReadLine();
        }
    }
}
