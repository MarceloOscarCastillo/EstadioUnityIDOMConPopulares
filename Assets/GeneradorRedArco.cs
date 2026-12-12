using System.Collections.Generic;
using UnityEngine;

public class GeneradorRedArco : MonoBehaviour
{
    [Header("Geometria")]
    public float ancho = 7.32f;
    public Vector3 offsetRed;


    [Tooltip("Perfil lateral en (z, y), desde el travesano hasta el pie trasero. z crece hacia atras.")]
    public List<Vector2> perfilLateral = new List<Vector2>
    {
        new Vector2(0f,   2.44f),
        new Vector2(0.8f, 2.44f),
        new Vector2(2.0f, 1.00f),
        new Vector2(2.0f, 0f)
    };

    [Header("Malla")]
    [Tooltip("Lado del agujero en metros")]
    public float tamanoCelda = 0.12f;
    public int segmentosAncho = 24;
    public int subdivisionesPorTramo = 4;
    public Material materialRed;


    [Header("Panza")]
    public float panza = 0.25f;

    [ContextMenu("Generar Red")]
    public void GenerarRed()
    {
        Transform viejo = transform.Find("Red_Arco");
        if (viejo != null)
        {
            if (Application.isPlaying) Destroy(viejo.gameObject); else DestroyImmediate(viejo.gameObject);
        }

        if (perfilLateral == null || perfilLateral.Count < 2) return;

        List<Vector2> perfil = Densificar(perfilLateral, subdivisionesPorTramo);
        float[] largoAcum = LargosAcumulados(perfil);

        GameObject raiz = new GameObject("Red_Arco");
        raiz.transform.SetParent(transform, false);
        raiz.transform.localPosition = offsetRed;

        CrearPanoTrasero(raiz.transform, perfil, largoAcum);
        CrearLateral(raiz.transform, perfil, -ancho / 2f, "Red_Lateral_Izq");
        CrearLateral(raiz.transform, perfil, ancho / 2f, "Red_Lateral_Der");
    }

    void CrearPanoTrasero(Transform padre, List<Vector2> perfil, float[] largoAcum)
    {
        int nI = perfil.Count;
        int nJ = segmentosAncho + 1;

        Vector3[] vert = new Vector3[nI * nJ];
        Vector2[] uv = new Vector2[nI * nJ];
        List<int> tri = new List<int>();

        float largoTotal = largoAcum[nI - 1];

        for (int i = 0; i < nI; i++)
        {
            float ti = largoTotal > 0f ? largoAcum[i] / largoTotal : 0f;

            for (int j = 0; j < nJ; j++)
            {
                float tj = (float)j / segmentosAncho;
                float x = -ancho / 2f + tj * ancho;

                float caida = panza * Mathf.Sin(Mathf.PI * tj) * Mathf.Sin(Mathf.PI * ti);

                int idx = i * nJ + j;
                vert[idx] = new Vector3(x, perfil[i].y - caida, perfil[i].x);
                uv[idx] = new Vector2(x / tamanoCelda, largoAcum[i] / tamanoCelda);
            }
        }

        for (int i = 0; i < nI - 1; i++)
            for (int j = 0; j < nJ - 1; j++)
            {
                int a = i * nJ + j, b = a + 1, c = a + nJ, d = c + 1;
                tri.AddRange(new[] { a, c, b, b, c, d });
            }

        Armar(padre, "Red_Trasera", vert, uv, tri);
    }

    void CrearLateral(Transform padre, List<Vector2> perfil, float x, string nombre)
    {
        int n = perfil.Count;

        Vector3[] vert = new Vector3[n * 2];
        Vector2[] uv = new Vector2[n * 2];
        List<int> tri = new List<int>();

        for (int i = 0; i < n; i++)
        {
            vert[i * 2] = new Vector3(x, perfil[i].y, perfil[i].x);
            vert[i * 2 + 1] = new Vector3(x, 0f, perfil[i].x);

            uv[i * 2] = new Vector2(perfil[i].x / tamanoCelda, perfil[i].y / tamanoCelda);
            uv[i * 2 + 1] = new Vector2(perfil[i].x / tamanoCelda, 0f);
        }

        for (int i = 0; i < n - 1; i++)
        {
            int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
            tri.AddRange(new[] { a, b, c, b, d, c });
        }

        Armar(padre, nombre, vert, uv, tri);
    }

    void Armar(Transform padre, string nombre, Vector3[] vert, Vector2[] uv, List<int> tri)
    {
        Mesh m = new Mesh();
        m.vertices = vert;
        m.uv = uv;
        m.triangles = tri.ToArray();
        m.RecalculateNormals();

        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.AddComponent<MeshFilter>().mesh = m;
        go.AddComponent<MeshRenderer>().sharedMaterial = materialRed;
    }

    List<Vector2> Densificar(List<Vector2> origen, int subdiv)
    {
        List<Vector2> r = new List<Vector2> { origen[0] };

        for (int i = 0; i < origen.Count - 1; i++)
            for (int s = 1; s <= subdiv; s++)
                r.Add(Vector2.Lerp(origen[i], origen[i + 1], (float)s / subdiv));

        return r;
    }

    float[] LargosAcumulados(List<Vector2> p)
    {
        float[] l = new float[p.Count];
        for (int i = 1; i < p.Count; i++)
            l[i] = l[i - 1] + Vector2.Distance(p[i - 1], p[i]);
        return l;
    }

    void Start()
    {
        GenerarRed();
    }

}
