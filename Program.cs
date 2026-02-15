using System;

namespace Task
{
    class Program
    {
        static void Main(string[] args)
        {


            // Problem 1

            Car car1 = new Car();
            Car car2 = new Car(1);
            Car car3 = new Car(2, "BMW");
            Car car4 = new Car(3, "Audi", 1500000);

            Calculator calc = new Calculator();
            Console.WriteLine(calc.Sum(2, 3));
            Console.WriteLine(calc.Sum(1, 2, 3));
            Console.WriteLine(calc.Sum(2.5, 3.5));

            Child child = new Child(2, 3, 4);

            Parent pNew = new ChildNew(2, 3, 4);
            Console.WriteLine(pNew.Product());

            Parent pOverride = new ChildOverride(2, 3, 4);
            Console.WriteLine(pOverride.Product());

            Parent p = new Parent(1, 2);
            Parent c = new Child(3, 4, 5);
            Console.WriteLine(p);
            Console.WriteLine(c);

            IShape rect = new Rectangle { Width = 4, Height = 5 };
            rect.Draw();
            rect.PrintDetails();

            IShape circle = new Circle { Radius = 3 };
            circle.PrintDetails();

            IMovable movable = new MovingCar();
            movable.Move();

            File file = new File();
            file.Read();
            file.Write();

            Shape shape = new RectShape { Width = 4, Height = 6 };
            shape.Draw();
            Console.WriteLine(shape.CalculateArea());
        }
    }



    //Question:
    // Why does defining a custom constructor suppress the default constructor in C#?
    
    // When a custom constructor is defined the compiler assumes
    // the developer will handle object initialization so it does
    // not generate the default constructor automatically
    // =========================================================
    // Problem 2
    class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public double Price { get; set; }

        public Car()
        {
            Id = 0;
            Brand = "Unknown";
            Price = 0;
        }

        public Car(int id)
        {
            Id = id;
        }

        public Car(int id, string brand)
        {
            Id = id;
            Brand = brand;
        }

        public Car(int id, string brand, double price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }
    }


    // Question:
    // How does method overloading improve code readability and reusability?
    // Answer:
    // It allows using the same method name for similar operations
    // making the code easier to understand and reuse
    // =========================================================
    // Problem 3
    class Calculator
    {
        public int Sum(int a, int b) => a + b;
        public int Sum(int a, int b, int c) => a + b + c;
        public double Sum(double a, double b) => a + b;
    }


    // Question:
    // What is the purpose of constructor chaining in inheritance?
    // Answer:
    // To reuse the base class constructor and ensure
    // proper initialization of inherited members
    // =========================================================
    // Problem 4
    class Parent
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Parent(int x, int y)
        {
            X = x;
            Y = y;
        }

        public virtual int Product()
        {
            return X * Y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    class Child : Parent
    {
        public int Z { get; set; }

        public Child(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }


    // Question:
    // How does new differ from override in method overriding?
    //
    // ANSWER:
    // new hides the base method (compile-time binding)
    // override replaces the base method (run-time binding)
    // =========================================================
    // Problem 5
    class ChildNew : Parent
    {
        public int Z { get; set; }

        public ChildNew(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        public new int Product()
        {
            return X * Y * Z;
        }
    }

    class ChildOverride : Parent
    {
        public int Z { get; set; }

        public ChildOverride(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        public override int Product()
        {
            return X * Y * Z;
        }
    }


    // Question:
    // Why is ToString() often overridden in custom classes?
    // Answer:
    // To provide a meaningful string representation
    // of the object for debugging and logging
    // =========================================================

    // =========================================================
    // Problem 6


    // Question:
    // Why cant you create an instance of an interface directly?
    // Answer:
    // Because interfaces contain no implementation
    // only method and property definitions.
    // =========================================================
    interface IShape
    {
        double Area { get; }
        void Draw();

        void PrintDetails()
        {
            Console.WriteLine($"Area = {Area}");
        }
    }

    class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public double Area => Width * Height;

        public void Draw()
        {
            Console.WriteLine("Drawing Rectangle");
        }
    }

    class Circle : IShape
    {
        public double Radius { get; set; }
        public double Area => Math.PI * Radius * Radius;

        public void Draw()
        {
            Console.WriteLine("Drawing Circle");
        }
    }

    // =========================================================
    // Problem 7

    // Question:
    // What are the benefits of default implementations in interfaces?
    // Answer:
    // They allow adding new methods without breaking
    // existing implementing classes
    // =========================================================

    // =========================================================
    // Problem 8

    // Question
    // Why is it useful to use an interface reference?
    //
    // ANSWER:
    // It provides polymorphism, loose coupling
    // and easier testing
    // =========================================================
    interface IMovable
    {
        void Move();
    }

    class MovingCar : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    // =========================================================
    // Problem 9


    // Question
    // How does C# overcome the limitation of single inheritance?
    //
    // Answer
    // By allowing a class to implement multiple interfaces
    // =========================================================
    interface IReadable
    {
        void Read();
    }

    interface IWritable
    {
        void Write();
    }

    class File : IReadable, IWritable
    {
        public void Read()
        {
            Console.WriteLine("Reading file");
        }

        public void Write()
        {
            Console.WriteLine("Writing file");
        }
    }

    // =========================================================
    // Problem 10

    // Question
    // What is the difference between a virtual and an abstract method?
    //
    // Answer
    // Virtual methods have implementation and optional override.
    // Abstract methods have no implementation and must be overridden.
    // =========================================================
    abstract class Shape
    {
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape");
        }

        public abstract double CalculateArea();
    }

    class RectShape : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public override void Draw()
        {
            Console.WriteLine("Drawing Rectangle Shape");
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    // =========================================================
    // ======================== Part 2 ===================
    //
    // Question:
    // What is the difference between class and struct in C#?
    //
    // Answer
    // Class:
    //  Reference type
    // Stored in Heap
    //  Supports inheritance
    //  Can be null
    //
    // Struct:
    // Value type
    // Stored in Stack
    // Does NOT support inheritance
    // Cannot be null
    //
    // ---------------------------------------------------------
    // Question
    // If inheritance is a relation between classes
    // clarify other relations between classes
    //
    // Answer:
    //  Association  : A uses B
    //  Aggregation  : A has B (weak relationship)
    //  Composition : A owns B (strong relationship)
    //  Dependency  : A depends on B temporarily
    // =========================================================

    // =========================================================
    // ======================== Part 3=======================
    //
    // Bonus:self study       
    // Topics studied:
    // - Constructors
    // - Method Overloading & Overriding
    // - Inheritance
    // - Polymorphism
    // - Interfaces
    // - Abstract Classes
    //
    // Bonus 2:
    // What is static and dynamic binding?
    //
    // Static Binding:
    // - Occurs at compile time
    // - Uses new keyword
    // - Faster but less flexible
    //
    // Dynamic Binding:
    // - Occurs at run time
    // - Uses override keyword
    // - Supports polymorphism
    // =========================================================
}