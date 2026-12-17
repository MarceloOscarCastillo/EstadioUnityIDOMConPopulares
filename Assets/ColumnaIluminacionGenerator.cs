using UnityEngine;

public class ColumnaIluminacionGenerator : MonoBehaviour
{
    [Header("Poste")]
    public float altura = 8f;
    public float diametroPoste = 0.20f;

    [Header("Base")]
    public bool generarBase = true;
    public Vector3 medidasBase = new Vector3(0.55f, 0.35f, 0.55f);

    [Header("Brazos")]
    [Tooltip("0 = luminaria sobre el poste, 1 o 2 = brazos laterales")]
    [Range(0, 2)] public int cantidadBrazos = 1;
    public float largoBrazo = 1.6f;
    public float inclinacionBrazo = 12f;
    public float diametroBrazo = 0.10f;

    [Header("Luminaria")]
    public Vector3 medidasLuminaria = new Vector3(0.70f, 0.14f, 0.32f);
    public float inclinacionLuminaria = 12f;

    [Header("Materiales")]
    public Material materialPoste;
    public Material materialBase;
    public Material materialLuminaria;
    public Material materialEmisivo;

    [ContextMenu("Generar Columna")]
    public void GenerarColumna()
    {
        Transform viejo = transform.Find("Columna");
        if (viejo != null)
        {
            if (Application.isPlaying) Destroy(viejo.gameObject); else DestroyImmediate(viejo.gameObject);
        }

        GameObject raiz = new GameObject("Columna");
        raiz.transform.SetParent(transform, false);
        Transform p = raiz.transform;

        float yBase = generarBase ? medidasBase.y : 0f;

        if (generarBase)
            Cubo(p, "Base", new Vector3(0f, medidasBase.y / 2f, 0f), medidasBase, materialBase);

        Tubo(p, "Poste", new Vector3(0f, yBase, 0f), new Vector3(0f, altura, 0f),
             diametroPoste, materialPoste);

        if (cantidadBrazos == 0)
        {
            Luminaria(p, new Vector3(0f, altura + medidasLuminaria.y / 2f, 0f), 0f);
            return;
        }

        float[] lados = cantidadBrazos == 1 ? new[] { 1f } : new[] { 1f, -1f };
        float rad = inclinacionBrazo * Mathf.Deg2Rad;

        foreach (float s in lados)
        {
            Vector3 origen = new Vector3(0f, altura - 0.15f, 0f);
            Vector3 punta = origen + new Vector3(0f, largoBrazo * Mathf.Sin(rad), s * largoBrazo * Mathf.Cos(rad));

            Tubo(p, "Brazo", origen, punta, diametroBrazo, materialPoste);
            Luminaria(p, punta + new Vector3(0f, -medidasLuminaria.y / 2f, s * medidasLuminaria.z / 2f), s);
        }
    }

    void Luminaria(Transform p, Vector3 pos, float lado)
    {
        GameObject l = Cubo(p, "Luminaria", pos, medidasLuminaria, materialLuminaria);
        l.transform.localRotation = Quaternion.Euler(lado * inclinacionLuminaria, 0f, 0f);

        if (materialEmisivo != null)
        {
            Vector3 medidasVidrio = new Vector3(
                medidasLuminaria.x * 0.85f, 0.02f, medidasLuminaria.z * 0.8f);

            GameObject v = Cubo(p, "Vidrio",
                pos + new Vector3(0f, -medidasLuminaria.y / 2f, 0f), medidasVidrio, materialEmisivo);

            v.transform.localRotation = l.transform.localRotation;
        }
    }

    GameObject Cubo(Transform padre, string nombre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.localPosition = pos;
        c.transform.localScale = escala;
        if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;
        Limpiar(c);
        return c;
    }

    void Tubo(Transform padre, string nombre, Vector3 a, Vector3 b, float diametro, Material mat)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.localPosition = (a + b) / 2f;
        c.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
        c.transform.localScale = new Vector3(diametro, Vector3.Distance(a, b) / 2f, diametro);
        if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;
        Limpiar(c);
    }

    void Limpiar(GameObject go)
    {
        Collider col = go.GetComponent<Collider>();
        if (col == null) return;
        if (Application.isPlaying) Destroy(col); else DestroyImmediate(col);
    }
}