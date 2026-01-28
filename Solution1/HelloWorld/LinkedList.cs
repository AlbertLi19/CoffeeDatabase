namespace HelloWorld;

public class LinkedList
{
    public LinkedListNode? Head { get; set; } = null;

    public bool Add(int val)
    {
        var newNode = new LinkedListNode(val, null);
        LinkedListNode? temp = Head;
        if (temp == null)
        {
            Head = newNode;
            return true;
        }
        else
        {
            while (temp != null)
            {
                if (temp.Val <= val)
                {
                    newNode.Next = temp.Next;
                    temp.Next = newNode;
                    return true;
                }

                temp = temp.Next;
            }

            return false;
        }

    }
}