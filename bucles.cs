namespace bucles_Linq;

public class bucles
{
    public static void Run()
    {
        Arrays();
        Lists();
        ForeachsList();
        ForeachArray();
        While_x();
        DoWhile();
    }
    
    public static void Arrays()
    {
        // Array
        Console.WriteLine("for con Array");
        int [] numbers ={10,20,30};
        for (int i=0; i<numbers.Length; i++)
        {
            Console.WriteLine($"Number at index {i}: {numbers[i]}");
        }
        
        Console.WriteLine("----------");
    }


    public static void Lists()
    {
        // List
        Console.WriteLine("for con List");
        List<string> names = new List<string> {"Diego", "Alex", "Maria"};
        for(int i=0; i<names.Count; i++){
            Console.WriteLine($"Name at index {i}: {names[i]}");
        }
        
        Console.WriteLine("----------");
    }



    public static void ForeachsList()
    {
        List<string> names = new List<string> {"Diego", "Alex", "Maria"};
        // Uso de foreach
        // Names: List
        Console.WriteLine("foreach con List");
        foreach(string name in names){
            Console.WriteLine($"Name: {name}");
        }
        
        Console.WriteLine("----------");
    }

    public static void ForeachArray()
    {
        int [] numbers ={10,20,30};
        // Numbers: Array
        Console.WriteLine("foreach con Array");
        foreach(int number in numbers){
            Console.WriteLine($"Number: {number}");
        }
        Console.WriteLine("----------");
    }



    public static void While_x()
    {
        // WHILE:

        Console.WriteLine("While:");
        int counter = 1;
        
        while(counter <= 5){
            Console.WriteLine($"Counter: {counter}");
            counter ++;
        }
        Console.WriteLine("----------");
    }


    public static void DoWhile()
    {
        // DO WHILE:
    
        Console.WriteLine("DO WHILE:");
        
        string userInput;
        do
        {
            Console.WriteLine("Deseas continuar? (s/n): ");
            userInput = Console.ReadLine();
        } while(userInput.ToLower() == "s");

        Console.WriteLine("----------");
    }
}