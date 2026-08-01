using Session02OOP.Inheritance;

namespace Session02OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class

            #region Declaring a variable from class
            //Student student01; // Declare a variable of type Student
            //student01 = new Student(); // Create a new instance of the Student class
            //                           // and assign it to the variable
            //student01.Id = 10;
            //student01.Name = "Ahmed"; // Set the Name property of the student01 object
            //student01.Age = 20; // Set the Age property of the student01 object
            //student01.Major = "CS";

            //student01 = new Student() { Id = 10, Name = "Ahmed", Age = 20, Major = "Cs" };
            //student01 = new Student(10, "Ahmed", 20, "CS");
            //student01 = new Student(10, "Ahmed", 20);
            //Console.WriteLine(student01.GetBirthYear()); // 2006
            //Console.WriteLine(student01); // Id = 0 : Name = Ahmed : Age = 20 : Birth Year =  2006
            #endregion

            #region Reference Type Behavior

            //Student std01 = new Student() { Name = "Ahmed", Age = 25 };
            //Student std02 = std01; // std02 references the same object as std01
            //Console.WriteLine($"std01 {std01}"); // std01 Id = 0 : Name = Ahmed : Age = 25 : Birth Year =  2001
            //Console.WriteLine($"std02 {std02}"); // std02 Id = 0 : Name = Ahmed : Age = 25 : Birth Year =  2001
            //std01.Age = 20;
            //std02.Name = "Mohamed";
            //Console.WriteLine("After Modifying Name and age");
            //Console.WriteLine($"std01 {std01}"); // std01 Id = 0 : Name = Mohamed : Age = 20 : Birth Year =  2006
            //Console.WriteLine($"std02 {std02}"); // std02 Id = 0 : Name = Mohamed : Age = 20 : Birth Year =  2006

            #endregion

            #endregion

            #region Inheritance and Constructor Chaining 
            Student student01 = new Student(10, "Ahmed", 25, "CS");
            Console.WriteLine(student01);

            Employee employee01 = new Employee(20, "Omar", 30, 5000);
            Console.WriteLine(employee01);


            Person p01 = new Person(10, "Salma", 25);
            Person p02 = new Student(10, "Salma", 25, "CS");
            //Console.WriteLine(p02.Major); // Invalid
            Person p03 = new Employee(10, "Salma", 25, 5000);
            //Console.WriteLine(p03.Salary); // Invalid

            #endregion

            #region Access Modifiers 
            //// Without Inheritance
            //TypeA typeA = new TypeA();
            //typeA.privateField = 10; // Invalid [Private]
            //typeA.privateProtectedField = 20; // Invalid [private Protected ] Without Inheritance [private]
            //typeA.protectedField = 30;// Invalid [ Protected ] Without Inheritance [private]
            //typeA.internalField = 40;// Invalid 
            //typeA.internalProtectedField = 50; // Invalid [ Internal Protected ] Without Inheritance [Internal]
            //typeA.publicField = 60; // Valid 

            //// With Inheritance 
            //TypeB typeB = new TypeB();
            //typeB.publicField = 60; // Only Public Is Accessible
            //// TypeB In Different Assembly
            //TypeC typeC = new TypeC();
            //typeC.publicField = 20; // Only Public Is Accessible



            #endregion
        }
    }
}
