public class Solution {
    public int CalPoints(string[] operations) {
        
        List<int> result = new List<int>();
        for(int i = 0; i < operations.Length; i++)
        {
            if(operations[i] == "+")
            {
                result.Add(result[result.Count - 1] + result[result.Count - 2]);
            }
            else if(operations[i] == "C")
            {
                result.RemoveAt(result.Count - 1);
            }
            else if(operations[i] == "D")
            {
                result.Add(result[result.Count - 1]*2);
            } 
            else{
                result.Add(int.Parse(operations[i]));
            }
        }

        var final = 0;
        foreach(var number in result)
        {
            final += number;
        }

        return final;
      
    }
}