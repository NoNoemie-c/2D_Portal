using System;
using System.Collections.Generic;
using System.Linq;

public sealed class BinaryTree<T> : IDisposable
{
    private BinaryTree<T> branch0, branch1;
    public T content { get; }

    public BinaryTree(T content) =>
        this.content = content;
    public BinaryTree() {}

    public BinaryTree<T> this[params int[] id] 
    {
        get =>
            id.Length > 0? (
                id[0] == 0? branch1[id[1..]] : branch0[id[1..]]
            ) : this;
    }
    public BinaryTree<T> this[IEnumerable<int> id] 
    {
        get =>
            id.Count() > 0? (
                id.First() == 0? branch1[id.Skip(1)] : branch0[id.Skip(1)]
            ) : this;
    }

    public BinaryTree<T> this[params bool[] id] 
    {
        get =>
            id is not null && id.Length > 0? (
                id[0]? branch1[id[1..]] : branch0[id[1..]]
            ) : this;
    }
    public BinaryTree<T> this[IEnumerable<bool> id] 
    {
        get =>
            id is not null && id.Count() > 0? (
                id.First()? branch1[id.Skip(1)] : branch0[id.Skip(1)]
            ) : this;
    }

    public BinaryTree<T> Add(BinaryTree<T> l, BinaryTree<T> r) 
    {
        if (l is null || r is null)
            throw new ArgumentNullException();
            
        (branch0, branch1) = (l, r);

        return this;
    }
    public BinaryTree<T> Add(T l, T r) 
    {
        (branch0, branch1) = (new BinaryTree<T>(l), new BinaryTree<T>(r));

        return this;
    }

    public void Delete() =>
        branch0 = branch1 = null;

    public IEnumerable<bool> NextLeafIndex(params bool[] id) =>
        id.SkipLastWhile(x => x).Map(x => x.IsEmpty()? throw new ArgumentOutOfRangeException() : x).SkipLast(1).Append(true);
    public IEnumerable<bool> NextLeafIndex(IEnumerable<bool> id) =>
        id.SkipLastWhile(x => x).Map(x => x.IsEmpty()? throw new ArgumentOutOfRangeException() : x).SkipLast(1).Append(true);


    public IEnumerable<T> GetLeaves() =>
        branch0 is null && branch1 is null? 
            new T[]{content} : 
            Enumerable.Concat(
                branch0.GetLeaves(), 
                branch1.GetLeaves());

    public IEnumerable<IEnumerable<bool>> GetLeavesId(IEnumerable<bool> path) 
    {
        if (branch0 is null && branch1 is null)
            return new bool[][]{path.ToArray()};
        
        return Enumerable.Concat(
            branch0.GetLeavesId(path.Append(false)),
            branch1.GetLeavesId(path.Append(true )));
    }
    public IEnumerable<IEnumerable<bool>> GetLeavesId() 
    {
        if (branch0 is null && branch1 is null)
            return new bool[0][];
        
        return Enumerable.Concat(
            branch0.GetLeavesId(new bool[]{false}),
            branch1.GetLeavesId(new bool[]{true }));
    }

    public void Dispose()
    {
        branch0?.Dispose();
        branch0 = null;
        branch1?.Dispose();
        branch0 = null;

        (content as IDisposable)?.Dispose();

        GC.SuppressFinalize(this);
    }
}