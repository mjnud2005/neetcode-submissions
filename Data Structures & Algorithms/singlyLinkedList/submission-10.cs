public class Node {

    int value;

    Node next = null;

    public Node(int val = 0) {

        this.value = val;

    }

    public Node getNext() {

        return this.next;

    }

    public void setNext(Node n) {

        this.next = n;

    }

    public int getValue() {

        return this.value;

    }

    public void setValue(int val) {

        this.value = val;

    }

}

public class LinkedList {

    Node head = null;

    public LinkedList() {

    }

    public int Get(int index) {

        Node ptr = this.head;
        int i = 0;
        // Console.WriteLine("get");
        while (ptr != null) {

            if (i == index) {
                return ptr.getValue();
            }

            ptr = ptr.getNext();
            i++;

        }

        return -1;

    }

    public void InsertHead(int val) {

        Node newGuy = new Node(val);

        newGuy.setNext(this.head);
        this.head = newGuy;

    }

    public void InsertTail(int val) {

        Node ptr = this.head;
        // Console.WriteLine("insert tail");
        if (ptr != null) {
            while (ptr.getNext() != null) {

                ptr = ptr.getNext();

            }
        }

        Node newGuy = new Node(val);

        if (ptr != null) {
            ptr.setNext(newGuy);
        } else {
            this.head = newGuy;
        }

    }

    public bool Remove(int index) {

        int i = 0;
        Node ptr = head;
        Node prev = null;
        // Console.WriteLine("remove");
        while (ptr != null) {

            if (i == index) {
                if (prev == null) {

                    this.head = ptr.getNext();

                } else {
                    prev.setNext(ptr.getNext());
                }

                ptr.setNext(null);
                return true;

            }

            prev = ptr;
            ptr = ptr.getNext();
            i++;

        }

        return false;

    }

    public List<int> GetValues() {

        // Console.WriteLine("getvalues");
        List<int> lis = new List<int>();
        Node ptr = this.head;
        while (ptr != null) {

            lis.Add(ptr.getValue());
            ptr = ptr.getNext();

        }

        return lis;

    }
}