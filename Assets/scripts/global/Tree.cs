using System;
using System.Collections.Generic;
using System.Linq;

public sealed class Tree<T> : IDisposable
{
    private Tree<T>[] branches;
    public T content;

    public Tree(T content) =>
        (this.content, this.branches) = (content, new Tree<T>[0]);
    public Tree() =>
        (this.content, this.branches) = (default(T), new Tree<T>[0]);

    public Tree<T> this[params int[] id] 
    {
        get =>
            id.Length != 0? (
                branches[id[0]][id[1..]]
            ) : this; 
    }
    public Tree<T> this[IEnumerable<int> id] 
    {
        get =>
            id.Count() != 0? (
                branches[id.First()][id.Skip(1)]
            ) : this;
    }

    public Tree<T> Add(params Tree<T>[] array) 
    {
        branches = array;

        return this;
    }
    public Tree<T> Add(params T[] array) 
    {
        branches = array.Select(x => new Tree<T>(x)).ToArray();

        return this;
    }

    public void Delete() =>
        branches = new Tree<T>[0];
    public bool IsLeaf() =>
        branches.Length == 0;

    public IEnumerable<int> NextLeafIndex(params int[] id)
    {
        if (id.Length == 0)
            throw new ArgumentOutOfRangeException(nameof(id));
            
        id[^1] ++;
        if (ValidIndex(id))
            return id;

        return NextLeafIndex(id[..^1]);
    }
    public IEnumerable<int> NextLeafIndex(IEnumerable<int> id) 
    {
        if (id.IsEmpty())
            throw new ArgumentOutOfRangeException(nameof(id));

        id = id.SkipLast(1).Append(id.Last() + 1);
        if (ValidIndex(id))
            return id;

        return NextLeafIndex(id.SkipLast(1));
    }

    private bool ValidIndex(IEnumerable<int> id) => 
        id.IsEmpty() || (id.First() < branches.Length && branches[id.First()].ValidIndex(id.Skip(1)));

    public IEnumerable<T> GetLeaves() =>
        branches.IsEmpty()?
            new T[]{content} : 
            branches.SelectMany(x => x.GetLeaves());

    public IEnumerable<IEnumerable<int>> GetLeavesId(IEnumerable<int> path) =>
        branches.IsEmpty()?
            new int[][]{path.ToArray()} :
            branches.SelectMany((x, i) => x.GetLeavesId(path.Append(i)));
    public IEnumerable<IEnumerable<int>> GetLeavesId() =>
        branches.IsEmpty()?
            new int[0][] :
            branches.SelectMany((x, i) => x.GetLeavesId(new int[] { i }));

    public void Dispose()
    {
        foreach (var branch in branches)
            branch.Dispose();

        (content as IDisposable)?.Dispose();

        GC.SuppressFinalize(this);
    }
}