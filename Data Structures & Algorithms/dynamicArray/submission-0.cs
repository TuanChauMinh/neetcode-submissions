public class DynamicArray {
    int[] arr;
    int count;
    int capacity;
    public DynamicArray(int capacity) {
        arr = new int[capacity];
        count = 0;
        this.capacity = capacity;
    }

    public int Get(int i) {
        if (i < arr.Length)
        {
            return arr[i];
        }
        return 0;
    }

    public void Set(int i, int n) {
        arr[i] = n;
    }

    public void PushBack(int n) {
        if(count == capacity)
        {
            this.Resize();
        }

        arr[count] = n;
        count++;
    }

    public int PopBack() {
        count--;
        return arr[count];
    }

    private void Resize() {
        capacity *= 2;
        int[] newArr = new int[capacity];
        for (int i = 0; i < count; i++) {
            newArr[i] = arr[i];
        }
        arr = newArr;
    }

    public int GetSize() {
        return count;
    }

    public int GetCapacity() {
        return capacity;
    }
}