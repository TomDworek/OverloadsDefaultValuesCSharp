
namespace OverloadsDefaultValues
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var person1 = new Person("Alpha", 30);
            var person2 = new Person("Bravo", 25, "M");
            
            person1.PrintInfo();
            person2.PrintInfo();
        }
    }
}