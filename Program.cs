using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        string s1 = "abcd";
        string s2 = "abcde";
        Console.WriteLine(stringCompare(s1, s2));

        s1 = "tent";
        s2 = "nxett";
        Console.WriteLine(stringCompare(s1, s2));

    }

    public static char stringCompare(string s1, string s2)
    {
        Dictionary<char, int> compare = new Dictionary<char, int>();
        foreach (char c in s1)
        {
            if (compare.ContainsKey(c))
            {
                compare[c]++;
            }
            else
            {
                compare.Add(c, 1);
            }
        }
        foreach (char c in s2)
        {
            if (compare.ContainsKey(c))
            {
                compare[c]--;

            }
            else
            {
                return c;
            }
        }
        return '*';
    }
}
