using System.Collections.Generic;
using UnityEngine;

public class StadiumFrontSkin : MonoBehaviour
{
    //[System.Serializable]
    //public struct ModuloPiel
    //{
    //    public string nombre;
    //    public GameObject prefab;
    //    [Min(0f)] public float peso;
    //}

    //[Header("Dimensiones de la pared")]
    //public float anchoPared = 180f;
    //public float altoPared = 20f;
    //public float alturaBase = 0f;

    //[Header("Capa 2 - Modulos")]
    //public float ladoModulo = 3.95f;
    //public float separacionModulos = 0.05f;
    //public float separacionCapas = 0.6f;
    //public List<ModuloPiel> modulos = new List<ModuloPiel>();
    //public int semilla = 12345;

    //[Header("Capa 1 - Reticulado")]
    //public bool generarReticulado = true;
    //public float anchoRectangulo = 1.0f;
    //public float altoRectangulo = 0.2f;
    //public float diametroTubo = 0.05f;
    //public Material materialTubo;

    //[Header("Pendiente del coronamiento")]
    //[Tooltip("Altura de la pared en el extremo final. Si es 0, usa altoPared (sin pendiente)")]
    //public float altoParedFinal = 0f;

    //[Header("Faja de remate")]
    //public bool generarFajaRemate = true;
    //public float altoFaja = 0.6f;
    //public float espesorFaja = 0.25f;
    //public Material materialFaja;

    //private const string NOMBRE_CONTENEDOR = "Contenedor_Piel";

    //[ContextMenu("Generar Piel")]
    //public void GenerarPiel()
    //{
    //    LimpiarPiel();

    //    GameObject contenedor = new GameObject(NOMBRE_CONTENEDOR);
    //    contenedor.transform.SetParent(this.transform, false);
    //    contenedor.tag = "SectorEstadio";

    //    GenerarModulos(contenedor.transform);
    //    if (generarReticulado) GenerarReticulado(contenedor.transform);
    //    GenerarFajaRemate(contenedor.transform);

    //    foreach (Transform hijo in contenedor.GetComponentsInChildren<Transform>())
    //    {
    //        if (hijo.gameObject != contenedor && Application.isPlaying)
    //            hijo.gameObject.isStatic = true;
    //    }

    //    if (Application.isPlaying)
    //        StaticBatchingUtility.Combine(contenedor);
    //}
    
    //float AltoEnColumna(float t)
    //{
    //    if (altoParedFinal <= 0f) return altoPared;
    //    return Mathf.Lerp(altoPared, altoParedFinal, Mathf.Clamp01(t));
    //}

    //void GenerarModulos(Transform padre)
    //{
    //    float paso = ladoModulo + separacionModulos;
    //    if (paso <= 0f) return;

    //    int columnas = Mathf.FloorToInt((anchoPared + separacionModulos) / paso);
    //    if (columnas <= 0) return;

    //    float anchoUsado = columnas * paso - separacionModulos;
    //    float xInicio = -anchoUsado / 2f + ladoModulo / 2f;

    //    System.Random rnd = new System.Random(semilla);

    //    for (int c = 0; c < columnas; c++)
    //    {
    //        float xCol = xInicio + c * paso;
    //        float t = (columnas > 1) ? (float)c / (columnas - 1) : 0f;
    //        float altoCol = AltoEnColumna(t);

    //        int filas = Mathf.FloorToInt((altoCol + separacionModulos) / paso);
    //        if (filas <= 0) continue;

    //        float yInicio = alturaBase + ladoModulo / 2f;

    //        for (int f = 0; f < filas; f++)
    //        {
    //            GameObject prefab = ElegirPrefab(rnd);
    //            if (prefab == null) continue;

    //            Vector3 posLocal = new Vector3(xCol, yInicio + f * paso, separacionCapas);

    //            GameObject modulo = Instantiate(prefab, padre);
    //            modulo.name = $"Modulo_{c}_{f}";
    //            modulo.transform.position = transform.TransformPoint(posLocal);
    //            modulo.transform.rotation = transform.rotation;
    //        }
    //    }
    //}

    //GameObject ElegirPrefab(System.Random rnd)
    //{
    //    float total = 0f;
    //    foreach (ModuloPiel m in modulos)
    //        if (m.prefab != null) total += Mathf.Max(0f, m.peso);

    //    if (total <= 0f) return null;

    //    float r = (float)rnd.NextDouble() * total;
    //    float acum = 0f;

    //    foreach (ModuloPiel m in modulos)
    //    {
    //        if (m.prefab == null) continue;
    //        acum += Mathf.Max(0f, m.peso);
    //        if (r <= acum) return m.prefab;
    //    }

    //    return null;
    //}

    //void GenerarReticulado(Transform padre)
    //{
    //    if (anchoRectangulo <= 0f || altoRectangulo <= 0f) return;

    //    float xIzq = -anchoPared / 2f;
    //    float xDer = anchoPared / 2f;
    //    float yAbajo = alturaBase;
    //    float yArriba = alturaBase + altoPared;

    //    int cantVerticales = Mathf.FloorToInt(anchoPared / anchoRectangulo);
    //    int cantHorizontales = Mathf.FloorToInt(altoPared / altoRectangulo);

    //    float sobranteX = anchoPared - cantVerticales * anchoRectangulo;
    //    float sobranteY = altoPared - cantHorizontales * altoRectangulo;

    //    for (int i = 0; i <= cantVerticales; i++)
    //    {
    //        float x = xIzq + sobranteX / 2f + i * anchoRectangulo;
    //        CrearTubo(new Vector3(x, yAbajo, 0f), new Vector3(x, yArriba, 0f), padre);
    //    }

    //    for (int j = 0; j <= cantHorizontales; j++)
    //    {
    //        float y = yAbajo + sobranteY / 2f + j * altoRectangulo;
    //        CrearTubo(new Vector3(xIzq, y, 0f), new Vector3(xDer, y, 0f), padre);
    //    }
    //}

    //void CrearTubo(Vector3 aLocal, Vector3 bLocal, Transform padre)
    //{
    //    GameObject tubo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
    //    tubo.name = "Tubo_Reticulado";
    //    tubo.transform.SetParent(padre);

    //    Collider col = tubo.GetComponent<Collider>();
    //    if (col != null)
    //    {
    //        if (Application.isPlaying) Destroy(col);
    //        else DestroyImmediate(col);
    //    }

    //    Vector3 a = transform.TransformPoint(aLocal);
    //    Vector3 b = transform.TransformPoint(bLocal);

    //    tubo.transform.position = (a + b) / 2f;
    //    tubo.transform.up = (b - a).normalized;
    //    tubo.transform.localScale = new Vector3(
    //        diametroTubo,
    //        Vector3.Distance(a, b) / 2f,
    //        diametroTubo);

    //    if (materialTubo != null)
    //        tubo.GetComponent<Renderer>().sharedMaterial = materialTubo;
    //}

    //[ContextMenu("Limpiar Piel")]
    //public void LimpiarPiel()
    //{
    //    Transform viejo = transform.Find(NOMBRE_CONTENEDOR);
    //    if (viejo == null) return;

    //    if (Application.isPlaying) Destroy(viejo.gameObject);
    //    else DestroyImmediate(viejo.gameObject);
    //}

    //void GenerarFajaRemate(Transform padre)
    //{
    //    if (!generarFajaRemate) return;

    //    float xIzq = -anchoPared / 2f;
    //    float xDer = anchoPared / 2f;
    //    float yIzq = alturaBase + altoPared;
    //    float yDer = alturaBase + AltoEnColumna(1f);
    //    float g = espesorFaja / 2f;
    //    float z = separacionCapas;

    //    Vector3[] v = new Vector3[8];
    //    v[0] = new Vector3(xIzq, yIzq, z - g);
    //    v[1] = new Vector3(xIzq, yIzq + altoFaja, z - g);
    //    v[2] = new Vector3(xDer, yDer, z - g);
    //    v[3] = new Vector3(xDer, yDer + altoFaja, z - g);
    //    v[4] = new Vector3(xIzq, yIzq, z + g);
    //    v[5] = new Vector3(xIzq, yIzq + altoFaja, z + g);
    //    v[6] = new Vector3(xDer, yDer, z + g);
    //    v[7] = new Vector3(xDer, yDer + altoFaja, z + g);

    //    for (int i = 0; i < 8; i++)
    //        v[i] = padre.InverseTransformPoint(transform.TransformPoint(v[i]));

    //    Mesh mesh = new Mesh();
    //    mesh.vertices = v;
    //    mesh.triangles = new int[] {
    //    0, 1, 2, 1, 3, 2,
    //    4, 6, 5, 5, 6, 7,
    //    0, 4, 1, 4, 5, 1,
    //    2, 3, 6, 3, 7, 6,
    //    1, 5, 3, 5, 7, 3,
    //    0, 2, 4, 2, 6, 4
    //};
    //    mesh.RecalculateNormals();

    //    GameObject fajaGO = new GameObject("Faja_Remate");
    //    fajaGO.transform.SetParent(padre);
    //    fajaGO.transform.localPosition = Vector3.zero;
    //    fajaGO.transform.localRotation = Quaternion.identity;
    //    fajaGO.AddComponent<MeshFilter>().mesh = mesh;
    //    fajaGO.AddComponent<MeshRenderer>().sharedMaterial =
    //        materialFaja != null ? materialFaja : materialTubo;
    //}
    
    [System.Serializable]
    public struct ModuloPiel
    {
        public string nombre;
        public GameObject prefab;
        [Min(0f)] public float peso;
    }

    /// <summary>
    /// Como se reparten los modulos dentro de una region. Todas las reglas son funcion de la
    /// posicion de la celda, asi que se resuelven en un solo lugar.
    /// </summary>
    public enum TipoReglaPintado
    {
        Aleatorio,
        DegradeDesdeUnExtremo,
        DegradeHaciaElCentro,
        Cuadriculado,
        Filas,
        Columnas,
        Diagonales
    }

    public enum EjeDegrade { Horizontal, Vertical }

    /// <summary>
    /// Un rectangulo de la piel con su propia unidad de pintado y su propia regla.
    ///
    /// Es un rectangulo y no un eje mas un rango: una franja vertical es un tramo de X con el
    /// Y completo, una horizontal al reves, y de paso se puede recortar un rectangulo
    /// cualquiera sin agregar otro tipo de region.
    ///
    /// Las coordenadas van en metros desde la esquina inferior izquierda de la pared, no
    /// desde su centro: asi "los primeros 60 metros" se escribe tal cual.
    /// </summary>
    [System.Serializable]
    public class RegionPiel
    {
        public string nombre = "Region";

        [Header("Rectangulo (metros desde la esquina inferior izquierda)")]
        public float desdeX = 0f;
        public float hastaX = 60f;
        public float desdeY = 0f;
        public float hastaY = 20f;

        [Header("Unidad de pintado")]
        [Tooltip("Lado del 'pixel' de esta region. Puede diferir entre regiones.")]
        public float ladoPixel = 3.95f;
        public float separacionPixel = 0.05f;

        [Header("Regla")]
        public TipoReglaPintado regla = TipoReglaPintado.Aleatorio;

        [Tooltip("Modulos que usa esta region. En las reglas por bandas se recorren en orden; " +
                 "en el degrade, del primero al ultimo; en Aleatorio, por peso.")]
        public List<ModuloPiel> modulos = new List<ModuloPiel>();

        [Tooltip("Ancho de cada banda en metros, para cuadriculado, filas, columnas y " +
                 "diagonales. Se redondea al multiplo de la unidad de pintado mas cercano.")]
        public float anchoBanda = 12f;

        [Tooltip("Direccion del degrade.")]
        public EjeDegrade ejeDegrade = EjeDegrade.Horizontal;
    }

    [Header("Dimensiones de la pared")]
    public float anchoPared = 180f;
    public float altoPared = 20f;
    public float alturaBase = 0f;

    [Header("Capa 2 - Regiones")]
    [Tooltip("Si esta vacia se usa el modo simple de abajo: una sola grilla con pesos " +
             "globales, que es como venia funcionando.")]
    public List<RegionPiel> regiones = new List<RegionPiel>();

    [Header("Capa 2 - Modo simple (sin regiones)")]
    public float ladoModulo = 3.95f;
    public float separacionModulos = 0.05f;
    public float separacionCapas = 0.6f;
    public List<ModuloPiel> modulos = new List<ModuloPiel>();
    public int semilla = 12345;

    [Header("Capa 1 - Reticulado")]
    public bool generarReticulado = true;
    public float anchoRectangulo = 1.0f;
    public float altoRectangulo = 0.2f;
    public float diametroTubo = 0.05f;
    public Material materialTubo;

    [Header("Pendiente del coronamiento")]
    [Tooltip("Altura de la pared en el extremo final. Si es 0, usa altoPared (sin pendiente)")]
    public float altoParedFinal = 0f;

    [Header("Faja de remate")]
    public bool generarFajaRemate = true;
    public float altoFaja = 0.6f;
    public float espesorFaja = 0.25f;
    public Material materialFaja;

    private const string NOMBRE_CONTENEDOR = "Contenedor_Piel";

    [ContextMenu("Generar Piel")]
    public void GenerarPiel()
    {
        LimpiarPiel();

        GameObject contenedor = new GameObject(NOMBRE_CONTENEDOR);
        contenedor.transform.SetParent(this.transform, false);
        contenedor.tag = "SectorEstadio";

        if (regiones != null && regiones.Count > 0)
            GenerarModulosPorRegiones(contenedor.transform);
        else
            GenerarModulos(contenedor.transform);

        if (generarReticulado) GenerarReticulado(contenedor.transform);
        GenerarFajaRemate(contenedor.transform);

        foreach (Transform hijo in contenedor.GetComponentsInChildren<Transform>())
        {
            if (hijo.gameObject != contenedor && Application.isPlaying)
                hijo.gameObject.isStatic = true;
        }

        if (Application.isPlaying)
            StaticBatchingUtility.Combine(contenedor);
    }

    float AltoEnColumna(float t)
    {
        if (altoParedFinal <= 0f) return altoPared;
        return Mathf.Lerp(altoPared, altoParedFinal, Mathf.Clamp01(t));
    }

    // ------------------------------------------------------------------
    //  Capa 2 por regiones
    // ------------------------------------------------------------------

    void GenerarModulosPorRegiones(Transform padre)
    {
        for (int r = 0; r < regiones.Count; r++)
        {
            RegionPiel region = regiones[r];
            if (region == null) continue;

            float paso = region.ladoPixel + region.separacionPixel;
            if (paso <= 0f) continue;

            float anchoRegion = region.hastaX - region.desdeX;
            float altoRegion = region.hastaY - region.desdeY;
            if (anchoRegion <= 0f || altoRegion <= 0f) continue;

            int columnas = Mathf.FloorToInt((anchoRegion + region.separacionPixel) / paso);
            int filas = Mathf.FloorToInt((altoRegion + region.separacionPixel) / paso);
            if (columnas <= 0 || filas <= 0) continue;

            // La grilla se centra en la region: el sobrante se reparte a los dos lados en vez
            // de acumularse en uno.
            float sobranteX = anchoRegion - (columnas * paso - region.separacionPixel);
            float sobranteY = altoRegion - (filas * paso - region.separacionPixel);

            // Una semilla por region: cambiar una no altera el sorteo de las demas.
            System.Random rnd = new System.Random(semilla + r * 7919);

            for (int c = 0; c < columnas; c++)
            {
                for (int f = 0; f < filas; f++)
                {
                    float xPared = region.desdeX + sobranteX * 0.5f + c * paso + region.ladoPixel * 0.5f;
                    float yPared = region.desdeY + sobranteY * 0.5f + f * paso + region.ladoPixel * 0.5f;

                    // Las regiones posteriores de la lista mandan: asi se puede poner una que
                    // cubra toda la piel y otra encima, sin partir la primera en pedazos.
                    if (TapadaPorRegionPosterior(xPared, yPared, r)) continue;

                    // Con pendiente de coronamiento la pared no llega a la misma altura en
                    // todas las columnas: las celdas que se pasan no se instancian.
                    float t = anchoPared > 0f ? xPared / anchoPared : 0f;
                    if (yPared + region.ladoPixel * 0.5f > AltoEnColumna(t)) continue;

                    GameObject prefab = ElegirPrefabRegion(region, c, f, columnas, filas, paso, rnd);
                    if (prefab == null) continue;

                    Vector3 posLocal = new Vector3(
                        xPared - anchoPared * 0.5f,
                        alturaBase + yPared,
                        separacionCapas);

                    GameObject modulo = Instantiate(prefab, padre);
                    modulo.name = $"{region.nombre}_{c}_{f}";
                    modulo.transform.position = transform.TransformPoint(posLocal);
                    modulo.transform.rotation = transform.rotation;

                    // El pixel de la region puede diferir del tamaño con que esta hecho el
                    // prefab, asi que se escala en vez de tener un prefab por tamaño.
                    float escala = region.ladoPixel / Mathf.Max(0.001f, ladoModulo);
                    if (!Mathf.Approximately(escala, 1f))
                        modulo.transform.localScale = new Vector3(
                            modulo.transform.localScale.x * escala,
                            modulo.transform.localScale.y * escala,
                            modulo.transform.localScale.z);
                }
            }
        }
    }

    bool TapadaPorRegionPosterior(float x, float y, int indice)
    {
        for (int j = indice + 1; j < regiones.Count; j++)
        {
            RegionPiel otra = regiones[j];
            if (otra == null) continue;

            if (x >= otra.desdeX && x < otra.hastaX && y >= otra.desdeY && y < otra.hastaY)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Todas las reglas son funcion de la posicion de la celda. El degrade es el unico que
    /// necesita algo mas: con colores discretos no se puede mezclar, asi que se hace con
    /// dithering —la probabilidad de cada color varia a lo largo del recorrido—. A distancia
    /// se lee como un degrade y de cerca conserva el grano del pixel.
    /// </summary>
    GameObject ElegirPrefabRegion(RegionPiel region, int c, int f, int columnas, int filas,
                                  float paso, System.Random rnd)
    {
        List<ModuloPiel> mods = region.modulos;
        if (mods == null || mods.Count == 0) return null;
        if (mods.Count == 1) return mods[0].prefab;

        int n = mods.Count;
        int celdasPorBanda = Mathf.Max(1, Mathf.RoundToInt(region.anchoBanda / paso));

        switch (region.regla)
        {
            case TipoReglaPintado.Filas:
                return mods[(f / celdasPorBanda) % n].prefab;

            case TipoReglaPintado.Columnas:
                return mods[(c / celdasPorBanda) % n].prefab;

            case TipoReglaPintado.Diagonales:
                return mods[((c + f) / celdasPorBanda) % n].prefab;

            case TipoReglaPintado.Cuadriculado:
                return mods[((c / celdasPorBanda) + (f / celdasPorBanda)) % n].prefab;

            case TipoReglaPintado.DegradeDesdeUnExtremo:
            case TipoReglaPintado.DegradeHaciaElCentro:
                {
                    float t = region.ejeDegrade == EjeDegrade.Horizontal
                        ? (columnas > 1 ? (float)c / (columnas - 1) : 0f)
                        : (filas > 1 ? (float)f / (filas - 1) : 0f);

                    if (region.regla == TipoReglaPintado.DegradeHaciaElCentro)
                        t = Mathf.Abs(2f * t - 1f);

                    float p = Mathf.Clamp01(t) * (n - 1);
                    int i0 = Mathf.Clamp(Mathf.FloorToInt(p), 0, n - 1);
                    int i1 = Mathf.Min(i0 + 1, n - 1);

                    return (rnd.NextDouble() < p - i0 ? mods[i1] : mods[i0]).prefab;
                }

            default:
                return SortearPorPeso(mods, rnd);
        }
    }

    // ------------------------------------------------------------------
    //  Capa 2, modo simple
    // ------------------------------------------------------------------

    void GenerarModulos(Transform padre)
    {
        float paso = ladoModulo + separacionModulos;
        if (paso <= 0f) return;

        int columnas = Mathf.FloorToInt((anchoPared + separacionModulos) / paso);
        if (columnas <= 0) return;

        float anchoUsado = columnas * paso - separacionModulos;
        float xInicio = -anchoUsado / 2f + ladoModulo / 2f;

        System.Random rnd = new System.Random(semilla);

        for (int c = 0; c < columnas; c++)
        {
            float xCol = xInicio + c * paso;
            float t = (columnas > 1) ? (float)c / (columnas - 1) : 0f;
            float altoCol = AltoEnColumna(t);

            int filas = Mathf.FloorToInt((altoCol + separacionModulos) / paso);
            if (filas <= 0) continue;

            float yInicio = alturaBase + ladoModulo / 2f;

            for (int f = 0; f < filas; f++)
            {
                GameObject prefab = ElegirPrefab(rnd);
                if (prefab == null) continue;

                Vector3 posLocal = new Vector3(xCol, yInicio + f * paso, separacionCapas);

                GameObject modulo = Instantiate(prefab, padre);
                modulo.name = $"Modulo_{c}_{f}";
                modulo.transform.position = transform.TransformPoint(posLocal);
                modulo.transform.rotation = transform.rotation;
            }
        }
    }

    GameObject ElegirPrefab(System.Random rnd)
    {
        return SortearPorPeso(modulos, rnd);
    }

    static GameObject SortearPorPeso(List<ModuloPiel> lista, System.Random rnd)
    {
        float total = 0f;
        foreach (ModuloPiel m in lista)
            if (m.prefab != null) total += Mathf.Max(0f, m.peso);

        if (total <= 0f) return null;

        float r = (float)rnd.NextDouble() * total;
        float acum = 0f;

        foreach (ModuloPiel m in lista)
        {
            if (m.prefab == null) continue;
            acum += Mathf.Max(0f, m.peso);
            if (r <= acum) return m.prefab;
        }

        return null;
    }

    // ------------------------------------------------------------------
    //  Capa 1 y remate
    // ------------------------------------------------------------------

    void GenerarReticulado(Transform padre)
    {
        if (anchoRectangulo <= 0f || altoRectangulo <= 0f) return;

        float xIzq = -anchoPared / 2f;
        float xDer = anchoPared / 2f;
        float yAbajo = alturaBase;
        float yArriba = alturaBase + altoPared;

        int cantVerticales = Mathf.FloorToInt(anchoPared / anchoRectangulo);
        int cantHorizontales = Mathf.FloorToInt(altoPared / altoRectangulo);

        float sobranteX = anchoPared - cantVerticales * anchoRectangulo;
        float sobranteY = altoPared - cantHorizontales * altoRectangulo;

        for (int i = 0; i <= cantVerticales; i++)
        {
            float x = xIzq + sobranteX / 2f + i * anchoRectangulo;
            CrearTubo(new Vector3(x, yAbajo, 0f), new Vector3(x, yArriba, 0f), padre);
        }

        for (int j = 0; j <= cantHorizontales; j++)
        {
            float y = yAbajo + sobranteY / 2f + j * altoRectangulo;
            CrearTubo(new Vector3(xIzq, y, 0f), new Vector3(xDer, y, 0f), padre);
        }
    }

    void CrearTubo(Vector3 aLocal, Vector3 bLocal, Transform padre)
    {
        GameObject tubo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tubo.name = "Tubo_Reticulado";
        tubo.transform.SetParent(padre);

        Collider col = tubo.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Destroy(col);
            else DestroyImmediate(col);
        }

        Vector3 a = transform.TransformPoint(aLocal);
        Vector3 b = transform.TransformPoint(bLocal);

        tubo.transform.position = (a + b) / 2f;
        tubo.transform.up = (b - a).normalized;
        tubo.transform.localScale = new Vector3(
            diametroTubo,
            Vector3.Distance(a, b) / 2f,
            diametroTubo);

        if (materialTubo != null)
            tubo.GetComponent<Renderer>().sharedMaterial = materialTubo;
    }

    [ContextMenu("Limpiar Piel")]
    public void LimpiarPiel()
    {
        Transform viejo = transform.Find(NOMBRE_CONTENEDOR);
        if (viejo == null) return;

        if (Application.isPlaying) Destroy(viejo.gameObject);
        else DestroyImmediate(viejo.gameObject);
    }

    void GenerarFajaRemate(Transform padre)
    {
        if (!generarFajaRemate) return;

        float xIzq = -anchoPared / 2f;
        float xDer = anchoPared / 2f;
        float yIzq = alturaBase + altoPared;
        float yDer = alturaBase + AltoEnColumna(1f);
        float g = espesorFaja / 2f;
        float z = separacionCapas;

        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(xIzq, yIzq, z - g);
        v[1] = new Vector3(xIzq, yIzq + altoFaja, z - g);
        v[2] = new Vector3(xDer, yDer, z - g);
        v[3] = new Vector3(xDer, yDer + altoFaja, z - g);
        v[4] = new Vector3(xIzq, yIzq, z + g);
        v[5] = new Vector3(xIzq, yIzq + altoFaja, z + g);
        v[6] = new Vector3(xDer, yDer, z + g);
        v[7] = new Vector3(xDer, yDer + altoFaja, z + g);

        for (int i = 0; i < 8; i++)
            v[i] = padre.InverseTransformPoint(transform.TransformPoint(v[i]));

        Mesh mesh = new Mesh();
        mesh.vertices = v;
        mesh.triangles = new int[] {
        0, 1, 2, 1, 3, 2,
        4, 6, 5, 5, 6, 7,
        0, 4, 1, 4, 5, 1,
        2, 3, 6, 3, 7, 6,
        1, 5, 3, 5, 7, 3,
        0, 2, 4, 2, 6, 4
    };
        mesh.RecalculateNormals();

        GameObject fajaGO = new GameObject("Faja_Remate");
        fajaGO.transform.SetParent(padre);
        fajaGO.transform.localPosition = Vector3.zero;
        fajaGO.transform.localRotation = Quaternion.identity;
        fajaGO.AddComponent<MeshFilter>().mesh = mesh;
        fajaGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialFaja != null ? materialFaja : materialTubo;
    }
}




