public class ParameterDemo
{
    // 1. Increase() using ref keyword
    public void Increase(ref int number)
    {
        number += 10;
    }

    // 2. GetFullName() using out keyword
    public void GetFullName(out string fullname)
    {
        fullname = "Your Full Name"; // Replace with your name if you want
    }

    // 3. SumAll() using params keyword
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}
