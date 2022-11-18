using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using System;
using System.Collections;
using System.Linq;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public static class meta
{
    public static Vector2[] dir = {(1, 1).v(), (1, -1).v(), (-1, -1).v(), (-1, 1).v()};
    public static Vector2Int[] directions = {(0, 1).v(), (1, 1).v(), (1, 0).v(), (1, -1).v(), (0, -1).v(), (-1, -1).v(), (-1, 0).v(), (-1, 1).v()};
    public static Vector2Int[] Directions = {(0, 1).v(), (1, 0).v(), (0, -1).v(), (-1, 0).v()};
    public static string[] alphanumeric = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f"};
    public static Dictionary<int, string> romans = new Dictionary<int, string>{{50, "C"}, {10, "X"}, {5, "V"}, {1, "I"}};

    public static Vector3 V3(this Vector2 v) => 
        new Vector3(v.x, v.y, 0);

    public static Vector2 V2(this Vector3 v) => 
        new Vector2(v.x, v.y); 

    public static Vector2 V2(this Vector2Int v) => 
        new Vector2(v.x, v.y);

    public static Vector3Int V3(this Vector2Int v) => 
        new Vector3Int(v.x, v.y, 0);

    public static Vector2Int V2(this Vector3Int v) => 
        new Vector2Int(v.x, v.y);

    public static TOutput Map<TInput, TOutput>(this TInput input, Func<TInput, TOutput> map) => 
        map(input);

    public static TOutput AvoidNull<TInput, TOutput>(this TInput input, Func<TInput, TOutput> map) => 
        !EqualityComparer<TInput>.Default.Equals(input, default)? map(input) : default;

    public static Func<TKey, (bool, TValue)> SafeThis<TKey, TValue>(this IDictionary<TKey, TValue> dict) => 
        key => dict.ContainsKey(key)? (true, dict[key]) : (false, default);

    public static Dictionary<TValue, TKey> Invert<TKey, TValue>(this IDictionary<TKey, TValue> dict) =>
        dict.Select(x => new KeyValuePair<TValue, TKey>(x.Value, x.Key)).ToDictionary();

    public static TOutput[,] Select<TInput, TOutput>(this TInput[,] a, Func<TInput, int, int, TOutput> f) 
    {
        int w = a.GetLength(0), h = a.GetLength(1);
        TOutput[,] output = new TOutput[w, h];

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                output[x, y] = f(a[x, y], x, y);

        return output;
    }
    public static TOutput[,] Select<TInput, TOutput>(this TInput[,] a, Func<TInput, TOutput> f) 
    {
        int w = a.GetLength(0), h = a.GetLength(1);
        TOutput[,] output = new TOutput[w, h];

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                output[x, y] = f(a[x, y]);

        return output;
    }

    public static IEnumerable<T> Foreach<T>(this IEnumerable<T> a, Action<T> f) => // technically the worst thing ever (bc it's against the Funky paradigm)
        a.Select(x => x.Do(f)).ToArray(); 
    public static IEnumerable<T> Foreach<T>(this IEnumerable<T> a, Action<T, int> f) =>
        a.Select((x, i) => x.Do(y => f(y, i))).ToArray();

    public static TInput[,] Foreach<TInput>(this TInput[,] a, Action<TInput, int, int> f) 
    {
        for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
                f(a[x, y], x, y);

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

    public static List<T>[,] clone<T> (this List<T>[,] list) 
    {
        List<T>[,] clone = new List<T>[list.GetLength(0), list.GetLength(1)];

        for (int i = 0; i < list.GetLength(0); i++)
            for (int j = 0; j < list.GetLength(1); j++)
                clone[i, j] = new List<T>(list[i, j]);

        return clone;
    }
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
        string s = "";                     

        s += alphanumeric[(int)Mathf.Floor((c.r * 255) / 16) % Base];
        s += alphanumeric[(int)(c.r * 255) % Base];

        s += alphanumeric[(int)Mathf.Floor((c.g * 255) / 16) % Base];
        s += alphanumeric[(int)(c.g * 255) % Base];
        
        s += alphanumeric[(int)Mathf.Floor((c.b * 255) / 16) % Base];
        s += alphanumeric[(int)(c.b * 255) % Base];
        
        if (ignoreAlpha)
            return s + "ff";

        s += alphanumeric[(int)Mathf.Floor((c.a * 255) / 16) % Base];
        s += alphanumeric[(int)(c.a * 255) % Base];

        return s;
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

    public static int[] IndexesOf(this string s, char c) 
    {
        List<int> result = new List<int>();

        for (int i = 0; i < s.Length; i ++)
            if (s[i] == c)
                result.Add(i);

        return result.ToArray();
    }

    public static int FindIndex<T>(this IEnumerable<T> t, Predicate<T> predicate) => 
        t.Select((x, i) => predicate(x)? i : -1).Where(x => x != -1).DefaultIfEmpty(-1).First();

    public static string[] Split(this string s, char split, params (char, char)[] ignoreBetween) 
    {
        string fill = "";
        Dictionary<int, int> nest = new Dictionary<int, int>();
        List<string> result = new List<string>();

        for (int i = 0; i < ignoreBetween.Length; i++) 
            nest.Add(i, 0);

        for (int i = 0; i < s.Length; i ++) 
        {
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (s[i] == ignoreBetween[j].Item1)
                    nest[j] ++;
                else if (s[i] == ignoreBetween[j].Item2) 
                {
                    nest[j] --;
                    if (nest[j] < 0)
                        nest[j] = 0;
                }
            }

            if (s[i] == split && nest.All(x => x.Value == 0)) 
            {
                result.Add(fill);
                fill = "";
            } 
            else
                fill += s[i];
        }

        if (fill != "")
            result.Add(fill);

        return result.ToArray();
    }

    public static string[] Split(this string s, char split, StringSplitOptions options = StringSplitOptions.None, params (char, char)[] ignoreBetween) 
    {
        string fill = "";
        Dictionary<int, int> nest = new Dictionary<int, int>();
        List<string> result = new List<string>();

        for (int i = 0; i < ignoreBetween.Length; i++) 
            nest.Add(i, 0);

        for (int i = 0; i < s.Length; i ++) 
        {
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (s[i] == ignoreBetween[j].Item1)
                    nest[j] ++;
                else if (s[i] == ignoreBetween[j].Item2) 
                {
                    nest[j] --;
                    if (nest[j] < 0)
                        nest[j] = 0;
                }
            }

            if (s[i] == split && nest.All(x => x.Value == 0)) 
            {
                result.Add(fill);
                fill = "";
            } 
            else
                fill += s[i];
        }

        if (fill != "" || options == StringSplitOptions.None)
            result.Add(fill);

        return result.ToArray();
    }

    public static int IndexOf(this string s, char of, params (char, char)[] ignoreBetween) 
    {
        Dictionary<int, int> nest = new Dictionary<int, int>();

        for (int i = 0; i < ignoreBetween.Length; i++) 
            nest.Add(i, 0);

        for (int i = 0; i < s.Length; i ++) 
        {
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (s[i] == ignoreBetween[j].Item1)
                    nest[j] ++;   
                else if (s[i] == ignoreBetween[j].Item2) 
                {
                    nest[j] --;
                    if (nest[j] < 0)
                        nest[j] = 0;
                }
            }

            if (s[i] == of && nest.All(x => x.Value == 0))
                return i;
        }

        return -1;
    }

    public static int LastIndexOf(this string s, char of, params (char, char)[] ignoreBetween) 
    {
        Dictionary<int, int> nest = new Dictionary<int, int>();
        for (int i = 0; i < ignoreBetween.Length; i++) 
            nest.Add(i, 0);

        int result = -1;

        for (int i = 0; i < s.Length; i ++) {
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (s[i] == ignoreBetween[j].Item1)
                    nest[j] ++;
                else if (s[i] == ignoreBetween[j].Item2) 
                {
                    nest[j] --;
                    if (nest[j] < 0)
                        nest[j] = 0;
                }
            }

            if (s[i] == of && nest.All(x => x.Value == 0))
                result = i;
        }

        return result;
    }

    public static bool Contains(this string s, char contain, params (char, char)[] ignoreBetween) 
    {
        Dictionary<int, int> nest = new Dictionary<int, int>();

        for (int i = 0; i < ignoreBetween.Length; i++) 
            nest.Add(i, 0);

        for (int i = 0; i < s.Length; i ++) {
            for (int j = 0; j < ignoreBetween.Length; j++) 
            {
                if (s[i] == ignoreBetween[j].Item1)
                    nest[j] ++;
                else if (s[i] == ignoreBetween[j].Item2) 
                {
                    nest[j] --;
                    if (nest[j] < 0)
                        nest[j] = 0;
                }
            }

            if (s[i] == contain && nest.All(x => x.Value == 0))
                return true;
        }

        return false;
    }

    public static string Aggregate(this IEnumerable<string> s) => 
        s.Aggregate((a, b) => a + b);
    public static string Aggregate(this IEnumerable<char> s) => 
        s.Select(x => x.ToString()).Aggregate();

    public static Vector2Int nearestOrthogonal(Vector2 v) =>
        Vector2Int.RoundToInt((Mathf.Abs(v.x) > Mathf.Abs(v.y)? Mathf.Sign(v.x) : 0, Mathf.Abs(v.y) > Mathf.Abs(v.x)? Mathf.Sign(v.y) : 0).v());

    public static int FirstAvailableIndex<TValue>(this IDictionary<int, TValue> dict, params int[] indices) {
        int i = 0;

        while (indices.Contains(i) || dict.ContainsKey(i))
            i ++;

        return i;
    }

    public static TaskAwaiter GetAwaiter(this TimeSpan span) => 
        Task.Delay(span).GetAwaiter();

    public static TimeSpan Seconds(this double i) => 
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

public class BinaryTree<T> 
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
        new T[]{content} : branch0?.GetLeavesEnumerable().Union(branch1?.GetLeavesEnumerable());

    public IEnumerable<IEnumerable<int>> GetLeavesIdEnumerable(IEnumerable<int> path) =>
        branch0 is null && branch1 is null? new int[][]{path.ToArray()} : 
        branch0.GetLeavesIdEnumerable(path.Append(0)).Union(branch1?.GetLeavesIdEnumerable(path.Append(1)));
    public IEnumerable<IEnumerable<int>> GetLeavesIdEnumerable() =>
        GetLeavesIdEnumerable(new int[0]);
}

[System.Serializable]
public class Wrapper<T> 
{
    public T content;

    public Wrapper(T content) => 
        this.content = content is null? throw new ArgumentNullException("content was null") : content;

    public override string ToString() =>
        $"w<{content}>";
}