public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int k = arr[arr.Length-1] ;
        arr[arr.Length-1] = -1;
        for(int i = arr.Length-2; i >= 0;i--)
        {
            int currentValue = arr[i];
            arr[i] = k;
            if(k < currentValue)
            {
                k = currentValue;
            }
              
        }
        
        return arr;
        
    }
}