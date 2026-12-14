namespace NagyHőingadozásúNapokSzáma;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine().AsSpan());
        int db = new int();
        for (int i = 0; i < n; i++)
        {
            ReadOnlySpan<char> sor = Console.ReadLine().AsSpan().Trim();
            
            int whitespace = sor.IndexOf(' ');
            
            int min =  int.Parse(sor.Slice(0, whitespace));
            int max =  int.Parse(sor.Slice(whitespace+1).TrimStart());

            if (max - min >= 10)
            {
                db++;
            }
        }
        Console.WriteLine(db);
    }
}