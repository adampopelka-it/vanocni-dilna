using System.Text;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        List<string> darky = new List<string>();
        int pocetDarku = 0;
        bool tmp = false;
        string inputDarek = " ";
        
        while (!tmp)
        {
            Console.Write("Co má Ježíšek nadělit? ");
            inputDarek = Console.ReadLine();
            if (inputDarek.Length > 0)
            {
                darky.Add(inputDarek);
                pocetDarku++;
            }
            else
            {
                tmp = true;
            }
        }
        
        for (int i = 1; i <= darky.Count; i++)
        {
            Console.WriteLine(i + " " + darky[i - 1]);
        }
        Console.WriteLine("Pocet dárků:" + pocetDarku);
        Console.ReadLine();
    }
}