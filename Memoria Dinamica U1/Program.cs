using System;
using System.Collections; 

namespace EjemploCola
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue cola = new Queue();
            cola.Enqueue(20);
            cola.Enqueue(10);
            cola.Enqueue(5);

            while (cola.Count > 0)
            {
                int dato = (int)cola.Dequeue();
                Console.WriteLine(dato);
            }
            Console.ReadKey();
        }
    }
}