public class Solution {
	public int[] ArrayChange(int[] nums, int[][] operations) {
		// Create a dictionary mapping each value in nums to the index at which it is found.
		Dictionary<int, int> map = new();

		for (int i = 0; i < nums.Length; i++) {
			map.Add(nums[i], i);
		}

		// Apply all operations.
		for (int i = 0; i < operations.Length; i++) {
			ApplyOperation(ref map, ref operations, i);
		}

		// Iterate through map and update nums.
		foreach (int key in map.Keys) {
			int index = map[key];
			nums[index] = key;
		}

		return nums;
	}

	private void ApplyOperation(ref Dictionary<int, int> map, ref int[][] operations, int index) {
		int oldKey = operations[index][0];
		int newKey = operations[index][1];

		// Add in the new key, with the index value of the old key.
		map.Add(newKey, map[oldKey]);

		// Remove the old key.
		map.Remove(oldKey);
	}
}