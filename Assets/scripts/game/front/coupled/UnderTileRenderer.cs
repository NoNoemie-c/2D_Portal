using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using portalBan;
using TMPro;
using System.Threading.Tasks;

public sealed class UnderTileRenderer : MonoBehaviour
{
    private SpriteRenderer playerGoal, portal, lvl;
    private LineRenderer goal;
    private TextMeshPro lvlTxt;
    private ParticleSystem portalPS;

    [SerializeField] private Sprite checkmark;

    public void Awake() {
        playerGoal = transform.Find("playerGoal").GetComponent<SpriteRenderer>();
        goal = transform.Find("goal").GetComponent<LineRenderer>();
        portal = transform.Find("portal").GetComponent<SpriteRenderer>();
        portalPS = transform.Find("portal").GetComponentInChildren<ParticleSystem>();
        lvl = transform.Find("lvl").GetComponent<SpriteRenderer>();
        lvlTxt = transform.Find("lvl/lvlTxt").GetComponent<TextMeshPro>();
    }

    public async void Render(UnderTile u, Tile[] t, Vector2Int pos) {
        goal.enabled = u.IsGoal || u.IsPlayerGoal;
        playerGoal.enabled = u.IsPlayerGoal;
        ParticleSystem.MainModule M = portalPS.main;
        lvl.gameObject.SetActive(u.lvlId > 0);
        if (u.lvlId > 0) 
        {
            lvlTxt.text = u.lvlId.ToString();
            if (Main.map.currentFloor.Value.areas[u.lvlId].completed)
            {
                lvl.enabled = false;
                lvl.color = Color.white;
                lvl.sprite = checkmark;
                lvl.enabled = true;
            }
        }
        ParticleSystem.EmissionModule E = portalPS.emission;
        if (u.StartingPortal.type != 0) {
            E.enabled = true;
            M.startColor = portal.color = Main.portals[u.StartingPortal.type].color;
        } else {
            E.enabled = false;
            portal.color = Color.clear;
        }

        if (!u.IsPlayerGoal)
            return;

        float time = 0;
        while (goal != null) {
            if (u.IsSatisfied(t)) {
                time = 0;

                goal.endColor = goal.startColor = playerGoal.color = new Color(.5f, .5f, .5f);
            } else if (Main.playerGoalFlash) {
                time += .05f;
            
                goal.endColor = goal.startColor = playerGoal.color = Color.Lerp(new Color(.5f, .5f, .5f), Color.white, (Mathf.Sin(time) + 1) / 2f);
            }
            
            await .05.Seconds();
        }
    }
}
