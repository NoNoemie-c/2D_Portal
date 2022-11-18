using UnityEngine;
using System.Collections.Generic;
using System;
using portalBan;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

public class TileRenderer : MonoBehaviour 
{
    private SpriteRenderer player;
    private LineRenderer edge;
    private Dictionary<Vector2Int, TileRendererObjects> objs;

    [NonSerialized] public bool cancel;

    private struct TileRendererObjects 
    {
        public SpriteRenderer portalable, pushable, pullable, portal;
        public ParticleSystem portalPS;

        public TileRendererObjects(SpriteRenderer portalable, SpriteRenderer pushable, SpriteRenderer pullable, SpriteRenderer portal, ParticleSystem portalPS) =>
            (this.portalable, this.pushable, this.pullable, this.portal, this.portalPS) = (portalable, pushable, pullable, portal, portalPS);
    }

    public void Awake() 
    {
        objs = new Dictionary<Vector2Int, TileRendererObjects>();

        player = transform.Find("player").GetComponent<SpriteRenderer>();
        edge = transform.Find("edge").GetComponent<LineRenderer>();

        void getObjs(Vector2Int v, Transform t) =>
            objs.Add(v, new TileRendererObjects(t.Find("portalable").GetComponent<SpriteRenderer>(), 
            t.Find("pushable").GetComponent<SpriteRenderer>(), t.Find("pullable").GetComponent<SpriteRenderer>(),
            t.Find("portal").GetComponent<SpriteRenderer>(), t.Find("portal/particles").GetComponent<ParticleSystem>()));
        
        string[] str = {"01", "10", "0-1", "-10"};
        for (int i = 0; i < 4; i++)
            getObjs(meta.Directions[i], transform.Find(str[i]));

        if (transform.Find("all") == null)
            throw new ArgumentNullException("Invalid t");

        getObjs((0, 0).v(), transform.Find("all"));
    }

    public async void Anim(Movement m, int time, float inflation = 1, string layer = "anim", int detail = 16) 
    {
        Vector2 dir = -m.end.dir, scale = (1 + .5f * (inflation * Mathf.Abs(dir.x) - .5f), 1 + .5f * (inflation * Mathf.Abs(dir.y) - .5f)).v();
        Vector3 Pos = m.end.pos * 4 + (2, 2, 0).v(), Next = m.end.next.pos * 4 + (2, 2, 0).v();

        foreach (Renderer s in GetComponentsInChildren<Renderer>())
            s.sortingLayerName = layer;

        for (int i = 1; i < detail / 2 + 1; i ++) 
        {
            transform.Do(x => 
            {
                x.localScale = Vector2.Lerp((1, 1).v(), scale, i / (detail / 2f));
                x.position = Vector3.Lerp(Pos, Next, i / (float) detail);
            });

            await Mathf.RoundToInt(time / (detail / 2f)).Milliseconds();
        }
        for (int i = 1; i < detail / 2 + 1; i ++) 
        {
            transform.Do(x => 
            {
                x.localScale = Vector2.Lerp(scale, (1, 1).v(), i / (detail / 2f));
                x.position = Vector3.Lerp(Pos, Next, .5f + i / (float) detail);
            });

            await Mathf.RoundToInt(time / (detail / 2f)).Milliseconds();
        }

        foreach (Renderer s in GetComponentsInChildren<Renderer>())
            s.sortingLayerName = "default";
    }

    public async Task Fade(int time, int detail = 20) 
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

    public async void Render(Dictionary<int, Tile> t, UnderTile u, Vector2Int pos) 
    { 
        Clear(t, u);

        if (t.Count == 0) 
            return;
        
        if (t.Count == 1) 
        {
            RenderTile(t[0], t, u, pos);

            return;
        }

        while (true)
            foreach (Tile v in t.Values) 
            {
                RenderTile(v, t, u, pos);

                await 1.Seconds();

                if (player is null)
                    return;
            }
    }

    public void RenderTile(Tile t, Dictionary<int, Tile> T, UnderTile u, Vector2Int pos) 
    {
        player.enabled = t.isPlayer;

        bool[] all = t.faces.Values.Select(x => x.IsPortalable).ToArray();
        bool allPortalableIfSame = all.First(),
            allSamePortalability = all.GroupBy(x => x).Count() == 1;

        all = t.faces.Values.Select(x => x.IsEnterable).ToArray();
        bool allEnterableIfSame = all.First(),
            allSameEnterability = all.GroupBy(x => x).Count() == 1;

        all = t.faces.Values.Select(x => x.IsPushable).ToArray();
        bool allPushableIfSame = all.First(),
            allSamePushability = all.GroupBy(x => x).Count() == 1;

        all = t.faces.Values.Select(x => x.IsPullable).ToArray();
        bool allPullableIfSame = all.First(),
            allSamePullability = all.GroupBy(x => x).Count() == 1;

        if (allSameEnterability)
            objs[(0, 0).v()].portalable.enabled = !allEnterableIfSame;
        if (allSamePortalability)
            objs[(0, 0).v()].portalable.color = allPortalableIfSame? Color.white: Color.black;
        else if (!allSameEnterability)
            objs[(0, 0).v()].portalable.enabled = false;
        if (allSamePushability)
            objs[(0, 0).v()].pushable.enabled = allPushableIfSame;
        else
            objs[(0, 0).v()].pushable.enabled = false;
        if (allSamePullability)
            objs[(0, 0).v()].pullable.enabled = allPullableIfSame;
        else
            objs[(0, 0).v()].pullable.enabled = false;

        foreach (Vector2Int v in meta.Directions) 
        {
            if (!allSameEnterability)
                objs[v].portalable.enabled = !t.faces[v].IsEnterable;
            if (!allSamePortalability) 
                objs[v].portalable.color = t.faces[v].IsPortalable? Color.white: Color.black;
            else if (allSameEnterability)
                objs[v].portalable.enabled = false;
            if (!allSamePushability)
                objs[v].pushable.enabled = t.faces[v].IsPushable;
            else
                objs[v].pushable.enabled = false;
            if (!allSamePullability)
                objs[v].pullable.enabled = t.faces[v].IsPullable;
            else 
                objs[v].pullable.enabled = false;

            ParticleSystem.MainModule m = objs[v].portalPS.main;
            ParticleSystem.EmissionModule E = objs[v].portalPS.emission;
            if (t.faces[v].CurrentPortal.type == 0 || Main.DontShow.Contains((pos, v))) 
            {
                E.enabled = false;
                objs[v].portal.enabled = false;
            } 
            else 
            {
                E.enabled = true;
                objs[v].portal.enabled = true;
                m.startColor = objs[v].portal.color = Main.portals[t.faces[v].CurrentPortal.type].color;
            }
        }

        edge.startColor = edge.endColor = (u.isSatisfied(T.Select(x => x.Value).ToList()) && (u.IsGoal || u.IsPlayerGoal))? new Color(1, 1, 0) : Color.black;
        edge.sortingOrder = (u.IsGoal || u.IsPlayerGoal)? 2 : 1;
    }

    public void Clear(Dictionary<int, Tile> t, UnderTile u) 
    {
        edge.enabled = t.Count != 0;
        player.enabled = false;

        objs[(0, 0).v()].portalable.enabled = objs[(0, 0).v()].pushable.enabled = objs[(0, 0).v()].pullable.enabled = false;
            
        foreach (Vector2Int v in meta.Directions) 
        {
            ParticleSystem.MainModule m = objs[v].portalPS.main;
            ParticleSystem.EmissionModule E = objs[v].portalPS.emission;
            E.enabled = objs[v].portal.enabled = objs[v].portalable.enabled = objs[v].pushable.enabled = objs[v].pullable.enabled = false;
        }

        edge.startColor = edge.endColor = Color.black;
        edge.sortingOrder = 1;
    }
}
