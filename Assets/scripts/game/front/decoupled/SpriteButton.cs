using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
 
[RequireComponent(typeof(Collider2D))]
public sealed class SpriteButton : MonoBehaviour 
{
    public SpriteRenderer targetGraphic;
    public bool interactable = true;
    public ColorBlock colors;
    [Range(0, 1)] public float transitionSpeed = .1f;
    public UnityEvent LeftClickStart, RightClickStart, HoverStart, HoverEnd;
    public UnityEvent<Vector2> LeftClickEnd, RightClickEnd;
    private bool wasHovered, wasLeftClicked, wasRightClicked;
    private float actual;
    private Vector2 mousePosWhenLeftClickStart, mousePosWhenRightClickStart;
    private Color prevCurrent, baseColor, current;

    public void Awake() 
    {
        baseColor = targetGraphic.color; 
        prevCurrent = current = targetGraphic.color = baseColor * colors.normalColor;
        actual = 1;
    }
 
    public void OnLeftClick() 
    {
        if (ContainsMouse())
        {
            mousePosWhenLeftClickStart = Coords.MousePos;
            wasLeftClicked = true;
            LeftClickStart?.Invoke();
        }
    }

    public void OnRightClick() 
    {
        if (ContainsMouse())
        {
            mousePosWhenRightClickStart = Coords.MousePos;
            wasRightClicked = true;
            RightClickStart?.Invoke();
        }
    }

    void Update() 
    {
        if (!interactable) 
        {
            prevCurrent = current = colors.disabledColor;

            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
            OnLeftClick();
        if (Mouse.current.rightButton.wasPressedThisFrame)
            OnRightClick();

        if (ContainsMouse()) 
        {
            if (Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed)
                current = colors.pressedColor;
            else
                current = colors.highlightedColor;

            if (!wasHovered)
            {
                wasHovered = true;
                HoverStart?.Invoke();
            }
        } 
        else 
        {
            if ((Mouse.current.leftButton.isPressed && wasLeftClicked) || (Mouse.current.rightButton.isPressed && wasRightClicked))
                current = colors.pressedColor;
            else
                current = colors.normalColor;

            if (wasHovered) 
            {
                wasHovered = false;
                HoverEnd?.Invoke(); 
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && wasLeftClicked)
        {
            wasLeftClicked = false;
            LeftClickEnd?.Invoke(Coords.MousePos.V2() - mousePosWhenLeftClickStart);
        }
        if (Mouse.current.rightButton.wasReleasedThisFrame && wasRightClicked)
        {
            wasRightClicked = false;
            RightClickEnd?.Invoke(Coords.MousePos.V2() - mousePosWhenRightClickStart);
        }

        prevCurrent = current;
    }

    private void FixedUpdate() 
    {
        actual += transitionSpeed;
        
        if (prevCurrent != current)
            actual = 0;

        actual = Mathf.Min(actual, 1);

        targetGraphic.color = baseColor * Color.Lerp(Color.white, current, actual);
    }

    private bool ContainsMouse() =>
        new Bounds(transform.position, 
        Vector2.Scale(targetGraphic.sprite.bounds.extents.V2(), targetGraphic.transform.lossyScale.V2().Rotate(targetGraphic.transform.eulerAngles.z).Both( Mathf.Abs ) * 2)
        ).Contains(Coords.MousePos) && Physics2D.Raycast(Coords.MousePos, (0, 0).v()).collider?.gameObject == targetGraphic.gameObject;
}