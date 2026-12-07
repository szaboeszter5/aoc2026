using System.ComponentModel.Design;

public class Program
{
    private static void Main(string[] args)
    {
        string[] lines = File.ReadAllLines("input.txt");

        Dictionary<int, int> ids_counts = lines
        .Select(int.Parse)
        .GroupBy(n => n)
        .ToDictionary(n => n.Key, n => n.Count());

        System.Console.WriteLine(
            "Part 1: "+Part1(ids_counts)+"\n"+
            "Part 2: "+Part2(ids_counts));
    }

    static long Part1(Dictionary<int,int> ids_counts)
    {
        ids_counts = ids_counts
        .OrderByDescending(n => n.Value)
        .ToDictionary(n => n.Key, n => n.Value);
        
        return ids_counts.Keys.Take(3).Aggregate(1, (accu,key) => accu * key);
    }

    static long Part2(Dictionary<int,int> ids_counts)
    {        
        ids_counts = ids_counts
        .OrderBy(n => n.Value)
        .ToDictionary(n => n.Key, n => n.Value);

        return ids_counts.Keys.Take(3).Aggregate(1, (accu,key) => accu * key);
    }
}