using UnityEngine;

public class FoodTruckGenerator : MonoBehaviour
{
    [Header("Caja")]
    public float largo = 4.0f;
    public float ancho = 2.0f;
    public float altoCaja = 2.0f;
    public float alturaPiso = 0.75f;

    [Header("Ventana de atencion")]
    public float largoVentana = 2.4f;
    public float altoVentana = 0.9f;
    [Tooltip("Altura del borde inferior de la ventana, desde el piso del remolque")]
    public float alturaVentana = 0.8f;

    [Header("Toldo")]
    public bool generarToldo = true;
    public float voladizoToldo = 0.9f;
    public float inclinacionToldo = 25f;
    public float espesorToldo = 0.04f;

    [Header("Mostrador")]
    public bool generarMostrador = true;
    public float voladizoMostrador = 0.35f;
    public float espesorMostrador = 0.05f;

    [Header("Ruedas")]
    public float diametroRueda = 0.60f;
    public float anchoRueda = 0.20f;
    [Tooltip("Desplazamiento del eje hacia atras desde el centro")]
    public float posicionEje = 0.4f;
    public float diametroLlanta = 0.34f;
    public float diametroEje = 0.08f;
    public Material materialCaucho;

    [Header("Chasis y lanza")]
    public float altoChasis = 0.12f;
    public float largoLanza = 1.2f;
    public float grosorLanza = 0.07f;

    [Header("Patas")]
    public bool generarPatas = true;
    public float diametroPata = 0.06f;

    [Header("Materiales")]
    public Material materialCarroceria;
    public Material materialTecho;
    public Material materialVentana;
    public Material materialToldo;
    public Material materialMetal;

    [ContextMenu("Generar Food Truck")]
    public void GenerarFoodTruck()
    {
        Transform viejo = transform.Find("FoodTruck");
        if (viejo != null)
        {
            if (Application.isPlaying) Destroy(viejo.gameObject); else DestroyImmediate(viejo.gameObject);
        }

        GameObject raiz = new GameObject("FoodTruck");
        raiz.transform.SetParent(transform, false);
        Transform p = raiz.transform;

        float yCaja = alturaPiso + altoCaja / 2f;
        float ma = ancho / 2f;
        float ml = largo / 2f;

        // Chasis
        Cubo(p, "Chasis", new Vector3(0f, alturaPiso - altoChasis / 2f, 0f),
             new Vector3(largo, altoChasis, ancho * 0.8f), materialMetal);

        // Cuerpo
        Cubo(p, "CuboPrincipal", new Vector3(0f, yCaja, 0f),
             new Vector3(largo, altoCaja, ancho), materialCarroceria);

        // Techo
        Cubo(p, "Techo", new Vector3(0f, alturaPiso + altoCaja + 0.03f, 0f),
             new Vector3(largo + 0.08f, 0.06f, ancho + 0.08f), materialTecho);

        // Ventana, sobre la cara +Z
        float yVentana = alturaPiso + alturaVentana + altoVentana / 2f;
        Cubo(p, "Ventana", new Vector3(0f, yVentana, ma + 0.02f),
             new Vector3(largoVentana, altoVentana, 0.04f), materialVentana);

        // Mostrador
        if (generarMostrador)
            Cubo(p, "Mostrador",
                 new Vector3(0f, alturaPiso + alturaVentana, ma + voladizoMostrador / 2f),
                 new Vector3(largoVentana + 0.2f, espesorMostrador, voladizoMostrador), materialMetal);

        // Toldo, bisagra en el borde superior de la ventana
        if (generarToldo)
        {
            float rad = inclinacionToldo * Mathf.Deg2Rad;
            float yBisagra = alturaPiso + alturaVentana + altoVentana + 0.05f;

            Vector3 dir = new Vector3(0f, Mathf.Sin(rad), Mathf.Cos(rad));
            Vector3 centro = new Vector3(0f, yBisagra, ma) + dir * (voladizoToldo / 2f);

            GameObject toldo = Cubo(p, "Toldo", centro,
                new Vector3(largoVentana + 0.2f, espesorToldo, voladizoToldo), materialToldo);

            toldo.transform.localRotation = Quaternion.Euler(-inclinacionToldo, 0f, 0f);
        }

        // Ruedas
        float zRueda = ma - anchoRueda / 2f - 0.03f;
        foreach (float z in new[] { zRueda, -zRueda })
        {
            GameObject neumatico = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            neumatico.name = "Neumatico";
            neumatico.transform.SetParent(p, false);
            neumatico.transform.localPosition = new Vector3(posicionEje, diametroRueda / 2f, z);
            neumatico.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            neumatico.transform.localScale = new Vector3(diametroRueda, anchoRueda / 2f, diametroRueda);
            if (materialCaucho != null) neumatico.GetComponent<Renderer>().sharedMaterial = materialCaucho;
            Limpiar(neumatico);

            GameObject llanta = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            llanta.name = "Llanta";
            llanta.transform.SetParent(p, false);
            llanta.transform.localPosition = new Vector3(posicionEje, diametroRueda / 2f, z);
            llanta.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            llanta.transform.localScale = new Vector3(diametroLlanta, anchoRueda / 2f + 0.005f, diametroLlanta);
            if (materialMetal != null) llanta.GetComponent<Renderer>().sharedMaterial = materialMetal;
            Limpiar(llanta);
        }

        CilindroEntre(p, "Eje",
    new Vector3(posicionEje, diametroRueda / 2f, zRueda),
    new Vector3(posicionEje, diametroRueda / 2f, -zRueda),
    diametroEje, materialMetal);



        // Lanza en V, desde las dos esquinas delanteras hasta el enganche
        float yChasis = alturaPiso - altoChasis / 2f;
        Vector3 punta = new Vector3(-ml - largoLanza, yChasis, 0f);

        foreach (float z in new[] { ancho * 0.3f, -ancho * 0.3f })
            CilindroEntre(p, "Lanza", new Vector3(-ml, yChasis, z), punta, grosorLanza, materialMetal);

        Cubo(p, "Enganche", punta + new Vector3(-0.06f, 0.03f, 0f),
             new Vector3(0.18f, 0.14f, 0.14f), materialMetal);

        // Patas de apoyo
        if (generarPatas)
        {
            float alturaPata = alturaPiso - altoChasis;
            foreach (float x in new[] { -ml + 0.3f, ml - 0.3f })
                foreach (float z in new[] { ma - 0.2f, -ma + 0.2f })
                    CilindroEntre(p, "Pata",
                        new Vector3(x, 0f, z),
                        new Vector3(x, alturaPata, z), diametroPata, materialMetal);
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

    void CilindroEntre(Transform padre, string nombre, Vector3 a, Vector3 b, float diametro, Material mat)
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
