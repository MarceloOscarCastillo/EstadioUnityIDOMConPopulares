using UnityEngine;

public class PisoDeEventoController : MonoBehaviour
{
    public bool sumaCapacidad = true;
    public float espectadoresPorM2 = 2.5f;
    public MeshFilter superficie;

    [Tooltip("Metros cuadrados ocupados por escenario, tubulares, circulación y salidas")]
    public float metrosCuadradosDescontados = 0f;

    [HideInInspector] public float areaCalculada;
    [HideInInspector] public int capacidadCalculada;

    public void CalcularCapacidad()
    {
        areaCalculada = 0f;

        if (superficie != null && superficie.sharedMesh != null)
        {
            Mesh m = superficie.sharedMesh;
            Vector3[] v = m.vertices;
            int[] tri = m.triangles;
            Transform t = superficie.transform;

            for (int i = 0; i < tri.Length; i += 3)
            {
                Vector3 a = t.TransformPoint(v[tri[i]]);
                Vector3 b = t.TransformPoint(v[tri[i + 1]]);
                Vector3 c = t.TransformPoint(v[tri[i + 2]]);

                Vector3 n = Vector3.Cross(b - a, c - a);
                if (n.y <= 0f) continue;

                areaCalculada += Mathf.Abs((b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z)) / 2f;
            }
        }

        areaCalculada = Mathf.Max(0f, areaCalculada - metrosCuadradosDescontados);
        capacidadCalculada = Mathf.FloorToInt(areaCalculada * espectadoresPorM2);
    }
}
