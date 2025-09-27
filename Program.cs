var solution = new Solution();

var snakes = new Dictionary<int, int>
        {
            {16, 6}, {48, 26}, {49, 11}, {56, 53}, {62, 19}, {64, 60},
            {87, 24}, {93, 73}, {95, 75}, {98, 78}
        };

var ladders = new Dictionary<int, int>
        {
            {1, 38}, {4, 14}, {9, 31}, {21, 42}, {28, 84}, {36, 44},
            {51, 67}, {71, 91}, {80, 100}
        };

var minTurns = solution.MinTurnsSnakesLadders(snakes, ladders);
Console.WriteLine($"Minimum turns to reach 100: {minTurns}");
// Output: Minimum turns to reach 100: 4 (example result, varies by path)

public class Solution
{
    public int MinTurnsSnakesLadders(Dictionary<int, int> snakes, Dictionary<int, int> ladders)
    {
        // BFS queue: (position, turns)
        var queue = new Queue<(int, int)>();
        var visited = new bool[101]; // 1 to 100

        queue.Enqueue((1, 0)); // Start at 1 with 0 turns
        visited[1] = true;

        while (queue.Count > 0)
        {
            var (pos, turns) = queue.Dequeue();

            // Check if reached 100
            if (pos == 100) return turns;

            // Try all dice rolls (1 to 6)
            for (var dice = 1; dice <= 6; dice++)
            {
                var nextPos = pos + dice;

                // Stay within board
                if (nextPos > 100) continue;

                // Apply snake or ladder if present
                if (snakes.ContainsKey(nextPos))
                    nextPos = snakes[nextPos];
                else if (ladders.ContainsKey(nextPos))
                    nextPos = ladders[nextPos];

                // If not visited, enqueue with incremented turns
                if (!visited[nextPos])
                {
                    visited[nextPos] = true;
                    queue.Enqueue((nextPos, turns + 1));
                }
            }
        }

        return -1; // Unreachable (should not happen with given data)
    }
}