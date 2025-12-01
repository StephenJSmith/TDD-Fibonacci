namespace TDD_Fibonacci;

public class Fibonacci
{
  public long Calculate(int position) {
    if (position <= 0) return 0;
    if (position == 1) return 1;

    long a = 0;
    long b = 1;
    
    for(var i = 2; i <= position; i++) {
      var c = a + b;
      a = b;
      b = c;
    }

    return b;
  }

  public long CalculateWithList(int position) {
    if (position <= 0) return 0;

    var sequence = new List<long>{1, 1};

    for (var i = 2; i <= position; i++) {
      sequence.Add(sequence[i - 1] + sequence[i - 2]);
    }

    var index = position - 1;
    
    return  sequence[index];
  }

  public long CalculateRecursively(int position) {
    if (position <= 0) return 0;
    if (position == 1) return 1;
    if (position == 2) return 1;

    return CalculateRecursively(position - 1) + CalculateRecursively(position - 2);
  }


}
