using System;
using System.Collections;
using System.Threading.Tasks;
using portalBan;
using UnityEngine;

public static class PlayerEyeAnim
{
    public static MonoBehaviour _coroutiner;
    
    public static IEnumerator TweenTo(Transform t, Vector2 pos, float speed = .3f, float delta = .02f, float minDeltaSquared = .01f)
    {
        if (t == null)
            yield break;

        while ((t.localPosition.V2() - pos).sqrMagnitude > minDeltaSquared)
        {
            t.localPosition += ((pos - t.localPosition.V2()) * speed).V3();

            yield return new WaitForSeconds(delta);

            if (t == null)
                yield break;
        }

        t.localPosition = pos;
    }

    public static Func<Transform, IEnumerator> RandomAnim() =>
        UnityEngine.Random.Range(0, 7) switch
        {
            0 => Blink,
            1 => LookRandomly,
            2 => LookRandomlyQuick,
            3 => Panik,
            4 => Circle,
            5 => LookAtGoal,
            6 => WaitRandom,
            _ => throw new UnreachableException("RandomAnim index out of range")
        };

    private static IEnumerator WaitRandom(Transform t)
    {
        //Debug.Log("Wait random");
        if (t == null)
            yield break;

        yield return new WaitForSeconds(UnityEngine.Random.Range(0, 3f));
    }
    private static IEnumerator Blink(Transform t)
    {
        //Debug.Log("Blink");
        if (t == null)
            yield break;

        Vector3 closingDelta = (0f, -.2f, 0).v(), openingDelta = (0f, .2f, 0).v();
        for (int _ = 0; _ < 2; _++) 
        {
            for (int i = 0; i < 10; i++)
            {
                t.localScale += closingDelta;
                yield return new WaitForSeconds(.02f);

                if (t == null)
                    yield break;
            }
            yield return new WaitForSeconds(.5f);
            for (int i = 0; i < 10; i++)
            {
                t.localScale += openingDelta;
                yield return new WaitForSeconds(.02f);

                if (t == null)
                    yield break;
            }
        }
    }

    private static IEnumerator LookRandomly(Transform t)
    {
        //Debug.Log("Look randomly");
        if (t == null)
            yield break;

        yield return _coroutiner.StartCoroutine(TweenTo(t, (UnityEngine.Random.Range(-1f, 1), UnityEngine.Random.Range(-1f, 1)).v().normalized * .75f));
        yield return new WaitForSeconds(3);
        yield return _coroutiner.StartCoroutine(TweenTo(t, (0, 0).v()));
    }
    private static IEnumerator LookRandomlyQuick(Transform t)
    {
        //Debug.Log("Look randomly quick");
        if (t == null)
            yield break;

        yield return _coroutiner.StartCoroutine(TweenTo(t, (UnityEngine.Random.Range(-1f, 1), UnityEngine.Random.Range(-1f, 1)).v().normalized * .75f, .3f));
        yield return _coroutiner.StartCoroutine(TweenTo(t, (0, 0).v(), .6f));
    }

    private static IEnumerator Panik(Transform t)
    {
        //Debug.Log("panik");
        if (t == null)
            yield break;

        for (int _ = 0; _ < 10; _++)
            yield return _coroutiner.StartCoroutine(LookRandomlyQuick(t));
    }

    private static IEnumerator Circle(Transform t)
    {
        //Debug.Log("circle");
        if (t == null)
            yield break;

        int angle = UnityEngine.Random.Range(0, 36);
        yield return _coroutiner.StartCoroutine(TweenTo(t, (0, .5f).v().Rotate(angle * 10)));

        for (int i = 0; i < 36; i++)
            yield return _coroutiner.StartCoroutine(TweenTo(t, (0, .5f).v().Rotate((angle + i) * 10), .3f));

        yield return _coroutiner.StartCoroutine(TweenTo(t, (0, 0).v()));
    }

    private static IEnumerator LookAtGoal(Transform t)
    {
        //Debug.Log("LookAtGoal");
        if (t == null)
            yield break;
        
        Vector2 dir = (Coords.LevelToWorld(Main.GetRandomPlayerGoal()) - t.position).normalized * .75f;

        if (dir.x < 0)
            yield break;

        yield return _coroutiner.StartCoroutine(TweenTo(t, dir));
        yield return new WaitForSeconds(5);
        if (t == null)
            yield break;
        yield return _coroutiner.StartCoroutine(TweenTo(t, (0, 0).v()));
    }
}