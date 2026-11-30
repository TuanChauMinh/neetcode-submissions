public class MinStack {

    List<int> stack;

    public MinStack() {
        stack = new List<int>();
    }
    
    public void Push(int val) {
        stack.Add(val);
    }
    
    public void Pop() {
        if(stack.Count >0)
        {
            int ele = (int)stack[stack.Count - 1];
            stack.RemoveAt(stack.Count -1);
        }
    }
    
    public int Top() {
        if(stack.Count >0)
        {
            return (int)stack[stack.Count - 1];
            
        }
        return -1;
    }
    
    public int GetMin() {
        int min = stack.FirstOrDefault();
        foreach(var a in stack)
        {
            if(min > a)
            {
                min = a;
            }
        }

        return min;
    }
}
