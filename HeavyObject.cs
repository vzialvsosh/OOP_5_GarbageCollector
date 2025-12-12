using System.Diagnostics;

public class HeavyObject
{
  public int[,] Data;

  private static Stopwatch? _sw;
  public static int Cnt = 0;
  private static int _w = 1000, _h = 1000;

  public HeavyObject()
  {
    Data = new int[_w, _h];
    if (_sw != null)
    {
      _sw.Stop();
      Console.WriteLine($"Collecting finished: {Cnt} heavy objects, {_sw.Elapsed.TotalSeconds:F6} sec\n");
      _sw = null;
    }
    Cnt++;
  }

  ~HeavyObject()
  {
    if (_sw == null)
    {
      Console.WriteLine($"Collecting started: {Cnt} heavy objects");
      Console.WriteLine($"One object uses: {_w * _h * 4} bytes");
      Console.WriteLine($"All objects use: {(long)_w * _h * 4 * Cnt} bytes");
      _sw = Stopwatch.StartNew();
    }
    Cnt--;
  }
}