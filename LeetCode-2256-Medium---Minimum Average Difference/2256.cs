public class Solution {
	public int MinimumAverageDifference(int[] nums) {
		int n = nums.Length;

		// Build prefix array.
		long[] pfa = new long[n];

		long sum = 0;
		for (int i = 0; i < n; i++) {
			// Update sum.
			sum += nums[i];

			// Store current sum.
			pfa[i] = sum;
		}

		// Calculate minimum average difference.
		long minDifference = long.MaxValue;
		int indexWithMinDifference = 0;

		for (int i = 0; i < n; i++) {
			// Calculate averages of first and second halves.
			long firstAvg = pfa[i] / (i + 1);
			long secondAvg = 0;
			
			// Make sure to only calculate second half average if i is not at the last element, to prevent going OOB.
			if (i < n - 1) {
				secondAvg = (pfa[n-1] - pfa[i]) / (n - (i + 1));
			}

			// Take the absolute difference.
			long diff = Math.Abs(firstAvg - secondAvg);

			// // DEBUG
			// Console.WriteLine($"Index {i}:\t\t |{firstAvg} - {secondAvg}| = {diff}");

			// Update minimum if necessary.
			if (diff < minDifference) {
				// // DEBUG
				// Console.WriteLine($"\tIndex {i}: {diff} is smaller than {minDifference}. Old index was {indexWithMinDifference}.");

				minDifference = diff;
				indexWithMinDifference = i;
			}
		}

		// // DEBUG
		// Console.WriteLine($"FINAL RESULT: Index {indexWithMinDifference} had min diff of {minDifference}.");
		return indexWithMinDifference;
	}
}