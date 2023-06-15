using UnityEngine;
using System.Collections.Generic;
using System;
using portalBan;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;

public class TileRenderer : MonoBehaviour 
{
    protected SpriteRenderer player;
    private LineRenderer edge;
    private TileRendererObjects[] objs;
    private TileRendererObjects middle;
    
    [NonSerialized] public bool cancel;

    private CancellationTokenSource loopToken;

    private readonly struct TileRendererObjects 
    {
        public readonly SpriteRenderer portalable, pushable, pullable, portal;
        public readonly ParticleSystem portalPS;

        public TileRendererObjects(SpriteRenderer portalable, SpriteRenderer pushable, SpriteRenderer pullable, SpriteRenderer portal, ParticleSystem portalPS) =>
            (this.portalable, this.pushable, this.pullable, this.portal, this.portalPS) = (portalable, pushable, pullable, portal, portalPS);
    }

    public void Awake() 
    {
        objs = new TileRendererObjects[4];

        player = transform.Find("player").GetComponent<SpriteRenderer>();
        edge = transform.Find("edge").GetComponent<LineRenderer>();

        TileRendererObjects getObjs(Transform t) =>
            new(t.Find("portalable").GetComponent<SpriteRenderer>(), 
            t.Find("pushable").GetComponent<SpriteRenderer>(), t.Find("pullable").GetComponent<SpriteRenderer>(),
            t.Find("portal").GetComponent<SpriteRenderer>(), t.Find("portal/particles").GetComponent<ParticleSystem>());
        
        string[] str = {"01", "10", "0-1", "-10"};
        for (int i = 0; i < 4; i++)
            objs[i] = getObjs(transform.Find(str[i]));

        if (transform.Find("all") == null)
            throw new ArgumentNullException("Invalid t");

       middle = getObjs(transform.Find("all"));
    }

    public void Render(Dictionary<int, Tile> t, in UnderTile u, in Vector2Int pos)
    {
        Clear(t.Count != 0, u);
        StopCoroutine("_idle");
        loopToken?.Cancel();

        if (t.Count == 0)
            return;

        if (t.Any(x => x.Value.isPlayer))
            StartCoroutine(_idle());

        if (t.Count == 1)
        {
            RenderTile(t[0], t, u, pos);

            return;
        }

        loopToken = new();
        Loop(t, u, pos, loopToken.Token);
    }

    private async Task Loop(Dictionary<int, Tile> t, UnderTile u, Vector2Int pos, CancellationToken ct)
    {
        while (true)
            foreach (Tile v in t.Values)
            {
                RenderTile(v, t, u, pos);

                await 1.Seconds();

                if (player == null || ct.IsCancellationRequested)
                    return;
            }
    }

    protected virtual IEnumerator _idle() { yield break; }

    public void RenderTile(in Tile t, Dictionary<int, Tile> dict, in UnderTile u, in Vector2Int pos) 
    {
        player.enabled = t.isPlayer;

        bool allPortalableIfSame = t.faces.Up.IsPortalable,
             allSamePortalability = t.faces.All(x => x.IsPortalable == allPortalableIfSame),
             allPushableIfSame = t.faces.Up.IsPushable,
             allSamePushability = t.faces.All(x => x.IsPushable == allPushableIfSame),
             allPullableIfSame = t.faces.Up.IsPullable,
             allSamePullability = t.faces.All(x => x.IsPullable == allPullableIfSame),
             allSolid = t.faces.All(x => !x.IsEnterable);

        if (allSamePortalability && allSolid) 
        {
            middle.portalable.color = allPortalableIfSame? Color.white: Color.black;
            middle.portalable.enabled = true;
        }
        else 
            middle.portalable.enabled = false;
        if (allSamePushability)
            middle.pushable.enabled = allPushableIfSame;
        else
            middle.pushable.enabled = false;
        if (allSamePullability)
            middle.pullable.enabled = allPullableIfSame;
        else
            middle.pullable.enabled = false;

        for (int i = 0; i < 4; i++) 
        {
            if (!allSolid)
            {
                if (t.faces[i].IsEnterable)
                    objs[i].portalable.enabled = false;
                else
                {
                    objs[i].portalable.color = t.faces[i].IsPortalable? Color.white: Color.black;
                    objs[i].portalable.enabled = true;
                }
            }
            else
            {
                if (!allSamePortalability) 
                {
                    objs[i].portalable.color = t.faces[i].IsPortalable? Color.white: Color.black;
                    objs[i].portalable.enabled = true;
                }
                else
                    objs[i].portalable.enabled = false;
            }
            
            if (!allSamePushability)
                objs[i].pushable.enabled = t.faces[i].IsPushable;
            else
                objs[i].pushable.enabled = false;
            if (!allSamePullability)
                objs[i].pullable.enabled = t.faces[i].IsPullable;
            else 
                objs[i].pullable.enabled = false;

            ParticleSystem.MainModule m = objs[i].portalPS.main;
            ParticleSystem.EmissionModule E = objs[i].portalPS.emission;
            if (t.faces[i].CurrentPortal.type == 0 || Main.DontShow.Contains((pos, Coords.Dirs[i]))) 
            {
                E.enabled = false;
                objs[i].portal.enabled = false;
            } 
            else 
            {
                E.enabled = true;
                objs[i].portal.enabled = true;
                m.startColor = objs[i].portal.color = Main.portals[t.faces[i].CurrentPortal.type].color;
            }
        }

        edge.startColor = edge.endColor = (u.IsSatisfied(dict.Values.ToArray()) && (u.IsGoal || u.IsPlayerGoal))? new Color(1, 1, 0) : Color.black;
        edge.sortingOrder = (u.IsGoal || u.IsPlayerGoal)? 2 : 1;
    }

    public void Clear(bool isNotEmpty, in UnderTile u) 
    {
        edge.enabled = isNotEmpty;
        player.enabled = false;

        middle.portalable.enabled = middle.pushable.enabled = middle.pullable.enabled = false;

        for (int i = 0; i < 4; i++) 
        {
            ParticleSystem.MainModule m = objs[i].portalPS.main;
            ParticleSystem.EmissionModule E = objs[i].portalPS.emission;
            E.enabled = objs[i].portal.enabled = objs[i].portalable.enabled = objs[i].pushable.enabled = objs[i].pullable.enabled = false;
        }

        edge.startColor = edge.endColor = Color.black;
        edge.sortingOrder = 1;
    }

    public virtual async Task Anim(Movement m, int time, float inflation = 1, string layer = "anim", int detail = 16)  
    { await Task.Yield(); throw new UnreachableException("called anim on a non-game tilerenderer"); }

    public virtual async Task Fade(int time, int detail = 20) 
    { await Task.Yield(); throw new UnreachableException("called anim on a non-game tilerenderer"); }
}
