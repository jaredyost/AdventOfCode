namespace AdventOfCode.Solvers.Y2026
{
    public class Day01 : BaseDay2026
    {
        protected override int Day => 1;

        public override ValueTask<string> SolvePart1(string[] aInput)
        {
            int[] ordered = GetOrderedIds(aInput);
            int multiplied = ordered[0] * ordered[1] * ordered[2];
            return new(multiplied.ToString());
        }

        public override ValueTask<string> SolvePart2(string[] aInput)
        {
            int[] reversed = [.. GetOrderedIds(aInput).Reverse()];
            int multiplied = reversed[0] * reversed[1] * reversed[2];
            return new(multiplied.ToString());
        }

        private static int[] GetOrderedIds(string[] aIds)
        {
            Dictionary<string, int> ids = [];
            foreach (string id in aIds)
            {
                if (ids.TryGetValue(id, out int _))
                {
                    ids[id]++;
                }
                else
                {
                    ids.Add(id, 1);
                }
            }

            return [.. ids.OrderByDescending(x => x.Value).Select(x => int.Parse(x.Key))];
        }
    }
}
