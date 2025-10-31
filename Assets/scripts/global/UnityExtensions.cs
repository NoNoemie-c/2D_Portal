using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class UnityExtensions
{
    #region v
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 V3(this Vector2 v) => 
        new Vector3(v.x, v.y, 0);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3Int V3(this Vector2Int v) => 
        new Vector3Int(v.x, v.y, 0);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 V2(this Vector3 v) => 
        new Vector2(v.x, v.y); 
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 V2(this Vector2Int v) => 
        new Vector2(v.x, v.y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2Int V2(this Vector3Int v) => 
        new Vector2Int(v.x, v.y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2Int v(this (int, int) t) => 
        new Vector2Int(t.Item1, t.Item2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3Int v(this (int, int, int) t) => 
        new Vector3Int(t.Item1, t.Item2, t.Item3);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 v(this (float, float) t) => 
        new Vector2(t.Item1, t.Item2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 v(this (int, float, float) t) => 
        new Vector3(t.Item1, t.Item2, t.Item3);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 v(this (float, int, float) t) => 
        new Vector3(t.Item1, t.Item2, t.Item3);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 v(this (float, float, int) t) => 
        new Vector3(t.Item1, t.Item2, t.Item3);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 v(this (int, float) t) => 
        new Vector2(t.Item1, t.Item2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 v(this (int, int, float) t) => 
        new Vector3(t.Item1, t.Item2, t.Item3);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector3 v(this (float, float, float) t) => 
        new Vector3(t.Item1, t.Item2, t.Item3);

    public static Vector2 Both(this Vector2 input, Func<float, float> map) =>
        new Vector2(map(input.x), map(input.y));
    public static Vector2Int Both(this Vector2Int input, Func<int, int> map) =>
        new Vector2Int(map(input.x), map(input.y));

    public static void Deconstruct(this Vector2Int input, out int x, out int y) =>
        (x, y) = (input.x, input.y);

    public static Vector2 Rotate(this Vector2 v, float degrees) =>
        Quaternion.Euler(0, 0, degrees) * v;
    
    public static Vector2Int Abs(this Vector2Int input) =>
        new Vector2Int(Math.Abs(input.x), Math.Abs(input.y));

    public static Vector2Int closestOrthogonal(this Vector2 v) =>
        Vector2Int.RoundToInt((Mathf.Abs(v.x) > Mathf.Abs(v.y)? Mathf.Sign(v.x) : 0, Mathf.Abs(v.y) > Mathf.Abs(v.x)? Mathf.Sign(v.y) : 0).v());

    public static Vector2 Sum(this IEnumerable<Vector2> x) =>
        x.DefaultIfEmpty((0, 0).v()).Aggregate((a, b) => a + b);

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

    public static Vector3 Sum(this IEnumerable<Vector3> list) =>
        list.Aggregate((a, b) => a + b);
    #endregion v

    public static string[] alphanumeric = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f"};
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

    public static Camera MainCamera
    {
        get 
        {
            if (_mainCam == null) // Unity overrides == so to get the correct behaviour, dont use is (it doesn't detect missing ref)
                UpdateCam();

            return _mainCam;
        }
    }
    private static Camera _mainCam;
    public static void UpdateCam() =>
        _mainCam = Camera.main;

    public static float growth(this AnimationCurve anim, float time, float dir = .02f) 
    {
        if (time - dir < 0)
            return anim.Evaluate(time);

        return anim.Evaluate(time) - anim.Evaluate(time - dir);
    }

    public static Transform[] GetChildren(this Transform t) 
    {
        List<Transform> children = new List<Transform>();

        foreach (int i in ..t.childCount)
            children.Add(t);

        return children.ToArray();
    }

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DestroyChildren(this Transform transform)
    {
        for (int i = 0; i < transform.childCount; i ++)
            GameObject.Destroy(transform.GetChild(i).gameObject);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Vector2Int> GetAllIndices<T>(this T[,] array) =>
        Enumerable.Range(0, array.GetLength(0)).SelectMany(x => Enumerable.Range(0, array.GetLength(1)).Select(y => new Vector2Int(x, y)));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool validId<T>(this T[,] array, Vector2Int id) =>
        id.x > -1 && id.y > -1 && id.x < array.GetLength(0) && id.y < array.GetLength(1);

    public static IEnumerable<(Vector2Int i, T x)> ToIEnumerableId<T>(this T[,] a) 
    {
        for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
                yield return ((x, y).v(), a[x, y]);
    }

    public static IEnumerable<T> PrintAll<T>(this IEnumerable<T> L, Func<string, string> decorator) =>
        L.Do(x => Debug.Log(decorator(x.IsEmpty()? "[]" : x.Select(X => X.ToString()).Aggregate())));
    public static IEnumerable<T> PrintAll<T>(this IEnumerable<T> L, Func<T, string> messageSelector, Func<string, string> decorator) =>
        L.Do(x => Debug.Log(decorator(x.IsEmpty()? "[]" : x.Select( messageSelector ).Aggregate((a, b) => a + ", " + b))));

    public static T Print<T>(this T L)
    {
        Debug.Log(L);
        return L;
    }
    public static T Print<T>(this T L, Func<T, string> messageSelector)
    {
        Debug.Log(messageSelector(L));
        return L;
    }

    public static Vector3Int SetZ(this Vector3Int v, int z) =>
        new (v.x, v.y, z);

    public static IEnumerable<Vector2Int> ToSquare(this Vector2Int v, int radius) 
    {
        yield return v - (radius, radius).v();
        yield return v + (-radius, radius).v();
        yield return v + (radius, radius).v();
        yield return v + (radius, -radius).v();
    }
}