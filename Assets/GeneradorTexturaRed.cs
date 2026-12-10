using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GeneradorTexturaRed : MonoBehaviour
{
    [Header("Trama")]
    public int resolucion = 128;
    public int celda = 16;
    public int grosorHilo = 2;

    [Header("Cinta superior")]
    public bool conCinta = true;
    public int altoCinta = 12;

    [Header("Colores")]
    public Color colorHilo = Color.white;
    public Color colorCinta = Color.white;

    public string nombreArchivo = "RedDeportiva";

    [ContextMenu("Generar textura de red")]
    public void GenerarTextura()
    {
        Texture2D tex = new Texture2D(resolucion, resolucion, TextureFormat.RGBA32, false);
        Color vacio = new Color(1f, 1f, 1f, 0f);

        for (int y = 0; y < resolucion; y++)
            for (int x = 0; x < resolucion; x++)
            {
                Color c = vacio;

                if ((x % celda) < grosorHilo || (y % celda) < grosorHilo)
                    c = colorHilo;

                if (conCinta && y >= resolucion - altoCinta)
                    c = colorCinta;

                tex.SetPixel(x, y, c);
            }

        tex.Apply();

#if UNITY_EDITOR
        System.IO.Directory.CreateDirectory("Assets/Textures");
        string ruta = $"Assets/Textures/{nombreArchivo}.png";
        System.IO.File.WriteAllBytes(ruta, tex.EncodeToPNG());
        AssetDatabase.Refresh();
        Debug.Log($"Textura guardada en {ruta}");
#endif
    }
}
