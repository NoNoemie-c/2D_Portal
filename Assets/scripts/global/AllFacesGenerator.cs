using System.IO;
using UnityEngine;
using System;

public sealed class AllMaker {
    public static string resources = "C:/Users/thiba/Documents/unity projects/My project/Assets/Resources";
    public static Color[] clear;
    public const int SIZE = 512;
    
    public static void resize(string path, Color color) {
        path = path.Replace(resources, "").Replace(".png", "");
        Debug.Log(path);
        Texture2D oldTex = Resources.Load<Texture2D>(path);
        Texture2D newTex = new Texture2D(SIZE, SIZE, TextureFormat.RGBA32, false);

        bool isInTriangle(int x, int y) =>
            x > 7;

        for (int x = 0; x < SIZE; x ++)
            for (int y = 0; y < SIZE; y ++)
                newTex.SetPixel(x, y, 
                    isInTriangle(x, y)?
                        color :
                        Color.white       
                );
        
        File.Move(resources + path + ".png", resources + path + " save.png");
        File.WriteAllBytes($"{resources}{path}.png", newTex.EncodeToPNG());
    }
}