using AccessModifiers;

namespace Session02OOP.AccessModifiers
{
    internal class TypeC : TypeA
    {
        public TypeC()
        {
            //// With Inheritance 
            //privateField = 10; // Invalid private members are only accessible inside TypeA.
            //privateProtectedField = 20; // Invalid Requires inheritance AND the same assembly. Here you have inheritance, but not the same assembly.
            //protectedField = 30; // Inherited as Protected Member Can Be Accessed Inside Class Only
            //internalField = 40; // Invalid internal is only visible inside Assembly 01. Assembly 02 cannot even see it.
            //internalProtectedField = 50; // Inherited as Private Member Can Be Accessed Inside Class Only
            //publicField = 60;
        }
    }
}
