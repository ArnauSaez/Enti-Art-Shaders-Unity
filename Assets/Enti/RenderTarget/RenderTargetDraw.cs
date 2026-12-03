using UnityEngine;

public class RenderTargetDraw : MonoBehaviour
{
   
    public CustomRenderTexture Tex;
    public int tile;
    public Color color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Tex.material.SetInt("_Tile", tile);
        Tex.material.SetColor("_Color", color);
    }

    
}
