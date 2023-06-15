using System;

namespace portalBan
{
public unsafe ref struct Tree_List_Movement
{

    public override int GetHashCode() =>
        0;
    /*public List_Tree_List_Movement* next;
    public List_Movement val;
    
    public Tree_List_Movement(List_Tree_List_Movement* next, ref List_Movement val)
    {
        this.next = next;
        this.val = val;
    }
    public Tree_List_Movement(List_Tree_List_Movement* next, List_Movement val)
    {
        this.next = next;
        this.val = val;
    }
    public Tree_List_Movement(ref List_Movement val)
    {
        this.val = val;
        this.next = null;
    }
    public Tree_List_Movement(List_Movement val)
    {
        this.val = val;
        this.next = null;
    }

    public Tree_List_Movement SetTo(Tree_List_Movement other)
    {
        this.next = other.next;
        this.val = other.val;
        
        return this;
    }

    public override bool Equals(object obj)
    {
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(next->GetHashCode(), val.GetHashCode());
    }

    public void Dispose()
    {
        if (next is not null)
        {
            next->Dispose();
            next = null;
        }
    }

    private List_Tree_List_Movement* Prepend(List_Tree_List_Movement* node)
    {
        if (node is null)
            fixed (List_Tree_List_Movement* This = &this)
                return This;

        var extremity = node;
        while (extremity->next is not null)
            extremity = extremity->next;

        fixed (List_Tree_List_Movement* This = &this)
            extremity->next = This;

        return node;
    }

    public List_Tree_List_Movement* Append(List_Tree_List_Movement* node)
    {
        Last()->next = node; // allow consumer to provide this

        fixed (List_Tree_List_Movement* This = &this)
            return This;
    }

    public List_Tree_List_Movement* InsertAt(List_Tree_List_Movement* node, int index)
    {
        if (index == 0)
            return Prepend(node);

        var cut = GetAt(index - 1); 
        if (cut is not null)
        {
            node->next = cut->next;
            cut->next = node;
        }

        fixed (List_Tree_List_Movement* This = &this)
            return This;
    }

    public List_Tree_List_Movement* GetAt(int index)
    {
        if (index == 0)
            fixed (List_Tree_List_Movement* This = &this)
                return This;

        var ptr = next;
        for (int i = 1; i < index; i++)
        {
            ptr = ptr->next;

            if (ptr is null)
                return null;
        }

        return ptr;
    }
    public List_Tree_List_Movement* GetAtFromEnd(int index)
    {
        if (index == 0)
            fixed (List_Tree_List_Movement* This = &this)
                return This;

        int len = Count();

        var ptr = next;
        for (int i = 1; i < len-index-1; i++)
        {
            ptr = ptr->next;

            if (ptr is null)
                return default;
        }

        return ptr;
    }

    public List_Tree_List_Movement* Slice(int start, int end)
    {
        var v = Skip(start);
        if (v is null)
            return null;

        return v->Take(end - start);
    }
    public List_Tree_List_Movement* Slice(Range range)
    {
        if (range.Start.IsFromEnd || range.End.IsFromEnd)
        {
            int len = Count();
            return Slice(
                range.Start.IsFromEnd? 
                    (len - range.Start.Value) : 
                    range.Start.Value, 
                range.End.IsFromEnd? 
                    (len - range.End.Value) : 
                    range.End.Value);
        }

        return Slice(range.Start.Value, range.End.Value);
    }

    public List_Tree_List_Movement* Take(int amount)
    {
        if (amount == 0) 
            return null;
        
        fixed (List_Tree_List_Movement* This = &this)
        {
            var ptr = This;
            for (int i = 0; i < amount-1 && ptr->next is not null; i++)
                ptr = ptr->next;

            ptr->next = null;
    
            return This;
        }
    }

    public List_Tree_List_Movement* Skip(int amount)
    {
        if (amount < 0) 
            throw new ArgumentOutOfRangeException("amount was negative");

        if (amount == 0) 
            fixed (List_Tree_List_Movement* This = &this)
            return This;

        var v = GetAt(amount-1); // allow consumer to provide this
        if (v is null)
            return null;

        return v->next;
    }

    public List_Tree_List_Movement* CutAt(int index)
    {
        if (index == 0)
            return null;

        var ptr = GetAt(index - 1)!;
        var second = ptr->next; // null
        ptr->next = null;
        return second;
    }
    
    public List_Tree_List_Movement* Concat(List_Tree_List_Movement* other)
    {
        Last()->next = other;

        fixed (List_Tree_List_Movement* This = &this)
            return This;
    }
    public static List_Tree_List_Movement* Concat(List_Tree_List_Movement* a, List_Tree_List_Movement* b)
    {
        if (a is null)
            return b;

        var ptr = a; 
        while (ptr->next is not null)
            ptr = ptr->next;

        ptr->next = b;

        return a;
    }
    public static List_Tree_List_Movement* SmartConcat(List_Tree_List_Movement* a, List_Tree_List_Movement* b)
    {
        if (a is null)
            return b;
        if (b is null)
            return a;
        var ptr = a;
        var otherptr = b;
        while (ptr->next is not null && otherptr->next is not null)
        {
            ptr = ptr->next;
            otherptr = otherptr->next;
        }

        if (ptr->next is null)
        {
            ptr->next = b;
            return a;
        }
        otherptr->next = a;
        return b;
    }

    public readonly bool Contains(List_Movement value)
    {
        if (value == val)
            return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (value == ptr->val)
                return true;

        return false;
    }

    public List_Tree_List_Movement* Reverse()
    {
        List_Tree_List_Movement* prevptr = next, Next = next->next;
        fixed (List_Tree_List_Movement* This = &this)
            prevptr->next = This;
        next = null;

        for (var ptr = Next; ptr is not null; ptr = Next)
        {
            Next = ptr->next;
            ptr->next = prevptr;
            prevptr = ptr;
        }

        return prevptr!;  
    }

    public readonly int Count()
    {
        int sum = 1;

        for (var ptr = next; ptr is not null; ptr = ptr->next)
            sum ++;

        return sum;
    }

    

    public List_Tree_List_Movement* Last()
    {
        if (next is null)
            fixed (List_Tree_List_Movement* This = &this)
                return This;
            
        var ptr = next; 
        while (ptr->next is not null)
            ptr = ptr->next;

        return ptr;
    }*/
}
}