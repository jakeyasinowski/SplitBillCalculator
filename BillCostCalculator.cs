using System;
using System.IO;

class billCostCalculator
{
    static void Main()
    {
        // Get bill amount
        Console.Write("Enter the bill amount: ");
        decimal billAmount = decimal.Parse(Console.ReadLine());

        // Get tip percentage
        Console.Write("Enter the tip percentage: ");
        decimal tipPercentage = decimal.Parse(Console.ReadLine());

        // Calculate tip and total
        decimal tipAmount = billAmount * tipPercentage / 100;
        decimal totalAmount = billAmount + tipAmount;

        Console.WriteLine($"You should leave a tip of {tipAmount:C}");
        Console.WriteLine($"Total amount to pay: {totalAmount:C}");

            Console.Write("Enter the number of people: ");
            int numPeople = int.Parse(Console.ReadLine());
            decimal sharePerPerson = totalAmount / numPeople;
            Console.WriteLine($"Each person's share is ${sharePerPerson}");

            // Get names of each person
            string[] names = new string[numPeople];
            for (int i = 0; i < numPeople; i++)
            {
                Console.Write($"Enter name of person {i + 1}: ");
                names[i] = Console.ReadLine();
            }

            // Path to Documents folder
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            // Create files
            foreach (string name in names)
            {
            string filename = Path.Combine(documentsPath, $"{name}.txt");
            using (StreamWriter writer = new StreamWriter(filename))
                {
                    writer.WriteLine(name);
                    writer.WriteLine($"Total: ${totalAmount}");
                    writer.WriteLine($"Split into {numPeople} persons: ${sharePerPerson}");
                }

                Console.WriteLine($"Invoice created for {name}: {filename}");
            }
    }
}


