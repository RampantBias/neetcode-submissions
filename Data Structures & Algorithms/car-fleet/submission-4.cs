public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        Array.Sort(position, speed);

        // time
        Stack<double> fleetTimes = new();

        for (int i = position.Length - 1; i >= 0; i--) {
            double targetTime = (double)(target - position[i]) / speed[i];

            // collapses into another fleet
            if (fleetTimes.Count == 0 || fleetTimes.Peek() < targetTime) {
                fleetTimes.Push(targetTime);
            }
        }
        return fleetTimes.Count;
    }
}