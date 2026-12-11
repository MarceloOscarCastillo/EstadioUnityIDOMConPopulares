using UnityEngine;

public class BasketGoalGenerator : MonoBehaviour
{
    [Header("Tablero")]
    public float anchoTablero = 1.80f;
    public float altoTablero = 1.05f;
    public float espesorTablero = 0.04f;
    public float alturaBaseTablero = 2.90f;

    [Header("Aro")]
    public float diametroAro = 0.45f;
    public float grosorAro = 0.02f;
    public float alturaAro = 3.05f;
    public float separacionTablero = 0.15f;
    public int segmentosAro = 20;

    [Header("Red")]
    public bool generarRed = true;
    public float largoRed = 0.40f;
    public Material materialRed;

    [Header("Estructura movil")]
    public float voladizo = 1.80f;
    public float diametroMastil = 0.12f;
    public Vector3 medidasBase = new Vector3(1.30f, 0.25f, 2.00f);
    public bool generarRuedas = true;
    public float diametroRueda = 0.20f;

    public Material materialMetal;
    public Material materialTablero;

    [ContextMenu("Generar Aro")]
    public void GenerarAro()
    {
        Transform viejo = transform.Find("Aro_Completo");
        if (viejo != null) DestroyImmediate(viejo.gameObject);

        GameObject raiz = new GameObject("Aro_Completo");
        raiz.transform.SetParent(transform, false);
        Transform p = raiz.transform;

        // Tablero: plano x=0, mirando hacia +X
        Cubo(p, "Tablero",
             new Vector3(0f, alturaBaseTablero + altoTablero / 2f, 0f),
             new Vector3(espesorTablero, altoTablero, anchoTablero),
             materialTablero);

        // Aro
        float radio = diametroAro / 2f;
        Vector3 centroAro = new Vector3(separacionTablero + radio, alturaAro, 0f);

        for (int i = 0; i < segmentosAro; i++)
        {
            float a0 = (float)i / segmentosAro * Mathf.PI * 2f;
            float a1 = (float)(i + 1) / segmentosAro * Mathf.PI * 2f;

            Vector3 q0 = centroAro + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * radio;
            Vector3 q1 = centroAro + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radio;

            Cilindro(p, "Aro_Seg", q0, q1, grosorAro, materialMetal);
        }

        // Soporte del aro al tablero
        Cilindro(p, "Soporte_Aro",
                 new Vector3(0f, alturaAro, 0f),
                 new Vector3(separacionTablero, alturaAro, 0f),
                 grosorAro * 1.5f, materialMetal);

        // Red
        if (generarRed && materialRed != null)
        {
            GameObject red = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            red.name = "Red";
            red.transform.SetParent(p, false);
            red.transform.localPosition = centroAro + Vector3.down * (largoRed / 2f);
            red.transform.localScale = new Vector3(diametroAro * 0.95f, largoRed / 2f, diametroAro * 0.95f);
            red.GetComponent<Renderer>().sharedMaterial = materialRed;
            DestroyImmediate(red.GetComponent<CapsuleCollider>());
        }

        // Mastil y brazo
        float xMastil = -voladizo;
        float topeMastil = alturaBaseTablero + altoTablero * 0.6f;

        Cilindro(p, "Mastil",
                 new Vector3(xMastil, 0f, 0f),
                 new Vector3(xMastil, topeMastil, 0f),
                 diametroMastil, materialMetal);

        Cilindro(p, "Brazo",
                 new Vector3(xMastil, topeMastil, 0f),
                 new Vector3(0f, alturaBaseTablero + altoTablero / 2f, 0f),
                 diametroMastil * 0.8f, materialMetal);

        Cilindro(p, "Tensor",
                 new Vector3(xMastil, topeMastil * 0.45f, 0f),
                 new Vector3(0f, alturaBaseTablero, 0f),
                 diametroMastil * 0.5f, materialMetal);

        // Base rodante
        Cubo(p, "Base",
             new Vector3(xMastil - medidasBase.z / 2f + diametroMastil,
                         medidasBase.y / 2f + diametroRueda / 2f, 0f),
             new Vector3(medidasBase.z, medidasBase.y, medidasBase.x),
             materialMetal);

        if (generarRuedas)
        {
            float xa = xMastil + diametroMastil;
            float xb = xMastil - medidasBase.z + diametroMastil;

            foreach (float x in new[] { xa, xb })
                foreach (float z in new[] { medidasBase.x / 2f, -medidasBase.x / 2f })
                {
                    GameObject r = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    r.name = "Rueda";
                    r.transform.SetParent(p, false);
                    r.transform.localPosition = new Vector3(x, diametroRueda / 2f, z);
                    r.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    r.transform.localScale = new Vector3(diametroRueda, 0.04f, diametroRueda);
                    if (materialMetal != null) r.GetComponent<Renderer>().sharedMaterial = materialMetal;
                    DestroyImmediate(r.GetComponent<CapsuleCollider>());
                }
        }
    }

    void Cubo(Transform padre, string nombre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.localPosition = pos;
        c.transform.localScale = escala;
        if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;
        DestroyImmediate(c.GetComponent<BoxCollider>());
    }

    void Cilindro(Transform padre, string nombre, Vector3 a, Vector3 b, float diametro, Material mat)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = nombre;
        c.transform.SetParent(padre, false);
        c.transform.localPosition = (a + b) / 2f;
        c.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
        c.transform.localScale = new Vector3(diametro, Vector3.Distance(a, b) / 2f, diametro);
        if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;
        DestroyImmediate(c.GetComponent<CapsuleCollider>());
    }
}
