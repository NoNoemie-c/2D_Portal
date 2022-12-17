using System;

[Serializable]
public sealed class Wrapper<T> 
{
    public T content;

    public Wrapper(T content) => 
        this.content = content is null? throw new ArgumentNullException("content was null") : content;

    public override string ToString() =>
        $"w<{content}>";
}