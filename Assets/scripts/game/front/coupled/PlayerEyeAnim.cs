using System.Threading.Tasks;
using portalBan;
using UnityEngine;

public class PlayerEyeAnim
{
    public delegate Task Anim(Transform t);
    public Anim Play;

    public PlayerEyeAnim(Anim play) =>
        Play = play;

    public static async Task TweenTo(Transform t, Vector2 pos, float speed = .3f, int delta = 20, float minDeltaSquared = .01f)
    {
        if (t == null)
            return;

        while ((t.localPosition.V2() - pos).sqrMagnitude > minDeltaSquared)
        {
            t.localPosition += ((pos - t.localPosition.V2()) * speed).V3();

            await delta.Milliseconds();

            if (t == null)
                return;
        }

        t.localPosition = pos;
    }

    public static PlayerEyeAnim RandomAnim() =>
        Random.Range(0, 7) switch
        {
            0 => Blink,
            1 => LookRandomly,
            2 => LookRandomlyQuick,
            3 => Panik,
            4 => Circle,
            5 => LookAtGoal,
            6 => WaitRandom,
            _ => throw new System.Exception("RandomAnim index out of range")
        };


    public static PlayerEyeAnim WaitRandom = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        await Random.Range(0, 2000).Seconds();
    });
    public static PlayerEyeAnim Blink = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        Vector3 closingDelta = (t.localScale.x, -.1f, 0).v(), openingDelta = (t.localScale.x, .1f, 0).v();
        for (int _ = 0; _ < 2; _++) 
        {
            for (int i = 0; i < 10; i++)
            {
                t.localScale += closingDelta;
                await 20.Milliseconds();

                if (t == null)
                    return;
            }
            for (int i = 0; i < 10; i++)
            {
                t.localScale += openingDelta;
                await 20.Milliseconds();

                if (t == null)
                    return;
            }
        }
    });

    public static PlayerEyeAnim LookRandomly = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        await TweenTo(t, (Random.Range(-1f, 1), Random.Range(-1f, 1)).v() * .75f);
        await TweenTo(t, (0, 0).v());
    });
    public static PlayerEyeAnim LookRandomlyQuick = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        await TweenTo(t, (Random.Range(-1f, 1), Random.Range(-1f, 1)).v() * .75f, .3f);
        await TweenTo(t, (0, 0).v(), .6f);
    });

    public static PlayerEyeAnim Panik = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        for (int _ = 0; _ < 6; _++)
            await LookRandomlyQuick.Play(t);
    });

    public static PlayerEyeAnim Circle = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;

        int angle = Random.Range(0, 36);
        await TweenTo(t, (0, .5f).v().Rotate(angle * 10));

        for (int i = 0; i < 36; i++)
            await TweenTo(t, (0, .5f).v().Rotate((angle + i) * 10), .6f);

        await TweenTo(t, (0, 0).v());
    });

    public static PlayerEyeAnim LookAtGoal = new PlayerEyeAnim(async t =>
    {
        if (t == null)
            return;
        
        Vector2 dir = (Coords.LevelToWorld(Main.GetRandomPlayerGoal()) - t.position).normalized * .75f;

        if (dir == (-1, -1).v())
            return;

        await TweenTo(t, dir);
        await 5.Seconds();
        if (t == null)
            return;
        await TweenTo(t, (0, 0).v());
    });
}