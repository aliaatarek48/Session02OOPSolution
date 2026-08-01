namespace Session02OOP.Inheritance
{
    internal class Person
    {
        #region Attributes 
        private string name = default!;
        #endregion

        #region Properties
        public int Id { get; set; }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 5)
                {
                    Console.WriteLine("Invalid Name");
                    return;
                }
                name = value;
            }
        }
        public int Age { get; set; }

        #endregion

        #region Constructor 

        //  Compiler Will No Longer Generate Empty Parameterless constructor
        public Person(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        #endregion

        #region Methods 
        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }
        #endregion
    }
}
