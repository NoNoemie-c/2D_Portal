using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using portalBan;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.SceneManagement;
using sfx;

public sealed class controller : MonoBehaviour
{
    private static MainControls controls;

    [SerializeField] private float baseUndoSpeed, baseRedoSpeed, baseMoveSpeed, basePickSpeed;
    private float undoSpeed, redoSpeed, moveSpeed, pickSpeed, undoPos, redoPos, movePos, pickPos;

    [SerializeField] private Transform select, winTxt;

    public static GameObject portalSelectPrefab;

    private Portal[] prevEquiped;

    [SerializeField] private LvlPopup lvlPopup;

    private bool wasHorizontalPressedFirst;

    public static bool mobileCam = false;

    public void Awake() 
    {
        portalSelectPrefab = Resources.Load<GameObject>("prefabs/portal");

        controls = new MainControls();
        controls.Enable(); 
        controls.keyboard.Do(x =>
        {
            x.reset.performed += ctx => 
                reset();
            x.undo.performed += ctx => 
                undo();
            x.redo.performed += ctx => 
                redo();
            x.back.performed += ctx => 
            {
                if (maps.instance.temp.HasValue) // more like if we're at the root area
                    SceneManager.LoadScene("level editor");
                else 
                    gameSetuper.Back(); // go back to prev area
            };
            x.enter.performed += ctx => 
                Main.OnEnter();
            x.skip.performed += ctx =>
                Main.SkipLvl();
            x.shoot.performed += ctx => 
                shoot(Vector2Int.RoundToInt(ctx.ReadValue<Vector2>()));
        });
           
        prevEquiped = new Portal[]{};

        select.parent.gameObject.SetActive(false);
    }

    private void FixedUpdate() 
    {
        undoPos ++;
        redoPos ++;
        movePos ++;
        pickPos ++;
    }

    public static void Enable() =>
        controls.Enable();

    public static void Disable() =>
        controls.Disable();

    private void Update() 
    {
        bool undoing = controls.keyboard.undo.ReadValue<float>() != 0;
        if (undoing)
            undo();
        else 
            undoSpeed = baseUndoSpeed;

        if (controls.keyboard.redo.ReadValue<float>() != 0 && !undoing)
        {
            redo();
            undoing = true;
        }
        else
            redoSpeed = baseRedoSpeed;

        if (controls.keyboard.movement.ReadValue<Vector2>() != (0, 0f).v() && !undoing)
            move(Vector2Int.RoundToInt(controls.keyboard.movement.ReadValue<Vector2>()));
        else
            moveSpeed = baseMoveSpeed;

        if (controls.keyboard.pickPortal.ReadValue<float>() != 0 && !undoing) 
            pickPortal(-Mathf.RoundToInt(controls.keyboard.pickPortal.ReadValue<float>()));
        else
            pickSpeed = basePickSpeed;
    }

    private void pickPortal(int dir) 
    { 
        if (pickPos < pickSpeed)
            return;

        pickPos = 0;
        pickSpeed --;
        pickSpeed = Mathf.Max(pickSpeed, 5);

        Main.selectedPortal += dir;
        if (Main.equiped.Count != 0)
        {
            Main.selectedPortal %= Main.equiped.Count;
            while (Main.selectedPortal < 0)
                Main.selectedPortal += Main.equiped.Count;
        }

        print(Main.selectedPortal);
    }

    private void move(Vector2Int dir) 
    { 
        if (movePos < moveSpeed)
            return;

        movePos = 0;
        moveSpeed --;
        moveSpeed = Mathf.Max(moveSpeed, 5);

        if (dir.x * dir.y != 0)
        {
            if (wasHorizontalPressedFirst)
                dir.x = 0;
            else
                dir.y = 0;
        } else
            wasHorizontalPressedFirst = dir.x != 0;

        Main.OnPlayerMove(dir);

        winTxt.gameObject.SetActive(Main.canWin);

        if (!Main.equiped.SequenceEqual(prevEquiped)) 
        {
            select.localPosition = (Main.selectedPortal * 100, -100, 0).v();
            select.parent.gameObject.SetActive(Main.equiped.Count != 0);
            foreach(Transform m in select.parent.GetComponentsInChildren<Transform>())
                if (m.name != "select" && m.name != "selectportal")
                    Destroy(m.gameObject);

            for (int i = 0; i < Main.equiped.Count; i++) 
            {
                Image img = Instantiate(portalSelectPrefab, (0, 0, 0f).v(), Quaternion.identity, select.parent).GetComponent<Image>();// tween the portals menu in
                img.transform.localPosition = (i * 100, 0, 0).v();
                img.color = Main.portals[Main.equiped[i].type].color;
                
                img.enabled = true;
            }

            prevEquiped = Main.equiped.ToArray();
        }

        var players = Main.GetPlayers().Select(x => x.V2()).ToArray();

        if (mobileCam)
            UnityExtensions.MainCamera.transform.position = players.Select( Coords.LevelToWorld ).Sum() / players.Length;

        Vector2Int pos = players.First();
        int id = Main.underGrid[pos.x, pos.y].lvlId;
        lvlPopup.gameObject.SetActive(false);
        if (id > 0)
        {
            Area area = Main.map.currentFloor.Value.areas[id];

            lvlPopup.transform.position = Coords.LevelToWorld(pos) + (0, 6, 0).v();
            lvlPopup.Completion.enabled = area.completed;
            lvlPopup.Name.text = area.name;
            var subAreas = Main.map.Get(Main.map.currentId + 1).GetSubAreas(area);
            lvlPopup.SubAreaCompletion.text = $"{subAreas.Where(x => x.completed).Count()}/{subAreas.Count}";

            lvlPopup.gameObject.SetActive(true);
        }
    }

    private void shoot(in Vector2Int dir)
    {
        if (Main.equiped.Count == 0 || dir.x * dir.y != 0) 
            return;

        if (Main.OnPlayerShoot(dir, Main.equiped[Main.selectedPortal]))
            Main.equiped.RemoveAt(Main.selectedPortal);

        if (Main.equiped.Count != 0)
            Main.selectedPortal %= Main.equiped.Count;
    }

    private void reset()
    {
        Main.reset();

        winTxt.gameObject.SetActive(Main.canWin);
    }

    private void undo() 
    {
        if (undoPos < undoSpeed)
            return;

        undoPos = 0;
        undoSpeed --;
        undoSpeed = Mathf.Max(undoSpeed, 4);

        Main.undo();

        winTxt.gameObject.SetActive(Main.canWin);
    }

    private void redo() 
    {
        if (redoPos < redoSpeed)
            return;

        redoPos = 0;
        redoSpeed --;
        redoSpeed = Mathf.Max(redoSpeed, 3);
        
        Main.redo();

        winTxt.gameObject.SetActive(Main.canWin);
    }
}
