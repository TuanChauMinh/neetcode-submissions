public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {

        int count = 0;
        int peak = 0;
        foreach ( var i in nums)
        {
            if(i == 1)
            {count++;}
            else{
                count = 0;
            }

            if(count > peak)
            {
                peak = count;
            }
        }
        return peak;
    }
}