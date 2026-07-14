using System.Linq;
class AreTheySame
{
  public static bool comp(int[] a, int[] b)
  {
    if (a == null || b == null) return false;
    if (a.Length != b.Length) return false;

    int[] squaredA = a.Select(x => x * x).OrderBy(x => x).ToArray();
    int[] sortedB = b.OrderBy(x => x).ToArray();
    
    return squaredA.SequenceEqual(sortedB);
  }
}
