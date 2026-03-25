namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter number of students:");
            int size = int.Parse(Console.ReadLine());

            string[] names = new string[size];
            int[] grades = new int[size];

            // 1️ Input Students
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter name of student {i + 1}:");
                names[i] = Console.ReadLine();

                Console.WriteLine($"Enter grade of student {i + 1} (0-100):");
                grades[i] = int.Parse(Console.ReadLine());
            }

            int choice;

            // 4️ Menu System
            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Show average grade");
                Console.WriteLine("3. Show highest grade");
                Console.WriteLine("4. Show failed students");
                Console.WriteLine("5. Exit");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        // 3️ Display using foreach
                        Console.WriteLine("\nStudents Data:");
                        int index = 0;
                        foreach (var name in names)
                        {
                            int grade = grades[index];
                            string classification = "";

                            // 2️ Grade Classification
                            if (grade >= 90)
                                classification = "Excellent";
                            else if (grade >= 75)
                                classification = "Very Good";
                            else if (grade >= 60)
                                classification = "Good";
                            else if (grade >= 50)
                                classification = "Pass";
                            else
                                classification = "Fail";

                            Console.WriteLine($"Name: {name}, Grade: {grade}, Level: {classification}");
                            index++;
                        }
                        break;

                    case 2:
                        // 5️ Average using while
                        int i = 0;
                        int sum = 0;

                        while (i < grades.Length)
                        {
                            sum += grades[i];
                            i++;
                        }

                        double avg = (double)sum / grades.Length;
                        Console.WriteLine($"Average Grade = {avg}");
                        break;

                    case 3:
                        // 5️ Highest using while
                        int j = 0;
                        int max = grades[0];

                        while (j < grades.Length)
                        {
                            if (grades[j] > max)
                                max = grades[j];
                            j++;
                        }

                        Console.WriteLine($"Highest Grade = {max}");
                        break;

                    case 4:
                        // 6️ Failed Students
                        Console.WriteLine("\nFailed Students:");
                        for (int k = 0; k < grades.Length; k++)
                        {
                            if (grades[k] < 50)
                            {
                                Console.WriteLine($"Name: {names[k]}, Grade: {grades[k]}");
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 5);
        }
    }
}
