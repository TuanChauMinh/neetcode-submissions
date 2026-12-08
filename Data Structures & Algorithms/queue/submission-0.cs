public class ListNode
{
    public int Value;
    public ListNode Next;
    public ListNode Prev;

    public ListNode(int value)
    {
        this.Value = value;
    }
}

public class Deque
{
    private ListNode Left;  // front: front -> [1,2,3]
    private ListNode Right; // back:  [1,2,3] <- back

    public Deque()
    {
    }

    public bool isEmpty()
    {
        return this.Left == null;
    }

    public void append(int value)
    {
        var node = new ListNode(value);
        if (this.Right == null)
        {
            this.Left = node;
            this.Right = node;
            return;
        }

        node.Prev = this.Right;
        this.Right.Next = node;
        this.Right = node;
    }

    public void appendleft(int value)
    {
        var node = new ListNode(value);
        if (this.Left == null)
        {
            this.Left = node;
            this.Right = node;
            return;
        }

        node.Next = this.Left;
        this.Left.Prev = node;
        this.Left = node;
    }

    public int pop()
    {
        if (this.Right == null)
        {
            return -1;
        }

        int val = this.Right.Value;
        this.Right = this.Right.Prev;
        if (this.Right == null)
        {
            this.Left = null;
        }
        else
        {
            this.Right.Next = null;
        }

        return val;
    }

    public int popleft()
    {
        if (this.Left == null)
        {
            return -1;
        }

        int val = this.Left.Value;
        this.Left = this.Left.Next;
        if (this.Left == null)
        {
            this.Right = null;
        }
        else
        {
            this.Left.Prev = null;
        }

        return val;
    }
}