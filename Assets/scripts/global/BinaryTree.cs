using System.Collections.Generic;
using System.Linq;

public sealed class BinaryTree<T> 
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
                id[0] == 0? branch0[id[1..]] : branch1[id[1..]]
            ) : this;
    }
    public BinaryTree<T> this[IEnumerable<int> id] 
    {
        get =>
            id.Count() > 0? (
                id.First() == 0? branch0[id.Skip(1)] : branch1[id.Skip(1)]
            ) : this;
    }

    public BinaryTree<T> this[params bool[] id] 
    {
        get =>
            id is not null && id.Length > 0? (
                id[0]? branch0[id[1..]] : branch1[id[1..]]
            ) : this;
    }
    public BinaryTree<T> this[IEnumerable<bool> id] 
    {
        get =>
            id is not null && id.Count() > 0? (
                id.First()? branch0[id.Skip(1)] : branch1[id.Skip(1)]
            ) : this;
    }

    public BinaryTree<T> Add(BinaryTree<T> l, BinaryTree<T> r) 
    {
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

    public IEnumerable<T> GetLeavesEnumerable() =>
        branch0 is null && branch1 is null? 
            new T[]{content} : 
            Enumerable.Concat(
                branch0?.GetLeavesEnumerable() ?? Enumerable.Empty<T>(), 
                branch1?.GetLeavesEnumerable() ?? Enumerable.Empty<T>());

    public IEnumerable<IEnumerable<bool>> GetLeavesIdEnumerable(IEnumerable<bool> path) 
    {
        if (branch0 is null && branch1 is null)
            return new bool[][]{path.ToArray()};
        
        return Enumerable.Concat(
            branch0?.GetLeavesIdEnumerable(path.Append(false)) ?? Enumerable.Empty<IEnumerable<bool>>(),
            branch1?.GetLeavesIdEnumerable(path.Append(true )) ?? Enumerable.Empty<IEnumerable<bool>>());
    }
    public IEnumerable<IEnumerable<bool>> GetLeavesIdEnumerable() 
    {
        if (branch0 is null && branch1 is null)
            return new bool[0][];
        
        return Enumerable.Concat(
            branch0?.GetLeavesIdEnumerable(new bool[]{false}) ?? Enumerable.Empty<IEnumerable<bool>>(),
            branch1?.GetLeavesIdEnumerable(new bool[]{true }) ?? Enumerable.Empty<IEnumerable<bool>>());
    }
}