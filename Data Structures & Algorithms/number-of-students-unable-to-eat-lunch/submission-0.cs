public class Solution {
    public int CountStudents(int[] students, int[] sandwiches) {
       int n = students.Length;
       Queue<int> q = new Queue<int>();
       foreach(int student in students)
       {
        q.Enqueue(student);
       }

       int result = n;
       foreach(int sandwich in sandwiches)
       {
            int count = 0;
            while(count < n && q.Peek() != sandwich)
            {
                q.Enqueue(q.Dequeue());
                count++;
            } 
            if(q.Peek() == sandwich)
            {
                q.Dequeue();
                result--;
            } else {
                break;
            }

       }

       return result;
    }
}