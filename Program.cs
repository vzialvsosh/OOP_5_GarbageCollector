using System.Diagnostics;

public static class Program
{
  static void Main()
  {
    // List<HeavyObject> heavyObjects = new();
    Stopwatch sw = Stopwatch.StartNew();
    for (int i = 0; i < 5000; ++i)
    {
      HeavyObject heavyObject = new();
      // heavyObjects.Add(heavyObject);
    }
    sw.Stop();
    Console.WriteLine($"Total time: {sw.Elapsed.TotalSeconds:F6} sec");
  }
}
