using UnityEngine;
using System.Collections.Generic;
using System;
using portalBan;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

public sealed class TileRendererGame : TileRenderer // mark some as static
{
    public override async Task Anim(Movement m, int time, float inflation = 1, string layer = "anim", int detail = 16) 
    {
        Vector2 dir = -m.end.dir, scale = (1 + .5f * (inflation * Mathf.Abs(dir.x) - .5f), 1 + .5f * (inflation * Mathf.Abs(dir.y) - .5f)).v();
        Vector3 Pos = m.end.pos * 4 + (2, 2, 0).v(), Next = m.end.next.pos * 4 + (2, 2, 0).v();

        Transform transform = this.transform;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        void squish(int i, bool start) 
        {
            transform.localScale = start? Vector2.Lerp((1, 1).v(), scale, i / (detail / 2f)) : Vector2.Lerp(scale, (1, 1).v(), i / (detail / 2f));
            transform.position = Vector3.Lerp(Pos, Next, (start? 0 : .5f) + i / (float) detail);
        }

        StartCoroutine(PlayerEyeAnim.TweenTo(player.transform, m.end.dir.V2() * .5f, .5f));

        foreach (Renderer s in renderers)
            s.sortingLayerName = layer;

        for (int i = 1; i < detail / 2 + 1; i ++) 
        {
            squish(i, true);

            await Mathf.FloorToInt(time / (detail / 2f)).Milliseconds();
        }
        for (int i = 1; i < detail / 2 + 1; i ++) 
        {
            squish(i, false);

            await Mathf.FloorToInt(time / (detail / 2f)).Milliseconds();
        }

        foreach (Renderer s in renderers)
            s.sortingLayerName = "default";
    }

    protected override IEnumerator _idle()
    {
        yield return new WaitForSeconds(1);

        yield return StartCoroutine(PlayerEyeAnim.TweenTo(player.transform, (0, 0).v()));

        while (true)
        {
            yield return new WaitForSeconds(20);

            if (player == null)
                yield break;

            yield return StartCoroutine(PlayerEyeAnim.RandomAnim() (player.transform));
        }
    }

    public override async Task Fade(int time, int detail = 20) 
    { 
        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        LineRenderer[] lineRenderers = GetComponentsInChildren<LineRenderer>();

        cancel = false;

        for (int i = detail - 1; i >= 0; i--) 
        {
            foreach (SpriteRenderer r in spriteRenderers)
                r.color = new Color(r.color.r, r.color.g, r.color.b, i / (float) detail);
            foreach (LineRenderer r in lineRenderers)
                r.startColor = r.endColor = new Color(r.startColor.r, r.startColor.g, r.startColor.b, i / (float) detail);

            if (cancel)
                break;

            await Mathf.RoundToInt(time / (float)detail).Milliseconds();
        }

        foreach (SpriteRenderer r in spriteRenderers)
            r.color = new Color(r.color.r, r.color.g, r.color.b, 1);
        foreach (LineRenderer r in lineRenderers)
            r.startColor = r.endColor = new Color(r.startColor.r, r.startColor.g, r.startColor.b, 1);
    }
}
