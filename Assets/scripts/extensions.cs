using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using System;
using System.Collections;
using System.Linq;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Text;

public static class meta
{
    public static Vector2[] dir = {(1, 1).v(), (1, -1).v(), (-1, -1).v(), (-1, 1).v()};
    public static Vector2Int[] directions = {(0, 1).v(), (1, 1).v(), (1, 0).v(), (1, -1).v(), (0, -1).v(), (-1, -1).v(), (-1, 0).v(), (-1, 1).v()};
    public static Vector2Int[] Directions = {(0, 1).v(), (1, 0).v(), (0, -1).v(), (-1, 0).v()};
    public static string[] alphanumeric = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f"};
    public static Dictionary<int, string> romans = new Dictionary<int, string>{{50, "C"}, {10, "X"}, {5, "V"}, {1, "I"}};

    public static Vector3 V3(this Vector2 v) => 
        new Vector3(v.x, v.y, 0);
    public static Vector3Int V3(this Vector2Int v) => 
        new Vector3Int(v.x, v.y, 0);

    public static Vector2 V2(this Vector3 v) => 
        new Vector2(v.x, v.y); 
    public static Vector2 V2(this Vector2Int v) => 
        new Vector2(v.x, v.y);
    public static Vector2Int V2(this Vector3Int v) => 
        new Vector2Int(v.x, v.y);

    public static TOutput Map<TInput, TOutput>(this TInput input, Func<TInput, TOutput> map) => 
        map(input);

    public static Dictionary<TValue, TKey> Invert<TKey, TValue>(this IDictionary<TKey, TValue> dict) =>
        dict.Select(x => new KeyValuePair<TValue, TKey>(x.Value, x.Key)).ToDictionary();

    public static IEnumerable<T> ToIEnumerable<T>(this T[,] a) 
    {
        for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
                yield return a[x, y];
    }
    public static IEnumerable<(Vector2Int i, T x)> ToIEnumerableId<T>(this T[,] a) 
    {
        for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
                yield return ((x, y).v(), a[x, y]);
    }

    public static T[,] ToArray2D<T>(this IEnumerable<T> L, int w)
    {
        T[] l = L.ToArray();
        int count = l.Length;

        if (count % w != 0)
            throw new InvalidOperationException($"could not put a {count} IEnumerable into a width {w} array");

        int h = count / w;

        T[,] result = new T[w, count / w];

        for (int i = 0; i <= h; i++)
        {
            int j = 0;

            foreach (T x in l.Take(w))
            {
                result[i, j] = x;
                j ++;
            }
                
            l = l.Skip(w).ToArray();
        }

        return result;
    }
    public static TResult[,] ToArray2D<T, TResult>(this IEnumerable<T> L, int w, Func<T, TResult> resultSelector)
    {
        int count = L.Count();

        if (count % w != 0)
            throw new InvalidOperationException($"could not put a {count} IEnumerable into a width {w} array");

        int h = count / w;

        TResult[,] result = new TResult[w, count / w];

        for (int i = 0; i <= h; i++)
        {
            int j = 0;

            foreach (T x in L.Take(w))
            {
                result[i, j] = resultSelector(x);
                j ++;
            }
                
            L = L.Skip(w);
        }

        return result;
    }

    public static IEnumerable<T> PrintAll<T>(this IEnumerable<T> L) =>
        L.Foreach(X => Debug.Log(X));

    public static T Print<T>(this T L) =>
        L.Do(X => Debug.Log(X));
    public static T Print<T>(this T L, object content) =>
        L.Do(X => Debug.Log(content));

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

    public static Dictionary<TKey, TValue>[,] clone<TKey, TValue> (this Dictionary<TKey, TValue>[,] list) 
    {
        if (list is null)
            throw new ArgumentNullException("list", "tried to clone a null grid");

        Dictionary<TKey, TValue>[,] clone = new Dictionary<TKey, TValue>[list.GetLength(0), list.GetLength(1)];

        for (int i = 0; i < list.GetLength(0); i++)
            for (int j = 0; j < list.GetLength(1); j++)
                clone[i, j] = new Dictionary<TKey, TValue>(list[i, j]);

        return clone;
    }

    public static List<int> FindAllIndexes<T>(this List<T> list, Predicate<T> match) =>
        list.Select((x, i) => i).Where(i => match(list[i])).ToList();

    public static List<List<T>> Clone<T> (this List<List<T>> list) =>
        (new List<List<T>>(list.Count)).Select(x => new List<T>(x)).ToList();

    public static bool validId<T>(this T[,] array, (int, int) id) =>
        id.Item1 > -1 && id.Item2 > -1 && id.Item1 < array.GetLength(0) && id.Item2 < array.GetLength(1);
    public static bool validId<T>(this T[,] array, Vector2Int id) =>
        id.x > -1 && id.y > -1 && id.x < array.GetLength(0) && id.y < array.GetLength(1);

    public static Color ToColor(this string s) 
    {
        float[] f = new float[4];

        for (int i = 0; i < f.Length; i++) 
        {
            string S = s.Substring(i * 2, 2).ToLower();
            f[i] = (16 * Array.IndexOf(alphanumeric, S[0].ToString()) + Array.IndexOf(alphanumeric, S[1].ToString())) / 255f;
        }

        return new Color(f[0], f[1], f[2], f[3]);
    }

    public static Dictionary<T, M> ToDictionary<T, M>(this IEnumerable<KeyValuePair<T, M>> l) =>
        l.ToDictionary(x => x.Key, x => x.Value);

    public static string SubstringI(this string s, int SI, int EI) =>
        s.Substring(SI, (s.Length + EI) % s.Length - SI);

    public static bool b(this char c) =>
        c == '0'? false : true;

    public static bool ContainsRange<T>(this IEnumerable<T> table, IEnumerable<T> range) =>
        table.Any(x => range.Contains(x));

    public static void Add<M, T>(this Dictionary<M, T> dict, (M, T) element) => 
        dict.Add(element.Item1, element.Item2);

    public static string ToBase(this Color c, int Base, bool ignoreAlpha = false) 
    {
        StringBuilder sb = new StringBuilder();  

        string s(int lol) =>
            alphanumeric[lol % Base];

        void col(float x)
        {
            sb.Append(s(Mathf.FloorToInt(x / 16)));
            sb.Append(s((int) x));
        }

        col(c.r * 255);
        col(c.g * 255);
        col(c.b * 255);
        
        if (ignoreAlpha)
            sb.Append("ff");
        else
            col(c.a * 255);

        return sb.ToString();
    }

    public static Vector2Int v(this (int, int) t) => new Vector2Int(t.Item1, t.Item2);

    public static Vector3Int v(this (int, int, int) t) => new Vector3Int(t.Item1, t.Item2, t.Item3);

    public static Vector2 toAll(this Vector2 v, Func<float, float> a) =>
        (a.Invoke(v.x), a.Invoke(v.y)).v();

    public static Vector2 Rotate(this Vector2 v, float degrees) =>
        Quaternion.Euler(0, 0, degrees) * v;

    public static Vector2 v(this (float, float) t) => new Vector2(t.Item1, t.Item2);

    public static Vector3 v(this (int, float, float) t) => new Vector3(t.Item1, t.Item2, t.Item3);

    public static Vector3 v(this (float, int, float) t) => new Vector3(t.Item1, t.Item2, t.Item3);
    public static Vector3 v(this (float, float, int) t) => new Vector3(t.Item1, t.Item2, t.Item3);

    public static Vector2 v(this (int, float) t) => new Vector2(t.Item1, t.Item2);

    public static Vector3 v(this (int, int, float) t) => new Vector3(t.Item1, t.Item2, t.Item3);

    public static Vector3 v(this (float, float, float) t) => new Vector3(t.Item1, t.Item2, t.Item3);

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

    public static string simplify(this string s) => 
        s.ToLower().Replace(".", "").Replace(",", "").Replace("\n", "");

    public static IEnumerable<A> keysOf<A, B>(this Dictionary<A, B> dict, B element) =>
        dict.Keys.Where(x => x.Equals(element));

    public static float growth(this AnimationCurve anim, float time, float dir = .02f) 
    {
        if (time - dir < 0)
            return anim.Evaluate(time);

        return anim.Evaluate(time) - anim.Evaluate(time - dir);
    }

    public static float nextMultOf(this float x, float n) => 
        x + n - (x % n);

    public static IEnumerable<Transform> GetChildren(this Transform t) =>
        Enumerable.Range(0, t.childCount).Select(x => t.GetChild(x));

    public static void SetActiveSelf(this GameObject g, bool b) 
    {
        List<bool> previousActive = new List<bool>();
        List<Transform> list = g.transform.GetChildren().ToList();
        foreach (Transform t in list)
            previousActive.Add(t.gameObject.activeSelf);
            
        g.SetActive(b);

        for (int i = 0; i < list.Count; i ++)
            list[i].gameObject.SetActive(!b);
    }

    public static IEnumerable<int> IndexesOf(this string s, char c) =>
        s.Select((x, i) => i).Where(i => s[i] == c);

    public static int FindIndex<T>(this IEnumerable<T> t, Predicate<T> predicate) => 
        t.Select((x, i) => predicate(x)? i : -1).Where(x => x != -1).DefaultIfEmpty(-1).First();

    public static IEnumerable<string> Split(this string s, char split, StringSplitOptions options = StringSplitOptions.None, params (char, char)[] ignoreBetween) 
    {
        StringBuilder fill = new StringBuilder();
        int currentVal = 0;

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

            if (c == split && currentVal == 0) 
            {
                if (fill.Length != 0 || options == StringSplitOptions.None)
                    yield return fill.ToString();
                    
                fill.Clear();
            } 
            else
                fill.Append(c);
        }

        if (fill.Length != 0 || options == StringSplitOptions.None)
            yield return fill.ToString();
    }

    public static int IndexOf(this string s, char of, params (char, char)[] ignoreBetween) 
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
        
    public static string Aggregate(this IEnumerable<char> s) 
    {
        StringBuilder sb = new StringBuilder();
        
        foreach (char c in s)
            sb.Append(c);

        return sb.ToString();
    }

    public static Vector2Int nearestOrthogonal(Vector2 v) =>
        Vector2Int.RoundToInt((Mathf.Abs(v.x) > Mathf.Abs(v.y)? Mathf.Sign(v.x) : 0, Mathf.Abs(v.y) > Mathf.Abs(v.x)? Mathf.Sign(v.y) : 0).v());

    public static int FirstAvailableIndex<TValue>(this IDictionary<int, TValue> dict, params int[] indices) 
    {
        int i = 0;

        while (indices.Contains(i) || dict.ContainsKey(i))
            i ++;

        return i;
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

    public static void DestroyChildren(this Transform transform)
    {
        for (int i = 0; i < transform.childCount; i ++)
            GameObject.Destroy(transform.GetChild(i).gameObject);
    }

    public static IEnumerable<Vector2Int> GetAllIndices<T>(this T[,] array) =>
        Enumerable.Range(0, array.GetLength(0)).SelectMany(x => Enumerable.Range(0, array.GetLength(1)).Select(y => new Vector2Int(x, y)));

    public static int Product(this IEnumerable<int> x) =>
        x.DefaultIfEmpty(1).Aggregate((a, b) => a * b);
    public static float Product(this IEnumerable<float> x) =>
        x.DefaultIfEmpty(1).Aggregate((a, b) => a * b);

    public static Vector2 Sum(this IEnumerable<Vector2> x) =>
        x.DefaultIfEmpty((0, 0).v()).Aggregate((a, b) => a + b);

    public static int factorial(this int i) =>
        i == 0 ? 1 : Enumerable.Range(1, i+1).Product();

    public static float ToThe(this float a, int b) =>
        b == 0 ? 1 : Enumerable.Range(0, b).Select(x => a).Product();

    public static Vector2 bezier(this IEnumerable<Vector2> pts, float t) 
    {  
        int order = pts.Count()-1, orderFactorial = order.factorial();
        float remainder = 1 - t;
        float OrderChoose(int index) =>
            orderFactorial / (index.factorial() * (order - index).factorial());
        float Blend(int index) =>
            remainder.ToThe(order - index) * t.ToThe(index) * OrderChoose(index);

        return pts.Select((x, i) => x * Blend(i)).Sum();
    }
}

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
            id.Length > 0? (
                id[0]? branch0[id[1..]] : branch1[id[1..]]
            ) : this;
    }
    public BinaryTree<T> this[IEnumerable<bool> id] 
    {
        get =>
            id.Count() > 0? (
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
        new T[]{content} : branch0?.GetLeavesEnumerable().Concat(branch1?.GetLeavesEnumerable());

    public IEnumerable<IEnumerable<bool>> GetLeavesIdEnumerable(IEnumerable<bool> path) =>
        branch0 is null && branch1 is null? new bool[][]{path.ToArray()} : 
        branch0.GetLeavesIdEnumerable(path.Append(false)).Concat(branch1?.GetLeavesIdEnumerable(path.Append(true)));
    public IEnumerable<IEnumerable<bool>> GetLeavesIdEnumerable() =>
        GetLeavesIdEnumerable(new bool[]{});
}

[System.Serializable]
public sealed class Wrapper<T> 
{
    public T content;

    public Wrapper(T content) => 
        this.content = content is null? throw new ArgumentNullException("content was null") : content;

    public override string ToString() =>
        $"w<{content}>";
}