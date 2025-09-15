using System.Linq;
namespace bucles_Linq;

public class Linq_x
{
    public static void SelectLinq()
    {
        // OPERADOR SELECT DE LINQ
        // Proyectar datos en una forma o seleccionar propiedades especficas de los objs dentro de una coleccion
        
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squaredNumbers = from number in numbers 
            select number * 2;

        foreach (var num in squaredNumbers)
        {
            Console.WriteLine(num);
        }

        Console.WriteLine("------------");
    }


    
    // Operador Order By:
    public static void OrderByLinq()
    {
        List<string> names = new List<string> { "Carlos", "Maria", "Xavier", "Luis", "Ana" };
        
        // Usar LINQ para ordenar la lista alfabéticamente:
        var orderedNames = from name in names
            orderby name
            select name;

        foreach (var name in orderedNames)
        {
            Console.WriteLine(name);        // Salida: Ana, Carlos, Luis, Maria, Xavier
        }
        
        Console.WriteLine("------------");
    }



    public static void GroupByLinq()
    {
        // Operador Group By:
        List<string> words = new List<string> { "car", "apple", "banana", "bike", "cat" };
    
        //Usar Linq para agrupar las palabras por su primera letra:
        var groupedWords = from word in words
            group word by word[0]
            into wordGroup
            select wordGroup;
        
        foreach (var group in groupedWords )
        {
            Console.WriteLine($"Palabras que comienzan con: '{group.Key}' : ");
            foreach (var word in group)
            {
                Console.WriteLine(word);
            }
        }
        
        Console.WriteLine("------------");
        
    }



}