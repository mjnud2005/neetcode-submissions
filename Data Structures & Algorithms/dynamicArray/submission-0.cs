public class DynamicArray {
    
    int[] arr;
    int capacity;
    int length = 0;

    public DynamicArray(int capacity) {

        this.arr = new int[capacity];
        this.capacity = capacity;

    }

    public int Get(int i) {

        return arr[i];

    }

    public void Set(int i, int n) {

        if (arr != null) {

            arr[i] = n;

        }

    }

    public void PushBack(int n) {

        if (this.length + 1 > this.capacity) {

            this.Resize();

        }

        this.arr[this.length++] = n;

    }

    public int PopBack() {

        return this.arr[--this.length];

    }

    private void Resize() {

        int newCapacity = this.capacity * 2;
        int[] newArr = new int[newCapacity];
        for (int i = 0; i < this.capacity; i++) {

            newArr[i] = this.arr[i];

        }

        this.arr = newArr;
        this.capacity = newCapacity;
        // should remove reference to original arr which essentially removes it.

    }

    public int GetSize() {

        return this.length;

    }

    public int GetCapacity() {

        return this.capacity;

    }
}
