namespace OverloadsDefaultValues
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public Person(string name, int age , string sex)
        {
            Name = name;
            Age = age;
            Sex = sex;
        }
        public void PrintInfo(string extraInfo = "Hei og velkommen ")
        {
            Console.WriteLine(extraInfo + Name + $" {Sex}");
        }
    }
}
