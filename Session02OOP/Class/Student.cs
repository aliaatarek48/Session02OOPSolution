namespace Session02OOP.Class
{
    class Student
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
        public string Major { get; set; } = default!;

        #endregion

        #region Constructors 
        /* If There is no User defined Constructor 
         * Compiler Will Generate Empty Parameterless constructor (Default Constructor ) 
         * If You defined a User defined Constructor
         * Compiler Will No Longer Generate Empty Parameterless constructor.
        */
        public Student()
        {

        }
        // Constructor Overloading 
        public Student(int id, string name, int age, string major)
        {
            Id = id;
            Name = name;
            Age = age;
            Console.WriteLine("Hello From Person");
            Major = major;
        }
        // Constructor Chaining 
        public Student(int id, string name, int age) : this(id, name, age, "CS")
        {

        }
        #endregion

        #region Methods
        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }
        // Can Be Computed Property 
        //public int BirthYear => DateTime.Now.Year - Age;

        public override string ToString()
        {
            return $"Id = {Id} : Name = {Name} : Age = {Age} : Birth Year =  {GetBirthYear()} : Major = {Major}";
        }
        #endregion
    }
}
