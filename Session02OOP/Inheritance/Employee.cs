namespace Session02OOP.Inheritance
{
    internal class Employee : Person
    {
        public decimal Salary { get; set; }

        public Employee(int id, string name, int age, decimal salary) : base(id, name, age)
        {
            Salary = salary;
        }

        #region Methods
        public override string ToString()
        {
            return $"Id = {Id} : Name = {Name} : Age = {Age} : Birth Year =  {GetBirthYear()} : Salary = {Salary}";
        }
        #endregion
    }
}
