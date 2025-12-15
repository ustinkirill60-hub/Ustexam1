using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqToObjectsTasks
{

    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }

            Console.WriteLine("=== Задача 16: Проверка наличия элемента ===");
            Task16_Contains();
            Console.WriteLine();

        // Задача 16: Проверка наличия элемента в коллекции
        // Contains проверяет, содержится ли элемент в коллекции
        static void Task16_Contains()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            int searchValue = 3;
            int notInArray = 10;

            var contains3 = numbers.Contains(searchValue);
            var contains10 = numbers.Contains(notInArray);

            Console.WriteLine($"Исходный массив: {string.Join(", ", numbers)}");
            Console.WriteLine($"Содержит {searchValue}? {contains3}");
            Console.WriteLine($"Содержит {notInArray}? {contains10}");
        }

       