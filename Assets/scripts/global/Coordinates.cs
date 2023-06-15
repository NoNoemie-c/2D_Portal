using UnityEngine;
using UnityEngine.InputSystem;

public static class Coords
{
    private static float _lastMousePosUpdateTime;
    private static Vector3 _mousePos;
    public static Vector3 MousePos { get {
        if (_lastMousePosUpdateTime != Time.time)
            _mousePos = UnityExtensions.MainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()).V2();

        _lastMousePosUpdateTime = Time.time;

        return _mousePos;
    } }

    private static float _lastLevelMousePosUpdateTime;
    private static Vector2Int _levelMousePos;
    public static Vector2Int LevelMousePos { get {
        if (_lastLevelMousePosUpdateTime != Time.time)
            _levelMousePos = WorldToLevel(MousePos);
            
        _lastLevelMousePosUpdateTime = Time.time;

        return _levelMousePos;
    } }

    public static Vector3 LevelToWorld(Vector2Int v) =>
        v.V3() * 4 + (2, 2, 0).v();
    
    public static Vector2Int WorldToLevel(Vector3 v) => 
        Vector2Int.RoundToInt(v / 4 - (.5f, .5f, 0).v());

    public static Vector2 WorldToLevelFloat(Vector3 v) => 
        v / 4 - (.5f, .5f, 0).v();

    public static Vector2Int[] Dirs = {(0, 1).v(), (1, 0).v(), (0, -1).v(), (-1, 0).v()};
}