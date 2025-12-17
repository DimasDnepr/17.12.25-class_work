namespace _17._12._25_class_work
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int index = 5;
            Student student = new Student();
            
            Console.Write("Enter name student: ");
            student.Name = Console.ReadLine();

            Console.Write("Enter Group: ");
            student.Group = Console.ReadLine();

            Console.WriteLine("Enter 5 grades:");
            for(int i = 0; i < index; i++) 
            {
                Console.Write($"Grede {i + 1}: ");
                   student[i] = int.Parse(Console.ReadLine());
                
            } 
             
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Group: {student.Group}");
            Console.WriteLine("Grades: ");
            for(int i = 0; i < index; i++)
            {
                Console.Write(student[i] + " ");
            }

        }
    }
}
