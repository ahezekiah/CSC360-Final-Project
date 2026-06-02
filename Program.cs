using System;
using System.Collections.Generic;

namespace CSC360_Final_Project
{
    // OBSERVER PATTERN
    // Category: Behavioral Pattern
    // Purpose: Lets one object notify many other objects when something happens.
    // Example: A teacher sends an announcement, and all subscribed students receive it.

    // OBSERVER INTERFACE:
    // Every observer must have an Update method.
    public interface IObserver
    {
        void Update(string message);
    }

    // CONCRETE OBSERVER:
    // Student receives updates from the subject.
    public class Student : IObserver
    {
        private readonly string _name;

        public Student(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"{_name} received: {message}");
        }
    }

    // SUBJECT:
    // Teacher keeps track of all observers and notifies them.
    public class Teacher
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Notify(string announcement)
        {
            foreach (var observer in _observers)
            {
                observer.Update(announcement);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Observer Pattern Demo");
            Console.WriteLine("---------------------");

            // Subject
            Teacher teacher = new Teacher();

            // Observers
            Student amanda = new Student("Amanda");
            Student john = new Student("John");

            // Students subscribe to the teacher.
            teacher.Subscribe(amanda);
            teacher.Subscribe(john);

            // Teacher sends one message.
            // All subscribed students receive it automatically.
            teacher.Notify("Exam is Friday!");

            Console.WriteLine();
            Console.WriteLine("Demo Explanation:");
            Console.WriteLine("Observer is behavioral because it controls communication between objects.");
            Console.WriteLine("The teacher does not manually call each student by name.");
            Console.WriteLine("Instead, the teacher notifies everyone in the observer list.");

            Console.ReadLine();
        }
    }
}