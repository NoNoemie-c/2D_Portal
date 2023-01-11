using UnityEngine;
using System.Collections.Generic;
using System;
using portalBan;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

public class TileRenderer : MonoBehaviour 
{
    protected SpriteRenderer player;
    private LineRenderer edge;
    private Dictionary<Vector2Int, TileRendererObjects> objs;

    [NonSerialized] public bool cancel;

    private readonly struct TileRendererObjects 
    {
        public readonly SpriteRenderer portalable, pushable, pullable, portal;
        public readonly ParticleSystem portalPS;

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
            getObjs(UnityExtensions.Directions[i], transform.Find(str[i]));

        if (transform.Find("all") == null)
            throw new ArgumentNullException("Invalid t");

        getObjs((0, 0).v(), transform.Find("all"));
    }

    public void Render(Dictionary<int, Tile> t, in UnderTile u, in Vector2Int pos)
    {
        Clear(t.Count != 0, u);

        if (t.Count == 0)
            return;

        if (t.Any(x => x.Value.isPlayer))
            StartCoroutine(_idle());

        if (t.Count == 1)
        {
            RenderTile(t[0], t, u, pos);

            return;
        }

        Loop(t, u, pos);
    }

    private async Task Loop(Dictionary<int, Tile> t, UnderTile u, Vector2Int pos)
    {
        while (true)
            foreach (Tile v in t.Values)
            {
                RenderTile(v, t, u, pos);

                await 1.Seconds();

                if (player == null)
                    return;
            }
    }


    protected virtual IEnumerator _idle() { yield break; }

    public void RenderTile(in Tile t, Dictionary<int, Tile> T, in UnderTile u, in Vector2Int pos) 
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

        foreach (Vector2Int v in UnityExtensions.Directions) 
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

        edge.startColor = edge.endColor = (u.IsSatisfied(T.Values.ToArray()) && (u.IsGoal || u.IsPlayerGoal))? new Color(1, 1, 0) : Color.black;
        edge.sortingOrder = (u.IsGoal || u.IsPlayerGoal)? 2 : 1;
    }

    public void Clear(bool isNotEmpty, in UnderTile u) 
    {
        edge.enabled = isNotEmpty;
        player.enabled = false;

        objs[(0, 0).v()].portalable.enabled = objs[(0, 0).v()].pushable.enabled = objs[(0, 0).v()].pullable.enabled = false;
            
        foreach (Vector2Int v in UnityExtensions.Directions) 
        {
            ParticleSystem.MainModule m = objs[v].portalPS.main;
            ParticleSystem.EmissionModule E = objs[v].portalPS.emission;
            E.enabled = objs[v].portal.enabled = objs[v].portalable.enabled = objs[v].pushable.enabled = objs[v].pullable.enabled = false;
        }

        edge.startColor = edge.endColor = Color.black;
        edge.sortingOrder = 1;
    }
}
