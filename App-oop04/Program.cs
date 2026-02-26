namespace App_oop04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //part1

            //Q1

            //Static Binding(Early Binding)  
            //   Happens at compile time
            //   Method call is decided by the reference type
            //   Used with method overloading    
            //   No polymorphism Supports 




            //EX
            //    class MathOperations
            //{
            //    public int Add(int a, int b)
            //    {
            //        return a + b;
            //    }

            //    public double Add(double a, double b)
            //    {
            //        return a + b;
            //    }
            //}



            //    Dynamic Binding(Late Binding)
            //     Happens at runtime
            //     Method call is decided by the object type
            //    Used with method overriding
            //    runtime polymorphism


            //EX

            //    class Animal
            //{
            //    public virtual void Speak()
            //    {
            //        Console.WriteLine("Animal makes a sound");
            //    }
            //}

            //class Dog : Animal
            //{
            //    public override void Speak()
            //    {
            //        Console.WriteLine("Dog barks");
            //    }
            //}


            //q2




            //    Method Overloading  
            //    Same method name, different parameters  
            //      Happens in same class 
            //      No inheritance required 
            //     Compile-time polymorphism   
            //      Uses Static Binding



            //    //EX

            //    class Calculator
            //{
            //    public int Multiply(int a, int b)
            //    {
            //        return a * b;
            //    }

            //    public int Multiply(int a, int b, int c)
            //    {
            //        return a * b * c;
            //    }
            //}





            //Method Overriding
            //    Same method name, same parameters
            //    Happens in parent & child classes
            //    Requires inheritance
            //    Runtime polymorphism
            //    Uses Dynamic Binding


            //    //EX



            //    class Shape
            //{
            //    public virtual void Draw()
            //    {
            //        Console.WriteLine("Drawing Shape");
            //    }
            //}

            //class Circle : Shape
            //{
            //    public override void Draw()
            //    {
            //        Console.WriteLine("Drawing Circle");
            //    }
            //}





            //Q3


            //    Example Using All Keywords


            //    abstract class Vehicle
            //{
            //    public abstract void Start();   // Must be overridden
            //}

            //class Car : Vehicle
            //{
            //    public sealed override void Start()
            //    {
            //        Console.WriteLine("Car Started");
            //    }
            //}

            //class ElectricCar : Car
            //{
            //    // ❌ Cannot override because method is sealed
            //}





            // Example Using base

            //    class Parent
            //{
            //    public virtual void Show()
            //    {
            //        Console.WriteLine("Parent Method");
            //    }
            //}

            //class Child : Parent
            //{
            //    public override void Show()
            //    {
            //        base.Show(); // Call parent version
            //        Console.WriteLine("Child Method");
            //    }
            //}



        }
    }
}
