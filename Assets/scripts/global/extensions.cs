using System.Collections.Generic;
using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Text;
using PlasticGui;
using Codice.Client.BaseCommands;
using UnityEngine;

#nullable enable

public static class meta
{

    public static (TOutput, TOutput) Both<TInput, TOutput>(this (TInput, TInput) input, Func<TInput, TOutput> map) =>
        (map(input.Item1), map(input.Item2));

    public static Dictionary<TValue, TKey> Invert<TKey, TValue>(this IDictionary<TKey, TValue> dict) =>
        dict.Select(x => new KeyValuePair<TValue, TKey>(x.Value, x.Key)).ToDictionary();

    public static IEnumerable<T> ToIEnumerable<T>(this T[,] a) 
    {
        for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
                yield return a[x, y];
    }

    public static T[,] ToArray2D<T>(this IEnumerable<T> L, int w)
    {
        T[] l = L.ToArray();
        int count = l.Length;

        if (count % w != 0)
            throw new InvalidOperationException($"could not put a {count} IEnumerable into a width {w} array");

        int h = count / w;

        T[,] result = new T[w, h];

        foreach (int i in ..w)
            foreach (int j in ..h)
                result[i, j] = l[i * h + j];

        return result;
    }

    public static IEnumerable<T> Foreach<T>(this IEnumerable<T> a, Action<T> f)  // technically the worst thing ever (bc it's against the Funky paradigm)
    {
        foreach (var e in a)
            f(e);

        return a;
    }
    public static IEnumerable<T> Foreach<T>(this IEnumerable<T> a, Action<T, int> f) 
    {
        int i = 0;

        foreach (var e in a)
        {
            f(e, i);
            i ++;
        }

        return a;
    }

    public static T Do<T>(this T obj, Action<T> action) 
    {
        action(obj);
        return obj;
    }

    public static IEnumerable<T> AppendSingleRange<T>(this IEnumerable<T> list, IEnumerable<T> add) =>
        list.AppendSingle(add.First()).AppendSingleRange(add.Skip(1));

    public static IEnumerable<T> AppendSingle<T>(this IEnumerable<T> list, T add) =>
        list.Contains(add)? list : list.Append(add);

    public static List<int> FindAllIndexes<T>(this List<T> list, Predicate<T> match) =>
        list.Select((x, i) => i).Where(i => match(list[i])).ToList();

    public static List<List<T>> Clone<T> (this List<List<T>> list) =>
        new List<List<T>>(list.Count).Select(x => new List<T>(x)).ToList();

    public static bool validId<T>(this T[,] array, (int, int) id) =>
        id.Item1 > -1 && id.Item2 > -1 && id.Item1 < array.GetLength(0) && id.Item2 < array.GetLength(1);
    
    public static Dictionary<T, M> ToDictionary<T, M>(this IEnumerable<KeyValuePair<T, M>> l) =>
        l.ToDictionary(x => x.Key, x => x.Value);

    public static bool b(this char c) =>
        c == '1';

    public static bool ContainsRange<T>(this IEnumerable<T> table, IEnumerable<T> range) =>
        table.Any(x => range.Contains(x));

    public static void Add<M, T>(this Dictionary<M, T> dict, (M, T) element) => 
        dict.Add(element.Item1, element.Item2);

    public static IEnumerable<B> GetAll<A, B>(this Dictionary<A, B> dict, IEnumerable<A> list) => 
        list.Select(x => dict[x]);

    public static T[] GetRow<T>(this T[,] matrix, int columnNumber) 
    {
        T[] result = new T[matrix.GetLength(0)];

        for (int i = 0; i < result.Length; i++)
            result[i] = matrix[i, columnNumber];

        return result;
    }

    public static T[] GetColumn<T>(this T[,] matrix, int rowNumber) 
    {
        T[] result = new T[matrix.GetLength(1)];

        for (int i = 0; i < result.Length; i++)
            result[i] = matrix[rowNumber, i];

        return result;
    }

    public static U Map<T, U>(this T t, Func<T, U> f) => f(t);

    public static void SelectInto<T, U>(this T[,] matrix, Func<T, U> f, U[,] result)
    {
        assert(result.GetLength(0) == matrix.GetLength(0) && result.GetLength(1) == matrix.GetLength(1));

        for (int i = 0; i < result.GetLength(0); i++)
            for (int j = 0; j < result.GetLength(1); j++)
                result[i, j] = f(matrix[i, j]);

        return result;
    }

    public static IEnumerable<U> SelectIf<T, U>(this IEnumerable<T> i, Func<T, U?> f) where U : notnull
    {
        foreach (var t in i) {
            var u = f(t);
            if (u is not null)
                yield return u;
        }
    }

    public static IEnumerable<T> Empty<T>() {
        while (false) yield return default;
    }

    
    public static IEnumerable<T> Single<T>(T t) {
        yield return t;
    }

    public static IEnumerable<A> keysOf<A, B>(this Dictionary<A, B> dict, B element) =>
        dict.Keys.Where(x => x is null? element is null : x.Equals(element));

    public static float nextMultOf(this float x, float n) => 
        x + n - (x % n);

    public static IEnumerable<int> IndexesOf(this string s, char c) =>
        Enumerable.Range(0, s.Length).Where(i => s[i] == c);

    public static int FindIndex<T>(this IEnumerable<T> t, Predicate<T> predicate) => 
        t.Select((x, i) => predicate(x)? i : -1).Where(x => x != -1).DefaultIfEmpty(-1).First();

    public static IEnumerable<T> SkipLastWhile<T>(this IEnumerable<T> l, Predicate<T> pred)
    {
        while (!l.IsEmpty() && pred(l.Last()))
            l = l.SkipLast(1);

        return l;
    }

    public static bool IsEmpty<T>(this IEnumerable<T> L)
    {
        foreach (var x in L)
            return true;
        return false;
    }

    public static List<Range> Split(this ReadOnlySpan<char> s) =>
        s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'));
    public static List<Range> Split(this ReadOnlySpan<char> s, char split, StringSplitOptions options = StringSplitOptions.None, params (char, char)[] ignoreBetween) 
    {
        List<Range> ranges = new();

        int currentVal = 0, lastSeparatorI = 0;
        for (int i = 0; i < s.Length; i++) 
        {
            char c = s[i];
            
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (c == ignoreBetween[j].Item1)
                    currentVal ++;
                else if (c == ignoreBetween[j].Item2) 
                {
                    currentVal --;
                    if (currentVal < 0)
                        currentVal = 0;
                }
            }

            if (currentVal == 0 && c == split) 
            {
                if (lastSeparatorI != i || options == StringSplitOptions.None)
                    ranges.Add(lastSeparatorI..i);
                    
                lastSeparatorI = i + 1;
            }
        }

        if (lastSeparatorI < s.Length || options == StringSplitOptions.None)
            ranges.Add(lastSeparatorI..);

        return ranges;
    }
    public static void Split(this ReadOnlySpan<char> s, ref Span<Range> output) =>
        s.Split(ref output, ';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'));
    public static void Split(this ReadOnlySpan<char> s, ref Span<Range> output, char split, StringSplitOptions options = StringSplitOptions.None, params (char, char)[] ignoreBetween) 
    {
        int currentVal = 0, lastSeparatorI = 0;
        int outId = 0;
        for (int i = 0; i < s.Length; i++) 
        {
            char c = s[i];
            
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (c == ignoreBetween[j].Item1)
                    currentVal ++;
                else if (c == ignoreBetween[j].Item2) 
                {
                    currentVal --;
                    if (currentVal < 0)
                        currentVal = 0;
                }
            }

            if (currentVal == 0 && c == split) 
            {
                if (lastSeparatorI != i || options == StringSplitOptions.None)
                {
                    output[outId] = lastSeparatorI..i; 
                    outId ++;
                }
                    
                lastSeparatorI = i + 1;
            }
        }

        if (lastSeparatorI < s.Length || options == StringSplitOptions.None)
            output[outId] = lastSeparatorI..;
    }

    public static int IndexOf(this ReadOnlySpan<char> s, char of, params (char, char)[] ignoreBetween) 
    {
        int currentVal = 0;
        for (int i = 0; i < s.Length; i ++) 
        {
            char c = s[i];
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (c == ignoreBetween[j].Item1)
                    currentVal ++;   
                else if (c == ignoreBetween[j].Item2) 
                {
                    currentVal --;
                    if (currentVal < 0)
                        currentVal = 0;
                }
            }

            if (c == of && currentVal == 0)
                return i;
        }

        return -1;
    }

    public static int NthIndexOf(this ReadOnlySpan<char> s, char of, int N) 
    {
        int n = 0;
        for (int i = 0; i < s.Length; i ++) 
        {
            if (s[i] == of)
                n ++;

            if (n == N)
                return i;
        }

        return -1;
    }

    public static bool Contains(this string s, char contain, params (char, char)[] ignoreBetween) 
    {
        int currentVal = 0;
        for (int i = 0; i < s.Length; i ++) 
        {
            char c = s[i];
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (c == ignoreBetween[j].Item1)
                    currentVal ++;   
                else if (c == ignoreBetween[j].Item2) 
                {
                    currentVal --;
                    if (currentVal < 0)
                        currentVal = 0;
                }
            }

            if (c == contain && currentVal == 0)
                return true;
        }

        return false;
    }

    public static string Aggregate(this IEnumerable<string> s)
    {
        StringBuilder sb = new StringBuilder();
        
        foreach (string S in s)
            sb.Append(S);

        return sb.ToString();
    }
    public static string Aggregate(this IEnumerable<string> s, string join)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append(s.First());
        
        foreach (string S in s.Skip(1))
        {
            sb.Append(join);
            sb.Append(S);
        }
           
        return sb.ToString();
    }
    public static string Aggregate(this IEnumerable<char> s) 
    {
        StringBuilder sb = new StringBuilder();
        
        foreach (char c in s)
            sb.Append(c);

        return sb.ToString();
    }

    public static int FirstAvailableIndex<TValue>(this IDictionary<int, TValue> dict, params int[] indices) 
    {
        int i = 0;
        while (indices.Contains(i) || dict.ContainsKey(i))
            i ++;
        return i;
    }

    public static IDictionary<int, TValue> Lower<TValue>(this IDictionary<int, TValue> dict) 
    {
        for (int i = 0; i < dict.Count; i++)
            if (!dict.ContainsKey(i))
            {
                int j = i;
                while (!dict.ContainsKey(j))
                    j ++;
                dict.Add(i, dict[j]);
                dict.Remove(j);
            }

        return dict;
    }

    public static TaskAwaiter GetAwaiter(this TimeSpan span) => 
        Task.Delay(span).GetAwaiter();

    public static TimeSpan Seconds(this double i) => 
        TimeSpan.FromSeconds(i);
    public static TimeSpan Seconds(this float i) => 
        TimeSpan.FromSeconds(i);
    public static TimeSpan Seconds(this int i) => 
        TimeSpan.FromSeconds(i);

    public static TimeSpan Milliseconds(this int i) => 
        TimeSpan.FromMilliseconds(i);

    public static int Product(this IEnumerable<int> x) =>
        x.DefaultIfEmpty(1).Aggregate((a, b) => a * b);
    public static float Product(this IEnumerable<float> x) =>
        x.DefaultIfEmpty(1).Aggregate((a, b) => a * b);

    public static int factorial(this int i) =>
        i == 0 ? 1 : Enumerable.Range(1, i+1).Product();

    public static float ToThe(this float a, int b) =>
        b == 0 ? 1 : Enumerable.Range(0, b).Select(x => a).Product();

    public static int Abs(this int i) =>
        i < 0? -i : i;
}