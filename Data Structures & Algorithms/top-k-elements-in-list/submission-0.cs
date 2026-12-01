public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> count = new Dictionary<int, int>();
        foreach(int num in nums)
        {
            if(!count.ContainsKey(num))
            {
              count.Add(num, 1);
            } else
            {
                count[num] += 1;
            }
        }

        return count.OrderByDescending(vl => vl.Value)
                    .Take(k)
                    .Select(vl => vl.Key)
                    .ToArray();


    }
}
