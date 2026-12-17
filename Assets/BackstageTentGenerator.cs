using UnityEngine;

public class CarpaGenerator : MonoBehaviour
{
    [Header("Dimensiones")]
    public float largo = 10f;
    public float ancho = 6f;
    public float alturaAlero = 2.6f;
    public float alturaCumbrera = 1.3f;

    [Header("Estructura")]
    public float separacionPorticos = 2.5f;
    public float diametroTubo = 0.08f;
    public bool generarCorreas = true;

    [Header("Lona")]
    public bool paredesLaterales = true;
    public bool paredFrontal = false;
    public bool paredTrasera = true;
    public float anchoPuerta = 2.0f;

    [Header("Materiales")]
    public Material materialTubo;
    public Material materialLonaTecho;
    public Material materialLonaPared;

    [ContextMenu("Generar Carpa")]
    public void GenerarCarpa()
    {
        Transform viejo = transform.Find("Carpa");
        if (viejo != null)
        {
            if (Application.isPlaying) Destroy(viejo.gameObject); else DestroyImmediate(viejo.gameObject);
        }

        GameObject raiz = new GameObject("Carpa");
        raiz.tag = "SectorEstadio";
        raiz.transform.SetParent(transform, false);
        Transform p = raiz.transform;

        float ml = largo / 2f, ma = ancho / 2f;
        float yC = alturaAlero + alturaCumbrera;

        int n = Mathf.Max(2, Mathf.RoundToInt(largo / separacionPorticos) + 1);
        float paso = largo / (n - 1);

        // Porticos transversales
        for (int i = 0; i < n; i++)
        {
            float x = -ml + i * paso;

            foreach (float z in new[] { -ma, ma })
            {
                Tubo(p, "Columna", new Vector3(x, 0f, z), new Vector3(x, alturaAlero, z));
                Tubo(p, "Cabio", new Vector3(x, alturaAlero, z), new Vector3(x, yC, 0f));
            }
        }

        // Correas longitudinales: cumbrera y los dos aleros
        if (generarCorreas)
        {
            Tubo(p, "Cumbrera", new Vector3(-ml, yC, 0f), new Vector3(ml, yC, 0f));

            foreach (float z in new[] { -ma, ma })
                Tubo(p, "Alero", new Vector3(-ml, alturaAlero, z), new Vector3(ml, alturaAlero, z));
        }

        // Faldones del techo
        foreach (float z in new[] { -ma, ma })
            Pano(p, "Lona_Techo",
                 new Vector3(-ml, alturaAlero, z), new Vector3(ml, alturaAlero, z),
                 new Vector3(-ml, yC, 0f), new Vector3(ml, yC, 0f),
                 materialLonaTecho);

        // Paredes laterales
        if (paredesLaterales)
            foreach (float z in new[] { -ma, ma })
                Pano(p, "Lona_Lateral",
                     new Vector3(-ml, 0f, z), new Vector3(ml, 0f, z),
                     new Vector3(-ml, alturaAlero, z), new Vector3(ml, alturaAlero, z),
                     materialLonaPared);

        // Testeros
        if (paredTrasera) Testero(p, -ml, ma, yC, false);
        if (paredFrontal) Testero(p, ml, ma, yC, true);
    }

    void Testero(Transform p, float x, float ma, float yC, bool conPuerta)
    {
        // Triangulo superior, siempre entero
        Triangulo(p, "Lona_Testero_Triangulo",
                  new Vector3(x, alturaAlero, -ma),
                  new Vector3(x, alturaAlero, ma),
                  new Vector3(x, yC, 0f),
                  materialLonaPared);

        if (!conPuerta)
        {
            Pano(p, "Lona_Testero",
                 new Vector3(x, 0f, -ma), new Vector3(x, 0f, ma),
                 new Vector3(x, alturaAlero, -ma), new Vector3(x, alturaAlero, ma),
                 materialLonaPared);
            return;
        }

        float mp = anchoPuerta / 2f;

        Pano(p, "Lona_Testero",
             new Vector3(x, 0f, -ma), new Vector3(x, 0f, -mp),
             new Vector3(x, alturaAlero, -ma), new Vector3(x, alturaAlero, -mp),
             materialLonaPared);

        Pano(p, "Lona_Testero",
             new Vector3(x, 0f, mp), new Vector3(x, 0f, ma),
             new Vector3(x, alturaAlero, mp), new Vector3(x, alturaAlero, ma),
             materialLonaPared);
    }

    void Pano(Transform padre, string nombre, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Material mat)
    {
        if (mat == null) return;

        Mesh m = new Mesh();
        m.vertices = new[] { a, b, c, d };
        m.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        m.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        m.RecalculateNormals();

        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.AddComponent<MeshFilter>().mesh = m;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
    }

    void Triangulo(Transform padre, string nombre, Vector3 a, Vector3 b, Vector3 c, Material mat)
    {
        if (mat == null) return;

        Mesh m = new Mesh();
        m.vertices = new[] { a, b, c };
        m.uv = new[] { Vector2.zero, Vector2.right, new Vector2(0.5f, 1f) };
        m.triangles = new[] { 0, 1, 2 };
        m.RecalculateNormals();

        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.AddComponent<MeshFilter>().mesh = m;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
    }

    void Tubo(Transform padre, string nombre, Vector3 a, Vector3 b)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.localPosition = (a + b) / 2f;
        c.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
        c.transform.localScale = new Vector3(diametroTubo, Vector3.Distance(a, b) / 2f, diametroTubo);
        if (materialTubo != null) c.GetComponent<Renderer>().sharedMaterial = materialTubo;

        Collider col = c.GetComponent<Collider>();
        if (col != null) { if (Application.isPlaying) Destroy(col); else DestroyImmediate(col); }
    }

    public void Start()
    {
        GenerarCarpa();
    }

}