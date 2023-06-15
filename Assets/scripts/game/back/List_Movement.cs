using System;

namespace portalBan
{
public unsafe ref struct List_Movement
{
    public List_Movement* next;
    public Movement val;
    
    public List_Movement(List_Movement* next, ref Movement val)
    {
        this.next = next;
        this.val = val;
    }
    public List_Movement(List_Movement* next, Movement val)
    {
        this.next = next;
        this.val = val;
    }
    public List_Movement(ref Movement val)
    {
        this.val = val;
        this.next = null;
    }
    public List_Movement(Movement val)
    {
        this.val = val;
        this.next = null;
    }

    public List_Movement SetTo(List_Movement other)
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
        return HashCode.Combine(next->GetHashCode(), val);
    }

    public void Dispose()
    {
        if (next is not null)
        {
            next->Dispose();
            next = null;
        }
    }

    private List_Movement* Prepend(List_Movement* node)
    {
        if (node is null)
            fixed (List_Movement* This = &this)
                return This;

        var extremity = node;
        while (extremity->next is not null)
            extremity = extremity->next;

        fixed (List_Movement* This = &this)
            extremity->next = This;

        return node;
    }

    public List_Movement* Append(List_Movement* node)
    {
        Last()->next = node; // allow consumer to provide this

        fixed (List_Movement* This = &this)
            return This;
    }

    public List_Movement* InsertAt(List_Movement* node, int index)
    {
        if (index == 0)
            return Prepend(node);

        var cut = GetAt(index - 1); 
        if (cut is not null)
        {
            node->next = cut->next;
            cut->next = node;
        }

        fixed (List_Movement* This = &this)
            return This;
    }

    public List_Movement* GetAt(int index)
    {
        if (index == 0)
            fixed (List_Movement* This = &this)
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
    public List_Movement* GetAtFromEnd(int index)
    {
        if (index == 0)
            fixed (List_Movement* This = &this)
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

    public List_Movement* Slice(int start, int end)
    {
        var v = Skip(start);
        if (v is null)
            return null;

        return v->Take(end - start);
    }
    public List_Movement* Slice(Range range)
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

    public List_Movement* Take(int amount)
    {
        if (amount == 0) 
            return null;
        
        fixed (List_Movement* This = &this)
        {
            var ptr = This;
            for (int i = 0; i < amount-1 && ptr->next is not null; i++)
                ptr = ptr->next;

            ptr->next = null;
    
            return This;
        }
    }

    public List_Movement* Skip(int amount)
    {
        if (amount < 0) 
            throw new ArgumentOutOfRangeException("amount was negative");

        if (amount == 0) 
            fixed (List_Movement* This = &this)
            return This;

        var v = GetAt(amount-1); // allow consumer to provide this
        if (v is null)
            return null;

        return v->next;
    }

    public List_Movement* CutAt(int index)
    {
        if (index == 0)
            return null;

        var ptr = GetAt(index - 1)!;
        var second = ptr->next; // null
        ptr->next = null;
        return second;
    }

    public List_Movement* Select(Func<Movement, Movement> f)
    {
        val = f(val);        
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            ptr->val = f(ptr->val);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Select<T>(Func<Movement, T, Movement> f, ref T parameter)
    {
        val = f(val, parameter);     
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            ptr->val = f(ptr->val, parameter);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Select(Func<Movement, int, Movement> f)
    {
        int i = 1;
        val = f(val, 0);
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            ptr->val = f(ptr->val, i ++);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Select<T>(Func<Movement, int, T, Movement> f, ref T parameter)
    {
        int i = 0;
        val = f(val, 0, parameter);
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            ptr->val = f(ptr->val, i ++, parameter);

        fixed (List_Movement* This = &this)
            return This;
    }
    
    public List_Movement* Concat(List_Movement* other)
    {
        Last()->next = other;

        fixed (List_Movement* This = &this)
            return This;
    }
    public static List_Movement* Concat(List_Movement* a, List_Movement* b)
    {
        if (a is null)
            return b;

        var ptr = a; 
        while (ptr->next is not null)
            ptr = ptr->next;

        ptr->next = b;

        return a;
    }
    public static List_Movement* SmartConcat(List_Movement* a, List_Movement* b)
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

    public readonly bool Contains(Movement value)
    {
        if (value == val)
            return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (value == ptr->val)
                return true;

        return false;
    }

    public bool All(Func<Movement, bool> predicate)
    {
        fixed (List_Movement* This = &this)
            if (!predicate(val))
                return false;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (!predicate(ptr->val))
                return false;

        return true;
    }
    public bool All<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        fixed (List_Movement* This = &this)
            if (!predicate(val, parameter))
                return false;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (!predicate(ptr->val, parameter))
                return false;

        return true;
    }
    public bool All(Func<Movement, int, bool> predicate)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (!predicate(val, 0))
                return false;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (!predicate(ptr->val, i ++))
                return false;

        return true;
    }
    public bool All<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (!predicate(val, 0, parameter))
                return false;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (!predicate(ptr->val, i ++, parameter))
                return false;

        return true;
    }

    public bool Any(Func<Movement, bool> predicate)
    {
        fixed (List_Movement* This = &this)
            if (predicate(val))
                return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val))
                return true;

        return false;
    }
    public bool Any<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        fixed (List_Movement* This = &this)
            if (predicate(val, parameter))
                return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, parameter))
                return true;

        return false;
    }
    public bool Any(Func<Movement, int, bool> predicate)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, 0))
                return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
                return true;

        return false;
    }
    public bool Any<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, 0, parameter))
                return true;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
                return true;

        return false;
    }

    public readonly Movement? Aggregate(Func<Movement, Movement, Movement> aggregator)
    {
        var cumul = val;
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            cumul = aggregator(cumul, ptr->val);

        return cumul;
    }
    public readonly Movement? Aggregate<T>(Func<Movement, Movement, T, Movement> aggregator, ref T parameter)
    {
        var cumul = val;
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            cumul = aggregator(cumul, ptr->val, parameter);

        return cumul;
    }

    public List_Movement* Distinct()
    {
        // O(~n^2)
        fixed (List_Movement* This = &this)
        {
            for (var ptr = This; ptr->next is not null; ptr = ptr->next)
            {
                var previnnerptr = ptr->next->FirstDifferentOf(ref ptr->val); // get the first distinct element after ptr
                
                if (previnnerptr is null) // the rest of the list is the same from here
                {
                    ptr->next = null;
                    return This;
                }
                ptr->next = previnnerptr; // skip up to the first distinct

                for (var innerptr = previnnerptr->next; innerptr is not null; innerptr = innerptr->next)
                {
                    while (innerptr is not null && ptr->val == innerptr->val) // skip all identical elements
                        innerptr = innerptr->next;
                
                    if (innerptr is null)// the rest of the list is the same from here
                    {
                        previnnerptr->next = null; 
                        break;
                    }

                    previnnerptr->next = innerptr;
                    previnnerptr = previnnerptr->next;
                }                
            }

            return This;
        }
        
    }

    public List_Movement* Reverse()
    {
        List_Movement* prevptr = next, Next = next->next;
        fixed (List_Movement* This = &this)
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

    public List_Movement* Foreach(Action<Movement> action)
    {
        action(val);
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            action(ptr->val);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Foreach<T>(Action<Movement, T> action, ref T parameter)
    {
        action(val, parameter);
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            action(ptr->val, parameter);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Foreach(Action<Movement, int> action)
    {
        int i = 1;
        action(val, 0);
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            action(ptr->val, i ++);

        fixed (List_Movement* This = &this)
            return This;
    }
    public List_Movement* Foreach<T>(Action<Movement, int, T> action, ref T parameter)
    {
        int i = 1;
        action(val, 0, parameter);
         for (var ptr = next; ptr is not null; ptr = ptr->next)
            action(ptr->val, i ++, parameter);

        fixed (List_Movement* This = &this)
            return This;
    }

    public readonly int Count()
    {
        int sum = 1;

        for (var ptr = next; ptr is not null; ptr = ptr->next)
            sum ++;

        return sum;
    }
    public readonly int Count(Func<Movement, bool> predicate)
    {
        int sum = predicate(val)? 1 : 0;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val))
                sum ++;

        return sum;
    }
    public readonly int Count<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        int sum = predicate(val, parameter)? 1 : 0;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, parameter))
                sum ++;

        return sum;
    }
    public readonly int Count(Func<Movement, int, bool> predicate)
    {
        int sum = predicate(val, 0)? 1 : 0;
        int i = 1;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
                sum ++;

        return sum;
    }
    public readonly int Count<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        int sum = predicate(val, 0, parameter)? 1 : 0;
        int i = 1;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
                sum ++;

        return sum;
    }

    public List_Movement* First(Func<Movement, bool> predicate)
    {
        fixed (List_Movement* This = &this)
            if (predicate(val))
                return This;
            
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val))
                return ptr;

        return null;
    }
    public List_Movement* First<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        fixed (List_Movement* This = &this)
            if (predicate(val, parameter))
                return This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, parameter))
                return ptr;

        return null;
    }
    public List_Movement* First(Func<Movement, int, bool> predicate)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, i ++))
                return This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
                return ptr;

        return null;
    }
    public List_Movement* First<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, i ++, parameter))
                return This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
                return ptr;

        return null;
    }
    public List_Movement* FirstDifferentOf(ref Movement value)
    {
        fixed (List_Movement* This = &this)
            if (val != value)
                return This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (ptr->val != value)
                return ptr;

        return null;
    }

    public List_Movement* Last()
    {
        if (next is null)
            fixed (List_Movement* This = &this)
                return This;
            
        var ptr = next; 
        while (ptr->next is not null)
            ptr = ptr->next;

        return ptr;
    }
    public List_Movement* Last(Func<Movement, bool> predicate)
    {
        List_Movement* result = null;
        if (predicate(val))
            fixed (List_Movement* This = &this)
                result = This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val))
                result = ptr;

        return result;
    }
    public List_Movement* Last<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        List_Movement* result = null;
        if (predicate(val, parameter))
            fixed (List_Movement* This = &this)
                result = This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, parameter))
                result = ptr;

        return result;
    }
    public List_Movement* Last(Func<Movement, int, bool> predicate)
    {
        List_Movement* result = null;
        if (predicate(val, 0))
            fixed (List_Movement* This = &this)
                result = This;

        int i = 1;
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
                result = ptr;

        return result;
    }
    public List_Movement* Last<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        List_Movement* result = null;
        if (predicate(val, 0, parameter))
            fixed (List_Movement* This = &this)
                result = This;
              
        int i = 0;  
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
                result = ptr;
 
        return result;
    }

    public List_Movement* Where(Func<Movement, bool> predicate)
    {
        var prevptr = First(predicate);
        if (prevptr is null)
            return null;

        var result = prevptr;
        for (var ptr = prevptr->next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val))
            {
                prevptr->next = ptr;
                prevptr = prevptr->next;
            }

        return result;
    }
    public List_Movement* Where<T>(Func<Movement, T, bool> predicate, ref T parameter)
    {
        var prevptr = First(predicate, ref parameter);
        if (prevptr is null)
            return null;

        var result = prevptr;
        for (var ptr = prevptr->next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, parameter))
            {
                prevptr->next = ptr;
                prevptr = prevptr->next;
            }

        return result;
    }
    public List_Movement* Where(Func<Movement, int, bool> predicate)
    {
        List_Movement* prevptr = null;
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, i ++))
                prevptr = This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
                prevptr = ptr;

        if (prevptr is null)
            return null;

        var result = prevptr;
        for (var ptr = prevptr->next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++))
            {
                prevptr->next = ptr;
                prevptr = prevptr->next;
            }

        return result;
    }
    public List_Movement* Where<T>(Func<Movement, int, T, bool> predicate, ref T parameter)
    {
        List_Movement* prevptr = null;
        int i = 0;
        fixed (List_Movement* This = &this)
            if (predicate(val, i ++, parameter))
                prevptr = This;
                
        for (var ptr = next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
                prevptr = ptr;

        if (prevptr is null)
            return null;

        var result = prevptr;
        for (var ptr = prevptr->next; ptr is not null; ptr = ptr->next)
            if (predicate(ptr->val, i ++, parameter))
            {
                prevptr->next = ptr;
                prevptr = prevptr->next;
            }

        return result;
    }
}
}