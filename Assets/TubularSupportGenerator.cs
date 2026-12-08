using UnityEngine;

public class TubularSupportGenerator : MonoBehaviour
{
    [Header("Tribuna de referencia")]
    public SeatedStandGenerator tribuna;

    [Header("Grilla de postes")]
    public float pasoPostesLargo = 2.0f;
    public float pasoPostesFondo = 2.0f;
    public float diametroTubo = 0.05f;

    [Header("Largueros")]
    public float alturaEntreLargueros = 1.0f;

    [Header("Diagonales")]
    public bool generarDiagonales = true;
    public int cadaCuantosVanos = 2;

    [Header("Placas de apoyo")]
    public bool generarPlacas = true;
    public float ladoPlaca = 0.25f;
    public float espesorPlaca = 0.02f;

    public Material materialTubo;

    [ContextMenu("Generar Soporte Tubular")]
    public void GenerarSoporte()
    {
        if (tribuna == null) return;

        Transform viejo = transform.Find("Contenedor_Soporte_Tubular");
        if (viejo != null)
        {
            if (Application.isPlaying) Destroy(viejo.gameObject);
            else DestroyImmediate(viejo.gameObject);
        }

        GameObject cont = new GameObject("Contenedor_Soporte_Tubular");
        cont.transform.SetParent(transform, false);

        float largo = tribuna.largoMaximoTribuna;
        float fondo = tribuna.numFilas * tribuna.profundidadEscalon;


        Debug.Log($"[Soporte] tribuna={tribuna.name} | largo={largo:F2} fondo={fondo:F2}\n" +
          $"tribuna pos={tribuna.transform.position} rot={tribuna.transform.eulerAngles}\n" +
          $"soporte pos={transform.position} rot={transform.eulerAngles}\n" +
          $"mismoObjeto={(tribuna.transform == transform)}");



        int nX = Mathf.Max(2, Mathf.RoundToInt(largo / pasoPostesLargo) + 1);
        int nZ = Mathf.Max(2, Mathf.RoundToInt(fondo / pasoPostesFondo) + 1);

        float dX = largo / (nX - 1);
        float dZ = fondo / (nZ - 1);

        Vector3[,] tope = new Vector3[nX, nZ];
        Vector3[,] pie = new Vector3[nX, nZ];

        float multZ = tribuna.invertir ? -1f : 1f;

        for (int i = 0; i < nX; i++)
            //for (int j = 0; j < nZ; j++)
            //{
            //    float x = i * dX;
            //    float z = j * dZ;

            //    int fila = Mathf.Clamp(Mathf.FloorToInt(z / tribuna.profundidadEscalon),
            //                           0, tribuna.numFilas - 1);
            //    float h = tribuna.AlturaTopeEnFila(fila);




            //    pie[i, j] = tribuna.transform.TransformPoint(new Vector3(x, 0f, z * multZ));
            //    tope[i, j] = tribuna.transform.TransformPoint(new Vector3(x, h, z * multZ));


            //    tribuna.CrearCañoEntreDosPuntos(pie[i, j], tope[i, j], diametroTubo, cont.transform);

            //    if (generarPlacas) CrearPlaca(pie[i, j], cont.transform);
            //}

            for (int j = 0; j < nZ; j++)
            {
                float zDesdeFrente = j * dZ;

                float x = i * dX - tribuna.anchoDeUnaPieza / 2f;
                float z = zDesdeFrente - tribuna.profundidadEscalon / 2f;

                int fila = Mathf.Clamp(
                    Mathf.FloorToInt(zDesdeFrente / tribuna.profundidadEscalon),
                    0, tribuna.numFilas - 1);

                float h = tribuna.AlturaTopeEnFila(fila);

                pie[i, j] = tribuna.transform.TransformPoint(new Vector3(x, 0f, z * multZ));
                tope[i, j] = tribuna.transform.TransformPoint(new Vector3(x, h, z * multZ));

                tribuna.CrearCañoEntreDosPuntos(pie[i, j], tope[i, j], diametroTubo, cont.transform);

                if (generarPlacas) CrearPlaca(pie[i, j], cont.transform);
            }


        // Largueros horizontales
        for (float h = alturaEntreLargueros; ; h += alturaEntreLargueros)
        {
            bool alguno = false;

            for (int i = 0; i < nX; i++)
                for (int j = 0; j < nZ; j++)
                {
                    float alturaAqui = tope[i, j].y - pie[i, j].y;
                    if (alturaAqui < h) continue;
                    alguno = true;

                    if (i < nX - 1 && (tope[i + 1, j].y - pie[i + 1, j].y) >= h)
                        Larguero(pie[i, j], pie[i + 1, j], h, cont.transform);

                    if (j < nZ - 1 && (tope[i, j + 1].y - pie[i, j + 1].y) >= h)
                        Larguero(pie[i, j], pie[i, j + 1], h, cont.transform);
                }

            if (!alguno) break;
        }

        if (generarDiagonales) GenerarDiagonales(pie, tope, nX, nZ, cont.transform);
    }

    void Larguero(Vector3 pieA, Vector3 pieB, float h, Transform padre)
    {
        Vector3 up = tribuna.transform.up * h;
        tribuna.CrearCañoEntreDosPuntos(pieA + up, pieB + up, diametroTubo, padre);
    }

    void GenerarDiagonales(Vector3[,] pie, Vector3[,] tope, int nX, int nZ, Transform padre)
    {
        // Cara trasera (la mas alta) y las dos caras laterales
        int jFondo = nZ - 1;

        for (int i = 0; i < nX - 1; i++)
        {
            if (i % cadaCuantosVanos != 0) continue;
            tribuna.CrearCañoEntreDosPuntos(pie[i, jFondo], tope[i + 1, jFondo], diametroTubo, padre);
        }

        foreach (int i in new[] { 0, nX - 1 })
            for (int j = 0; j < nZ - 1; j++)
            {
                if (j % cadaCuantosVanos != 0) continue;
                tribuna.CrearCañoEntreDosPuntos(pie[i, j], tope[i, j + 1], diametroTubo, padre);
            }
    }

    void CrearPlaca(Vector3 posMundo, Transform padre)
    {
        GameObject placa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        placa.name = "Placa_Apoyo";
        placa.transform.SetParent(padre);
        placa.transform.position = posMundo + tribuna.transform.up * (espesorPlaca / 2f);
        placa.transform.rotation = tribuna.transform.rotation;
        placa.transform.localScale = new Vector3(ladoPlaca, espesorPlaca, ladoPlaca);

        if (materialTubo != null) placa.GetComponent<Renderer>().sharedMaterial = materialTubo;

        if (Application.isPlaying) Destroy(placa.GetComponent<BoxCollider>());
        else DestroyImmediate(placa.GetComponent<BoxCollider>());
    }

    void Start()
    {
        GenerarSoporte();
    }

}
