public static class DiceSimulator
{
    // Simulates rolling two 6-sided dice 'rolls' times.
    // Returns an array of length 11 where index 0 = sum 2, ... index 10 = sum 12.
    public static int[] Simulate(int rolls)
    {
        var counts = new int[11]; // sums 2..12
        var rng = Random.Shared;

        for (int i = 0; i < rolls; i++)
        {
            int d1 = rng.Next(1, 7); // 1..6
            int d2 = rng.Next(1, 7); // 1..6
            int sum = d1 + d2;
            counts[sum - 2]++;
        }

        return counts;
    }
}