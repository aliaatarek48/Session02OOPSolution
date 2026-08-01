namespace AccessModifiers
{
    public class TypeB : TypeA
    {
        public TypeB()
        {
            // With Inheritance 
            //privateField = 10; // Invalid [Inherited but is not accessible]
            privateProtectedField = 20;
            protectedField = 30; //  Inherited as Protected Member Can Be Accessed Inside Class Only
            internalField = 40;
            internalProtectedField = 50; // Inherited as internal Member Can Be Accessed Inside assembly Only
            publicField = 60;
        }
        public void TestWithOutInheritance()
        {
            //TypeA typeA = new TypeA();
            //typeA.privateField = 10; // Invalid [Private]
            //typeA.privateProtectedField = 20; // Invalid [private Protected ] Without Inheritance [private]
            //typeA.protectedField = 30;// Invalid [ Protected ] Without Inheritance [private]
            //typeA.internalField = 40;// Valid 
            //typeA.internalProtectedField = 50; // Valid [ Internal Protected ] Without Inheritance [Internal]
            //typeA.publicField = 60; // Valid 
        }
    }
}
