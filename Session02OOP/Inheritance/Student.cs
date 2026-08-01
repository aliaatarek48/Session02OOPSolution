namespace Session02OOP.Inheritance
{
    internal class Student : Person
    {
        public string Major { get; set; } = default!;

        public Student(int id, string name, int age, string major) : base(id, name, age)
        {
            Major = major;
        }

        #region Methods
        public override string ToString()
        {
            return $"Id = {Id} : Name = {Name} : Age = {Age} : Birth Year =  {GetBirthYear()}";
        }
        #endregion

    }
}
