using Estadio.Techo;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.ProBuilder;
using UnityEngine;
using UnityEngine.ProBuilder;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class UpperCurveStandWithWalkpathScript : MonoBehaviour, IProveedorAnclajesTecho
{
    public enum TipoCelda { Bloque, Escalera, Vacio, BloqueLibre }

    struct Celda
    {
        public int columna;
        public int fila;
        public TipoCelda tipo;
        public float angStart;
        public float angEnd;
        public bool esPasillo;
    }

    [System.Serializable]
    public struct RangoAlzada
    {
        public int filaInicio;
        public float multiplicador;
    }

    [Header("Prefabs")]
    public GameObject BlockPlateaCurva;
    public GameObject AsientoPlatea;
    public GameObject Escalera;
    public GameObject PrefabParaavalanchas;

    [Header("Ajustes de la Tribuna")]
    public int cantidadPiezas = 90;
    public float anguloTotal = 90f;
    public float radioInferior = 10f;
    public float anchoEscalon = 0.80f;
    public float altoEscalon = 0.40f;

    [Header("Filas alternadas")]
    [Tooltip("Si true, intercala filas con butacas y filas apoyapies")]
    public bool usarFilasAlternadas = false;
    [Tooltip("Con 1, la fila 0 es apoyapies y la fila 1 lleva butacas")]
    public int offsetFilaConAsiento = 1;

    [Tooltip("Primera fila que lleva asientos. Las anteriores quedan como escalon desnudo")]
    public int filaInicioAsientos = 0;

    [Header("Posicion butaca en escalon")]
    public float elevacionCanio = 0f;    
    public float offsetZButaca = -0.35f; // posicion en profundidad del escalon


    [Header("Lógica de Recorte")]
    public bool invertirSentido = false;
    public int filasMaximas = 48;
    public int filasMinimas = 17;

    [Header("Filtros de Contenedores")]
    public string tagContenedores = "SectorEstadio";

    [Header("Materiales")]
    public Material Material;
    public Material GrisCemento;
    public Material Rojo;
    public Material Azul;


    [Header("Franjas de color")]
    public bool usarFranjasDeColor = false;
    [Tooltip("Ancho de cada franja en metros, medido sobre la fila 0")]
    public float anchoFranja = 8f;
    [Tooltip("Materiales que se alternan ciclicamente. El primero es el de la franja inicial")]
    public List<Material> materialesFranja = new List<Material>();
    [Tooltip("Desplaza el inicio de las franjas, en metros de arco")]
    public float offsetFranja = 0f;

    [Header("Es codo de platea")]
    public bool esCodoPlatea = true;

    [Header("Forma del Codo")]
    
    [Tooltip("Mezcla entre sigmoide (0) y lineal (1). Con 0 el recorte demora mas al principio y cae bruscamente al final. Con 1 el recorte es completamente lineal. Valores recomendados: 0.3-0.5")]
    public float mezclaLineal = 0.4f;

    [Tooltip("Exponente de la sigmoide. Mayor valor = mas demora al principio y caida mas brusca. Valores recomendados: 3-6")]
    public float exponente = 3f;

    [Tooltip("Si true usa forma personalizada (sigmoide) para el recorte de filas. Si false usa recorte circular puro.")]
    public bool usarFormaPersonalizada = true;


    [Header("Recorte por Deciles")]
    [Tooltip("Si true usa la funcion de deciles en lugar de la sigmoide")]
    public bool usarRecortePorDeciles = false;

    [Tooltip("Porcentaje del recorte total completado al final de cada decil del arco. Debe ser creciente y terminar en 1.")]
    public float[] porcentajeRecortePorDecil = new float[10]
        { 0f, 0f, 0.05f, 0.15f, 0.30f, 0.50f, 0.70f, 0.85f, 0.95f, 1f };
    [Tooltip("Colorea cada decil alternando materiales para facilitar la calibracion")]
    public bool colorearDecilesParaCalibrar = false;


    [Header("Recorte por Lineas Limite")]
    public bool recortarPorLineasLimite = false;
    public List<Transform> lineasLimite = new List<Transform>();
    public float margenLineaLimite = 0f;


    [Header("Configuración de Alzada")]
    public RangoAlzada[] rangosDeAlzada;

    [Header("Pasillos verticales sueltos")]
    [Tooltip("Distancias en metros sobre el arco de la fila 0")]
    public List<float> distanciasPasillosSueltos = new List<float>();
    public float anchoPasilloSuelto = 1.2f;
    public Material materialPasilloSuelto;


    [Header("Verjas de separacion")]
    [Tooltip("Distancias en metros sobre el arco de la fila 0 donde va cada verja")]
    public List<float> distanciasVerjas = new List<float>();
    public float alturaVerja = 3f;
    public float diametroPosteGrueso = 0.10f;
    public float diametroPosteFino = 0.02f;
    [Tooltip("Cada cuantos escalones va un poste grueso")]
    public int escalonesEntrePostesGruesos = 7;
    [Tooltip("Postes finos entre dos gruesos")]
    public int postesFinosEntreGruesos = 20;
    public Material materialVerja;


    [Header("Vómitos")]
    public int vomitosPorLinea = 1;
    public bool tieneSegundaLinea = false;
    public float anchoPasilloVomito = 2.0f;
    public int altoBocaVomito = 4;
    public int filaInicioBocaVomito = 5;
    public int filaInicioBoca2 = 25;
    public float metrosLibresAlrededor = 0.5f;
    [Tooltip("Si es false, el vomito no genera pasillo vertical en toda la altura")]
    public bool posicionVomitoDeterminaPosicionPasillo = true;
    [Tooltip("Filas sin asientos arriba y abajo del hueco, solo en el ancho del vomito")]
    public int filasSinAsientosArribaYAbajoDelVomito = 3;


    [Header("Posiciones explícitas de vómitos")]
    [Tooltip("Distancias en metros sobre el arco de la fila 0. Si está vacía, se reparten homogéneamente")]
    public List<float> distanciasVomitosLinea1 = new List<float>();
    [Tooltip("Si está vacía, la segunda línea usa las mismas posiciones que la primera")]
    public List<float> distanciasVomitosLinea2 = new List<float>();

    [Header("Muros de Vómitos")]
    public bool generarMurosVomitos = true;
    public float alturaMuroVomito = 1.5f;
    public Material MaterialMuroVomito;

    [Header("Paraavalanchas")]
    public bool generarParaavalanchas = true;
    public int filaInicioPara = 10;
    public int frecuenciaFilasPara = 10;
    public float distanciaEntrePares = 4.0f;
    public float anchoDelPar = 4f;
    public float ajusteAlturaParaavalancha = 0.45f;


    [Header("Muros")]
    public bool generarMuroDelantero = true;
    //public bool generarMurosLaterales = true;
    public bool generarMuroLateralInicio = true;
    public bool generarMuroLateralFin = true;
    public bool generarMuroSuperior = true;
    public float alturaMuro = 1.0f;
    public float alturaMuroSuperior = 2.0f;
    public float alturaMuroFrontal = 0.20f;
    public bool generarBaranda = true;
    public GameObject PrefabBaranda;
    public Material MaterialMuro;
    public bool generarPisoFrontal = false;
    public float profundidadPisoFrontal = 0.8f;
    public Material materialPisoFrontal;
    public float grosor = 0.2f;

    [Header("Baranda Frontal")]
    public bool generarBarandaFrontal = false;
    public GameObject prefabBaranda;
    public float alturaBaranda = 0.9f;
    public float offsetPivotBaranda = 0.75f;

    [Header("Alambrado Frontal")]
    public bool generarAlambradoFrontal = false;
    public GameObject prefabAlambrado;
    public float alturaAlambrado = 2.5f;
    public float espaciadoAlambrado = 4f;
    public float offsetPivotAlambrado = 0f;
    public float offsetRadialAlambrado = 0f;
    public Vector3 rotacionAlambrado = Vector3.zero;

    [Header("Pasillo Superior")]
    public bool generarPasilloSuperior = false;
    public float anchoPasilloSuperior = 2f;
    public Material materialPasilloSuperior;


    [Header("Soportes Estructurales")]
    public bool generarSoportes = false;
    public float separacionSoportes = 5f;
    public Material MaterialVigas;

    [Header("Viga Vertical Interior")]
    public int filaVigaVerticalInterior = 5;
    public float alturaVigaVerticalInterior = 2f;

    [Header("Viga Vertical Exterior")]
    public int filaVigaVerticalExterior = 20;
    public float alturaVigaVerticalExterior = 4f;

    [Header("Viga Diagonal")]
    public int filaArranqueDiagonal = 3;
    public float mordidaViga = 0.05f;

    [Header("Prolongacion de la viga diagonal")]
    public bool prolongarVigaDiagonal = false;
    [Tooltip("Objeto cuya Y define hasta donde baja la viga. Si es null usa ground0Level")]
    public Transform referenciaNivelViga;
    [Tooltip("Metros que la viga penetra por debajo de ese nivel")]
    public float penetracionViga = 0.3f;

    [Header("Viga Horizontal")]
    public bool tieneVigaHorizontal = true;

    [Header("Secciones Transversales")]
    public float anchoViga = 0.2f;
    public float altoViga = 0.2f;
    public float anchoVigaDiagonal = 0.2f;
    public float altoVigaDiagonal = 0.3f;

    [Header("Vigas Transversales")]
    public bool tieneVigasTransversales = true;
    public float alturaUnionVigasInteriores = 1.5f;
    public float alturaUnionVigasExteriores = 3.5f;
    public float anchoVigaTransversal = 0.2f;
    public float altoVigaTransversal = 0.2f;

    [Header("Escalera Vómito")]
    public bool generarEscaleraVomito = false;
    public int numPrefabsEscalera = 2;
    public float altoEscalonVomito = 0.40f;//ojo que 0,4 es la altura del prefab entero no de cada escalon
    public float profundidadEscalonVomito = 0.8f;//es la profundidad del prefab
    public bool generarBarandillaEscalera = false;
    public Material materialBarandilla;


    [Header("Boca Logística")]
    public bool generarBocaLogistica = false;
    public float anguloBocaLogistica = 45f;
    public float anchoBocaLogistica = 5f; // en metros
    public float altoBocaLogistica = 5f;  // en metros
    public float grosorParedBocaLogistica = 0.2f;
    public Material materialBocaLogistica;
    public Material materialMuroBocaLogistica;

    [Header("Nivel del Suelo")]
    public Transform ground0Level;

    [HideInInspector]
    public float metrosLinealesCalculados = 0f;

    private float[] _longAcumInterior;
    private float _longitudTotalInterior;

    // Variable de instancia
    [System.NonSerialized]
    public Dictionary<(int fila, int columna, int asiento), GameObject> mapaObjetos =
    new Dictionary<(int, int, int), GameObject>();

    [System.NonSerialized]
    public Dictionary<(int fila, int columna, int asiento), Vector3> mapaPosiciones =
    new Dictionary<(int, int, int), Vector3>();


    [System.Serializable]
    public struct OverrideParametrosCodo
    {
        public EstadioConfigurator.TipoConfiguracion variante;
        public float radioInferior;
        public int filasMaximas;
        public int filasMinimas;
    }

    [Header("Overrides por Variante")]
    public List<OverrideParametrosCodo> overridesParametros = new List<OverrideParametrosCodo>();


    [Header("Publicacion al Techo")]
    public bool publicarCoronamientoTecho = true;
    public string idSectorParaTecho = "codo";

    private readonly List<Vector3> coronamiento = new List<Vector3>();

    public bool PublicaAnclajesTecho => false;

    private float _gradosPorFranja;

    public GeometriaSoporte GeometriaDelSoporte => default;

    public RolEstructuralTecho RolEnElTecho => RolEstructuralTecho.Codo;
    public string IdParaTecho => idSectorParaTecho;
    public IReadOnlyList<Vector3> CabezasTensoresLocales => System.Array.Empty<Vector3>();
    public IReadOnlyList<Vector3> CoronamientoLocal =>
publicarCoronamientoTecho ? (IReadOnlyList<Vector3>)coronamiento : System.Array.Empty<Vector3>();

    public Transform TransformSector => transform;

    private List<float> _angulosPasillosSueltos;

    [ContextMenu("Generar Codo")]

    void Start()
    {
        //if (Application.isPlaying)
        //GenerarCodo();
    }

    public void GenerarCodo()
    {
        mapaPosiciones.Clear();
        mapaObjetos.Clear();

        if (BlockPlateaCurva == null) return;

        Transform contenedorViejo = transform.Find("Contenedor_Codo_Superior");
        if (contenedorViejo != null)
            DestroyImmediate(contenedorViejo.gameObject);

        GameObject contenedor = new GameObject("Contenedor_Codo_Superior");
        contenedor.transform.SetParent(this.transform, false);
        contenedor.tag = "SectorEstadio";

        int pasos = 900;

        // Calcular tabla de longitudes de la fila mas larga
        float[] longAcumFilaLarga = new float[pasos + 1];

        // Calcular tabla de longitudes del arco interior (fila 0)

        _longAcumInterior = new float[pasos + 1];
        _longAcumInterior[0] = 0f;
        for (int g = 1; g <= pasos; g++)
        {
            float aA = (g - 1) * (anguloTotal / pasos);
            float aB = g * (anguloTotal / pasos);
            Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radioInferior, 0));
            Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radioInferior, 0));
            _longAcumInterior[g] = _longAcumInterior[g - 1] + Vector3.Distance(pA, pB);
        }
        _longitudTotalInterior = _longAcumInterior[pasos];

        CachearAngulosPasillos();

        CachearFranjas();

        longAcumFilaLarga[0] = 0f;

        int filaLarga = filasMaximas - 1;

        for (int g = 1; g <= pasos; g++)
        {
            float aA = (g - 1) * (anguloTotal / pasos);
            float aB = g * (anguloTotal / pasos);
            Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radioInferior + filaLarga * anchoEscalon, filaLarga));
            Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radioInferior + filaLarga * anchoEscalon, filaLarga));
            longAcumFilaLarga[g] = longAcumFilaLarga[g - 1] + Vector3.Distance(pA, pB);
        }

        // Calcular angulos de vomitos
        //List<float> angulosVomitos = new List<float>();
        //for (int v = 1; v <= vomitosPorLinea; v++)
        //{
        //    float distObjetivo = longAcumFilaLarga[pasos] * v / (vomitosPorLinea + 1);
        //    float paso = BuscarAngulo(longAcumFilaLarga, distObjetivo, pasos);
        //    angulosVomitos.Add(paso * (anguloTotal / pasos));
        //}

        List<float> angulosVomitos1 = AngulosVomitos(longAcumFilaLarga, pasos, distanciasVomitosLinea1);
        List<float> angulosVomitos2 = (distanciasVomitosLinea2 != null && distanciasVomitosLinea2.Count > 0)
            ? AngulosVomitos(longAcumFilaLarga, pasos, distanciasVomitosLinea2)
            : angulosVomitos1;

        // Construir mapa de celdas
        //List<Celda> mapa = ConstruirMapa(angulosVomitos);
        List<Celda> mapa = ConstruirMapa(angulosVomitos1, angulosVomitos2);


        // Instanciar hormigon segun mapa
        foreach (Celda celda in mapa)
        {
            float radioInterno = radioInferior + (celda.fila * anchoEscalon);
            float radioExterno = radioInterno + anchoEscalon;

            if (celda.tipo == TipoCelda.Vacio) continue;

            if (generarBocaLogistica && EsZonaBocaLogistica(celda.angStart, celda.angEnd, celda.fila)) continue;

            
            if (celda.tipo == TipoCelda.Escalera)
            {
                Vector3 pA = transform.TransformPoint(CalcularPunto(celda.angStart, radioInterno, celda.fila));
                Vector3 pB = transform.TransformPoint(CalcularPunto(celda.angEnd, radioInterno, celda.fila));
                Vector3 pC = transform.TransformPoint(CalcularPunto(celda.angStart, radioExterno, celda.fila));
                Vector3 pD = transform.TransformPoint(CalcularPunto(celda.angEnd, radioExterno, celda.fila));

                Vector3 posicion = (pA + pB + pC + pD) / 4f;
                Vector3 dirHaciaAfuera = (((pC + pD) / 2f) - ((pA + pB) / 2f)).normalized;

                GameObject escaleraObj = Instantiate(Escalera, contenedor.transform);
                escaleraObj.transform.position = posicion;
                escaleraObj.transform.rotation = Quaternion.LookRotation(dirHaciaAfuera, Vector3.up);
                escaleraObj.transform.localScale = Vector3.one;
                AplicarMaterialATodo(escaleraObj, GrisCemento);
            }
            else
            {
                Vector3 w1 = transform.TransformPoint(CalcularPunto(celda.angStart, radioInterno, celda.fila));
                Vector3 w2 = transform.TransformPoint(CalcularPunto(celda.angEnd, radioInterno, celda.fila));
                Vector3 w3 = transform.TransformPoint(CalcularPunto(celda.angStart, radioExterno, celda.fila));
                Vector3 w4 = transform.TransformPoint(CalcularPunto(celda.angEnd, radioExterno, celda.fila));

                GameObject bloqueObj = Instantiate(BlockPlateaCurva, contenedor.transform);

                mapaObjetos[(celda.fila, celda.columna, 0)] = bloqueObj;

                mapaPosiciones[(celda.fila, celda.columna, 0)] = bloqueObj.transform.position;

                Collider col = bloqueObj.GetComponent<Collider>();

                if (col != null) col.enabled = true;

                mapaObjetos[(celda.fila, celda.columna, 0)] = bloqueObj;
               
                ConfigurarEscalon(bloqueObj, w1, w2, w3, w4, celda.fila);
                
                float angMedio = (celda.angStart + celda.angEnd) / 2f;
                bool esPasilloVertical = EsPasilloSueltoCodo(angMedio, celda.fila);

                Material matAUsar;

                if (colorearDecilesParaCalibrar)
                {
                    float tCelda = angMedio / anguloTotal;
                    if (invertirSentido) tCelda = 1f - tCelda;
                    int decil = Mathf.Clamp(Mathf.FloorToInt(tCelda * 10f), 0, 9);
                    matAUsar = (decil % 2 == 0) ? Rojo : Azul;
                }
                else if (esPasilloVertical && materialPasilloSuelto != null)
                {
                    matAUsar = materialPasilloSuelto;
                }

                else if (celda.tipo == TipoCelda.BloqueLibre)
                {
                    matAUsar = GrisCemento;
                }
                else
                {
                    Material matFranja = MaterialDeFranja(angMedio);
                    matAUsar = matFranja != null ? matFranja : Material;
                }

                AplicarMaterialATodo(bloqueObj, matAUsar);

            }

        }

        // Loop de asientos y paraavalanchas
        for (int f = 0; f < filasMaximas; f++)
        {

            float[] longitudesAcumuladas = new float[pasos + 1];

            longitudesAcumuladas[0] = 0f;
            int pasoMaximoFila = 0;
            int pasoInicioFila = 0;

            for (int g = 1; g <= pasos; g++)
            {
                float anguloActual = g * (anguloTotal / pasos);

                if (FilasEnAngulo(anguloActual) > f)
                {
                    pasoInicioFila = g - 1;
                    break;
                }
            }

            for (int g = pasoInicioFila + 1; g <= pasos; g++)
            {
                float anguloActual = g * (anguloTotal / pasos);
                float anguloAnterior = (g - 1) * (anguloTotal / pasos);

                if (FilasEnAngulo(anguloActual) <= f)
                {
                    pasoMaximoFila = g - 1;
                    break;
                }
                pasoMaximoFila = g;

                Vector3 puntoAnterior = transform.TransformPoint(CalcularPunto(anguloAnterior, radioInferior + f * anchoEscalon, f));
                Vector3 puntoActual = transform.TransformPoint(CalcularPunto(anguloActual, radioInferior + f * anchoEscalon, f));
                longitudesAcumuladas[g] = longitudesAcumuladas[g - 1] + Vector3.Distance(puntoAnterior, puntoActual);
            }



            if (pasoMaximoFila == 0) continue;

            float longitudTotal = longitudesAcumuladas[pasoMaximoFila];

            if (longitudTotal < 0.5f) continue;

            float radioCentro = radioInferior + f * anchoEscalon + anchoEscalon * 0.3f;
            float altoEscalonFila = altoEscalon * ObtenerFactorParaFila(f);

            // Paraavalanchas
            bool correspondeParaEnEstaFila = !esCodoPlatea && generarParaavalanchas && PrefabParaavalanchas != null &&
                                            f >= filaInicioPara &&
                                            (f - filaInicioPara) % frecuenciaFilasPara == 0;

            if (correspondeParaEnEstaFila)
            {
                int nivelZigZag = (f - filaInicioPara) / frecuenciaFilasPara;
                float desplazamientoZigZag = (nivelZigZag % 2 == 0) ? 0 : distanciaEntrePares;

                float distanciaActual = 0f;

                while (distanciaActual < longitudTotal)
                {
                    float restoX = (distanciaActual - desplazamientoZigZag) % (distanciaEntrePares * 2);
                    if (restoX < 0) restoX += distanciaEntrePares * 2;

                    if (restoX < 0.1f || restoX > (distanciaEntrePares * 2) - 0.1f)
                    {
                        float[] offsetsPar = { -anchoDelPar / 2f, anchoDelPar / 2f };
                        foreach (float off in offsetsPar)
                        {
                            

                            float distPara = distanciaActual + off;
                            if (distPara < 0 || distPara > longitudTotal) continue;

                            float pasoPara = BuscarAngulo(longitudesAcumuladas, distPara, pasoMaximoFila);
                            float anguloPara = pasoPara * (anguloTotal / pasos);

                            // Chequeo boca logistica
                            if (generarBocaLogistica && EsZonaBocaLogistica(anguloPara - 0.1f, anguloPara + 0.1f, f)) continue;

                            Vector3 posPara = transform.TransformPoint(CalcularPunto(anguloPara, radioCentro, f));

                            //ACA AGREGUE EL AJUSTE ALTURA
                            posPara.y += altoEscalonFila + ajusteAlturaParaavalancha;

                            // Orientacion perpendicular al arco (misma que el escalon)
                            Vector3 pInt = transform.TransformPoint(CalcularPunto(anguloPara, radioInferior, f));
                            Vector3 pExt = transform.TransformPoint(CalcularPunto(anguloPara, radioInferior + anchoEscalon * filasMaximas, f));
                            Vector3 dirRadial = (pExt - pInt).normalized;

                            // Buscar celda para el color
                            Celda? celdaPara = null;
                            foreach (Celda c in mapa)
                            {
                                if (c.fila == f && anguloPara >= c.angStart && anguloPara <= c.angEnd)
                                {
                                    celdaPara = c;
                                    break;
                                }
                            }
                            
                            Material matPara;
                            if (celdaPara != null && celdaPara.Value.tipo == TipoCelda.BloqueLibre)
                            {
                                matPara = GrisCemento;
                            }
                            else
                            {
                                Material matFranja = MaterialDeFranja(anguloPara);
                                matPara = matFranja != null ? matFranja : Material;
                            }

                            if (generarBocaLogistica && EsZonaBocaLogistica(anguloPara - 0.1f, anguloPara + 0.1f, f)) continue;

                            GameObject para = Instantiate(PrefabParaavalanchas, contenedor.transform);

                            para.transform.position = posPara;
                            
                            para.transform.rotation = Quaternion.LookRotation(dirRadial, Vector3.up);

                            AplicarMaterialATodo(para, matPara);
                        }
                    }
                    distanciaActual += anchoEscalon;
                }
            }

            // Asientos
            if (esCodoPlatea && f>= filaInicioAsientos && FilaLlevaAsiento(f))
            {
                int cuantosAsientos = Mathf.FloorToInt(longitudTotal / 0.5f);

                for (int a = 0; a < cuantosAsientos; a++)
                {
                    float distanciaObjetivo = (a + 0.5f) * 0.5f;
                    float paso = BuscarAngulo(longitudesAcumuladas, distanciaObjetivo, pasoMaximoFila);
                    float angulo = paso * (anguloTotal / pasos);

                    Celda? celdaEncontrada = null;
                    foreach (Celda c in mapa)
                    {
                        if (c.fila == f && angulo >= c.angStart && angulo <= c.angEnd)
                        {
                            celdaEncontrada = c;
                            break;
                        }
                    }

                    if (celdaEncontrada == null || celdaEncontrada.Value.tipo != TipoCelda.Bloque)
                        continue;

                    float deltaA = 0.5f;
                    float anguloA = Mathf.Max(0, angulo - deltaA);
                    float anguloB = Mathf.Min(anguloTotal, angulo + deltaA);

                    Vector3 puntoA = transform.TransformPoint(CalcularPunto(anguloA, radioCentro, f));
                    Vector3 puntoB = transform.TransformPoint(CalcularPunto(anguloB, radioCentro, f));
                    Vector3 posicion = transform.TransformPoint(CalcularPunto(angulo, radioCentro, f));
                    Vector3 tangente = (puntoB - puntoA).normalized;

                    if (generarBocaLogistica && EsZonaBocaLogistica(angulo - 0.1f, angulo + 0.1f, f)) continue;


                    //if (EsPasilloSueltoCodo(angulo, f)) continue;

                    float margenAsiento = GradosParaAncho(0.5f, f) / 2f;
                    if (EsPasilloSueltoCodo(angulo, f, margenAsiento)) continue;

                    Material matAsiento = MaterialDeFranja(angulo);

                    UbicarAsiento(posicion, tangente, contenedor, celdaEncontrada.Value.fila, celdaEncontrada.Value.columna, a, matAsiento);
                    
                }
            }
        }

        if (generarMuroDelantero) GenerarMuroDelantero(contenedor, pasos);

        GenerarPisoFrontal(contenedor);

        
        GenerarMurosLaterales(contenedor);

        GenerarPasilloSuperior(contenedor);

        if (generarMuroSuperior) GenerarMuroSuperior(contenedor, mapa);

        //if (generarMurosVomitos) GenerarMurosVomitos(contenedor, angulosVomitos);
        if (generarMurosVomitos) GenerarMurosVomitos(contenedor, angulosVomitos1, angulosVomitos2, mapa);


        GenerarVerjas(contenedor);

        if (generarAlambradoFrontal && prefabAlambrado != null)
        {
            GenerarAlambradoFrontal(contenedor);
        }


        if (generarBocaLogistica)
        {
            List<Vector3> puntosIzq, puntosDer;
            CrearParedTriangularBocaLogistica(contenedor, out puntosIzq, out puntosDer);
            CrearMuroBocaLogistica(contenedor, puntosIzq, puntosDer);
        }


        if (generarSoportes)
        {
            GenerarSoportesCodo(contenedor);

            GenerarVigasTransversalesCodo(contenedor);
        }

        CachearCoronamientoCodo();


        Debug.Log($"{gameObject.name}: {contenedor.GetComponentsInChildren<Transform>().Length} objetos");

        foreach (Transform hijo in contenedor.GetComponentsInChildren<Transform>())
        {
            if (hijo.gameObject != contenedor && Application.isPlaying)
                hijo.gameObject.isStatic = true;
        }

        if (Application.isPlaying)
            StaticBatchingUtility.Combine(contenedor);


        CalcularMetrosLinealesInternos();
    }

    Vector3 CalcularPunto(float angulo, float radio, int fila)
    {
        float rad = angulo * Mathf.Deg2Rad;
        float x = radio * Mathf.Cos(rad);
        float z = radio * Mathf.Sin(rad);
        float y = CalcularAlturaAcumulada(fila);
        return new Vector3(x, y, z);
    }


    float CalcularAlturaAcumulada(int fila)
    {
        float altura = 0f;
        for (int i = 0; i < fila; i++)
            altura += altoEscalon * ObtenerFactorParaFila(i);
        return altura;
    }

    float ObtenerFactorParaFila(int fila)
    {
        float factor = 1.0f;
        if (rangosDeAlzada == null || rangosDeAlzada.Length == 0) return factor;
        foreach (var rango in rangosDeAlzada)
        {
            if (fila >= rango.filaInicio) factor = rango.multiplicador;
        }
        return factor;
    }

    //List<Celda> ConstruirMapa(List<float> angulosVomitos)
    List<Celda> ConstruirMapa(List<float> angulosLinea1, List<float> angulosLinea2)
    {
        List<Celda> mapa = new List<Celda>();
        float anguloPorPieza = anguloTotal / cantidadPiezas;

        for (int p = 0; p < cantidadPiezas; p++)
        {
            float angStart = p * anguloPorPieza;
            float angEnd = (p + 1) * anguloPorPieza;
            float anguloMedio = (angStart + angEnd) / 2f;
            int filasEnEstaPieza = FilasEnAngulo(anguloMedio);

            for (int f = 0; f < filasEnEstaPieza; f++)
            {
                //TipoCelda tipo = DeterminarTipo(anguloMedio, f, angulosVomitos);

                TipoCelda tipo = DeterminarTipo(anguloMedio, f, angulosLinea1, angulosLinea2);

                bool esPasillo = (tipo == TipoCelda.Escalera || tipo == TipoCelda.Vacio);

                mapa.Add(new Celda
                {
                    columna = p,
                    fila = f,
                    tipo = tipo,
                    angStart = angStart,
                    angEnd = angEnd,
                    esPasillo = esPasillo
                });
            }
        }

        return mapa;
    }

    TipoCelda DeterminarTipo(float anguloMedio, int fila,
    List<float> angulosLinea1, List<float> angulosLinea2)
    {
        TipoCelda r = EvaluarLineaVomitos(anguloMedio, fila, angulosLinea1, filaInicioBocaVomito);
        if (r != TipoCelda.Bloque) return r;

        if (tieneSegundaLinea)
        {
            r = EvaluarLineaVomitos(anguloMedio, fila, angulosLinea2, filaInicioBoca2);
            if (r != TipoCelda.Bloque) return r;
        }

        return TipoCelda.Bloque;
    }

    TipoCelda EvaluarLineaVomitos(float anguloMedio, int fila,
        List<float> angulos, int filaInicioLinea)
    {
        if (angulos == null || angulos.Count == 0) return TipoCelda.Bloque;

        bool esFilaVomito = fila >= filaInicioLinea && fila < filaInicioLinea + altoBocaVomito;

        int margen = filasSinAsientosArribaYAbajoDelVomito;
        bool esFilaLibre = fila >= filaInicioLinea - margen
                        && fila < filaInicioLinea + altoBocaVomito + margen;

        float gradosPasillo = GradosPasilloVomitoEnFila(filaInicioLinea);
        float gradosLibres = GradosLibresVomitoEnFila(filaInicioLinea);

        foreach (float anguloVomito in angulos)
        {
            float distancia = Mathf.Abs(anguloMedio - anguloVomito);

            if (distancia <= gradosPasillo)
            {
                if (esFilaVomito) return TipoCelda.Vacio;

                if (!posicionVomitoDeterminaPosicionPasillo)
                    return esFilaLibre ? TipoCelda.BloqueLibre : TipoCelda.Bloque;

                if (!esCodoPlatea) return TipoCelda.Bloque;
                return TipoCelda.Escalera;
            }

            if (esFilaVomito && distancia <= gradosPasillo + gradosLibres)
                return esCodoPlatea ? TipoCelda.BloqueLibre : TipoCelda.Bloque;
        }

        return TipoCelda.Bloque;
    }


    //TipoCelda DeterminarTipo(float anguloMedio, int fila, List<float> angulosVomitos)
    //{
    //    bool esFilaVomito1 = (fila >= filaInicioBocaVomito && fila < filaInicioBocaVomito + altoBocaVomito);
    //    bool esFilaVomito2 = tieneSegundaLinea && (fila >= filaInicioBoca2 && fila < filaInicioBoca2 + altoBocaVomito);
    //    bool esFilaVomito = esFilaVomito1 || esFilaVomito2;

    //    int margen = filasSinAsientosArribaYAbajoDelVomito;

    //    bool esFilaLibre1 = (fila >= filaInicioBocaVomito - margen
    //                      && fila < filaInicioBocaVomito + altoBocaVomito + margen);
    //    bool esFilaLibre2 = tieneSegundaLinea
    //                      && (fila >= filaInicioBoca2 - margen
    //                       && fila < filaInicioBoca2 + altoBocaVomito + margen);
    //    bool esFilaLibre = esFilaLibre1 || esFilaLibre2;

    //    // El ancho angular se fija con la fila de inicio de la linea a la que
    //    // pertenece esta celda, no con la fila propia. Asi el hueco conserva
    //    // la misma forma en toda su altura.
    //    int filaReferencia = filaInicioBocaVomito;
    //    if (esFilaVomito2 || esFilaLibre2) filaReferencia = filaInicioBoca2;

    //    float gradosPasillo = GradosPasilloVomitoEnFila(filaReferencia);
    //    float gradosLibres = GradosLibresVomitoEnFila(filaReferencia);

    //    foreach (float anguloVomito in angulosVomitos)
    //    {
    //        float distancia = Mathf.Abs(anguloMedio - anguloVomito);

    //        if (distancia <= gradosPasillo)
    //        {
    //            if (esFilaVomito) return TipoCelda.Vacio;

    //            if (!posicionVomitoDeterminaPosicionPasillo)
    //                return esFilaLibre ? TipoCelda.BloqueLibre : TipoCelda.Bloque;

    //            if (!esCodoPlatea) return TipoCelda.Bloque;
    //            return TipoCelda.Escalera;
    //        }

    //        if (esFilaVomito && distancia <= gradosPasillo + gradosLibres)
    //            return esCodoPlatea ? TipoCelda.BloqueLibre : TipoCelda.Bloque;
    //    }

    //    return TipoCelda.Bloque;
    //}

    float GradosLibresVomitoEnFila(int fila)
    {
        float radio = radioInferior + fila * anchoEscalon;
        float circunferencia = 2f * Mathf.PI * radio;
        if (circunferencia <= 0f) return 0f;
        return (metrosLibresAlrededor / circunferencia) * 360f;
    }


    int FilasEnAngulo(float angulo)
    {
        

        return Mathf.RoundToInt(FilasEnAnguloFloat(angulo));


    }

    //void UbicarAsiento(Vector3 posicion, Vector3 tangente, GameObject contenedor, int fila, int columna, int asiento)
    //{
    //    float distanciaCentroACaraSuperiorBloque = altoEscalon / 2f; // altoEscalon es el equivalente en codos
    //    float yButaca = distanciaCentroACaraSuperiorBloque + elevacionCanio;

    //    Vector3 dirRadial = (posicion - transform.position);
    //    dirRadial.y = 0;
    //    dirRadial.Normalize();

    //    GameObject asientoObj = Instantiate(AsientoPlatea);
    //    asientoObj.transform.localScale = Vector3.one;
    //    asientoObj.transform.position = posicion + (Vector3.up * yButaca) + dirRadial * offsetZButaca;
    //    asientoObj.transform.rotation = Quaternion.LookRotation(tangente, Vector3.up);
    //    asientoObj.transform.Rotate(0, 180, 0);
    //    asientoObj.transform.SetParent(contenedor.transform, true);
    //    AplicarMaterialATodo(asientoObj, Material);
    //    mapaObjetos[(fila, columna, asiento)] = asientoObj;
    //}

    void UbicarAsiento(Vector3 posicion, Vector3 tangente, GameObject contenedor,
    int fila, int columna, int asiento, Material mat)
    {
        float distanciaCentroACaraSuperiorBloque = altoEscalon / 2f;
        float yButaca = distanciaCentroACaraSuperiorBloque + elevacionCanio;

        Vector3 dirRadial = (posicion - transform.position);
        dirRadial.y = 0;
        dirRadial.Normalize();

        GameObject asientoObj = Instantiate(AsientoPlatea);
        asientoObj.transform.localScale = Vector3.one;
        asientoObj.transform.position = posicion + (Vector3.up * yButaca) + dirRadial * offsetZButaca;
        asientoObj.transform.rotation = Quaternion.LookRotation(tangente, Vector3.up);
        asientoObj.transform.Rotate(0, 180, 0);
        asientoObj.transform.SetParent(contenedor.transform, true);
        AplicarMaterialATodo(asientoObj, mat != null ? mat : Material);
        mapaObjetos[(fila, columna, asiento)] = asientoObj;
    }


    float BuscarAngulo(float[] longitudesAcumuladas, float distanciaObjetivo, int anguloMaximo)
    {
        for (int g = 1; g <= anguloMaximo; g++)
        {
            if (longitudesAcumuladas[g] >= distanciaObjetivo)
            {
                float t = (distanciaObjetivo - longitudesAcumuladas[g - 1]) /
                          (longitudesAcumuladas[g] - longitudesAcumuladas[g - 1]);
                return Mathf.Lerp(g - 1, g, t);
            }
        }
        return anguloMaximo;
    }

    void ConfigurarEscalon(GameObject pieza, Vector3 w1, Vector3 w2, Vector3 w3, Vector3 w4, int fila)
    {
        ProBuilderMesh mesh = pieza.GetComponentInChildren<ProBuilderMesh>();
        if (mesh == null) return;

        pieza.transform.position = Vector3.zero;
        pieza.transform.rotation = Quaternion.identity;

        Vector3[] vertices = mesh.positions.ToArray();
        for (int i = 0; i < vertices.Length; i++)
        {
            float xOrig = vertices[i].x;
            float zOrig = vertices[i].z;
            bool esArriba = vertices[i].y > 0.1f;

            Vector3 destino;
            if (xOrig <= 0.5f && zOrig <= 0.5f) destino = w1;
            else if (xOrig > 0.5f && zOrig <= 0.5f) destino = w2;
            else if (xOrig <= 0.5f && zOrig > 0.5f) destino = w3;
            else destino = w4;

            if (esArriba) destino.y += altoEscalon * ObtenerFactorParaFila(fila);

            vertices[i] = pieza.transform.InverseTransformPoint(destino);
        }
        mesh.positions = vertices;
        mesh.ToMesh();
        mesh.Refresh();

        foreach (var face in mesh.faces)
            face.Reverse();

        mesh.ToMesh();
        mesh.Refresh();
    }

    void AplicarMaterialATodo(GameObject obj, Material mat)
    {
        foreach (var r in obj.GetComponentsInChildren<MeshRenderer>())
            r.sharedMaterial = mat;
    }


    void GenerarMuroDelantero(GameObject contenedor, int pasos, float grosor = 0.2f)
    {        
        int segmentos = cantidadPiezas;
        float anguloPorSegmento = anguloTotal / segmentos;

        Vector3[] sInner = new Vector3[segmentos + 1];
        Vector3[] sOuter = new Vector3[segmentos + 1];
        Vector3[] sDirRadial = new Vector3[segmentos + 1];

        //for (int s = 0; s <= segmentos; s++)
        //{
        //    float angulo = s * anguloPorSegmento;

        //    float rad = angulo * Mathf.Deg2Rad;

        //    Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));

        //    Vector3 pOuter = new Vector3((radioInferior - profundidadPisoFrontal - grosor) * Mathf.Cos(rad), 0f, (radioInferior - profundidadPisoFrontal) * Mathf.Sin(rad));

        //    Vector3 pInner = new Vector3((radioInferior - profundidadPisoFrontal) * Mathf.Cos(rad), 0f, (radioInferior - profundidadPisoFrontal + grosor) * Mathf.Sin(rad));

        //    sOuter[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pOuter));
        //    sInner[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pInner));
        //    sDirRadial[s] = dirRadial;
        //}

        for (int s = 0; s <= segmentos; s++)
        {
            float angulo = s * anguloPorSegmento;

            Vector3 pOuter = CalcularPunto(angulo, radioInferior - profundidadPisoFrontal, 0);
            Vector3 pInner = CalcularPunto(angulo, radioInferior - profundidadPisoFrontal + grosor, 0);
            pOuter.y = 0f;
            pInner.y = 0f;

            Vector3 dirRadial = (pInner - pOuter).normalized;

            sOuter[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pOuter));
            sInner[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pInner));
            sDirRadial[s] = dirRadial;
        }


        // Precalcular zona de boca logistica
        float anguloIzqBoca = 0f;
        float anguloDerBoca = 0f;
        if (generarBocaLogistica)
        {
            float circunferencia = 2f * Mathf.PI * radioInferior;
            float gradosBoca = (anchoBocaLogistica / circunferencia) * 360f;
            anguloIzqBoca = anguloBocaLogistica - gradosBoca / 2f;
            anguloDerBoca = anguloBocaLogistica + gradosBoca / 2f;
        }

        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normales = new List<Vector3>();
        List<int> triangulos = new List<int>();

        for (int s = 0; s < segmentos; s++)
        {
            // Saltear segmentos en la zona de la boca logistica
            if (generarBocaLogistica)
            {
                float anguloS0 = s * anguloPorSegmento;
                float anguloS1 = (s + 1) * anguloPorSegmento;
                if (anguloS0 >= anguloIzqBoca && anguloS1 <= anguloDerBoca)
                    continue;
            }

            Vector3 i0 = sInner[s], i1 = sInner[s + 1];
            Vector3 o0 = sOuter[s], o1 = sOuter[s + 1];
            Vector3 nLi = sDirRadial[s], nRi = sDirRadial[s + 1];
            Vector3 nLo = -sDirRadial[s], nRo = -sDirRadial[s + 1];
            float h = alturaMuroFrontal;
            int base_i;

            // --- Cara interior ---
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0, i0 + Vector3.up * h, i1, i1 + Vector3.up * h });
            normales.AddRange(new[] { nLi, nLi, nRi, nRi });
            triangulos.AddRange(new[] {
            base_i, base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });

            // --- Cara exterior ---
            base_i = vertices.Count;
            vertices.AddRange(new[] { o0, o0 + Vector3.up * h, o1, o1 + Vector3.up * h });
            normales.AddRange(new[] { nLo, nLo, nRo, nRo });
            triangulos.AddRange(new[] {
            base_i, base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });

            // --- Techo ---
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0 + Vector3.up * h, o0 + Vector3.up * h, i1 + Vector3.up * h, o1 + Vector3.up * h });
            normales.AddRange(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            triangulos.AddRange(new[] {
            base_i, base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });

            // --- Piso ---
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0, o0, i1, o1 });
            normales.AddRange(new[] { Vector3.down, Vector3.down, Vector3.down, Vector3.down });
            triangulos.AddRange(new[] {
            base_i, base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });
        }

        // --- Tapa lateral inicial (angulo = 0) ---
        {
            float rad = 0f;
            Vector3 normal = new Vector3(Mathf.Sin(rad), 0f, -Mathf.Cos(rad));
            Vector3 i0 = sInner[0], o0 = sOuter[0];
            int base_i = vertices.Count;
            vertices.AddRange(new[] { i0, o0, i0 + Vector3.up * alturaMuro, o0 + Vector3.up * alturaMuro });
            normales.AddRange(new[] { normal, normal, normal, normal });
            triangulos.AddRange(new[] {
            base_i, base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });
        }

        // --- Tapa lateral final (angulo = anguloTotal) ---
        {
            float rad = anguloTotal * Mathf.Deg2Rad;
            Vector3 normal = new Vector3(-Mathf.Sin(rad), 0f, Mathf.Cos(rad));
            Vector3 i1 = sInner[segmentos], o1 = sOuter[segmentos];
            int base_i = vertices.Count;
            vertices.AddRange(new[] { i1, o1, i1 + Vector3.up * alturaMuro, o1 + Vector3.up * alturaMuro });
            normales.AddRange(new[] { normal, normal, normal, normal });
            triangulos.AddRange(new[] {
            base_i, base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.normals = normales.ToArray();
        mesh.triangles = triangulos.ToArray();

        GameObject muroGO = new GameObject("Muro_Delantero");
        muroGO.transform.SetParent(contenedor.transform);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;
        muroGO.AddComponent<MeshFilter>().mesh = mesh;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuro;

        // Baranda
        if (generarBaranda && PrefabBaranda != null)
        {
            int pasosMesh = 900;
            float[] longAcum = new float[pasosMesh + 1];
            longAcum[0] = 0f;
            for (int g = 1; g <= pasosMesh; g++)
            {
                float aA = (g - 1) * (anguloTotal / pasosMesh);
                float aB = g * (anguloTotal / pasosMesh);
                Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radioInferior, 0));
                Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radioInferior, 0));
                longAcum[g] = longAcum[g - 1] + Vector3.Distance(pA, pB);
            }
            float longitudTotal = longAcum[pasosMesh];
            float espaciadoBaranda = 1.0f;
            float distancia = 0f;
            while (distancia < longitudTotal - espaciadoBaranda / 2f)
            {
                float paso = BuscarAngulo(longAcum, distancia, pasosMesh);
                float angulo = paso * (anguloTotal / pasosMesh);

                // Saltear barandas en zona de boca logistica
                if (generarBocaLogistica && angulo >= anguloIzqBoca && angulo <= anguloDerBoca)
                {
                    distancia += espaciadoBaranda;
                    continue;
                }
               
                Vector3 pos = transform.TransformPoint(CalcularPunto(angulo, radioInferior - profundidadPisoFrontal, 0));

                pos += Vector3.up * (alturaMuroFrontal + alturaBaranda / 2f);

                float delta = 0.5f;
                float anguloA = Mathf.Max(0, angulo - delta);
                float anguloB = Mathf.Min(anguloTotal, angulo + delta);
                
                Vector3 pA = transform.TransformPoint(CalcularPunto(anguloA, radioInferior - profundidadPisoFrontal, 0));
                Vector3 pB = transform.TransformPoint(CalcularPunto(anguloB, radioInferior - profundidadPisoFrontal, 0));


                Vector3 tangente = (pB - pA).normalized;
                GameObject baranda = Instantiate(PrefabBaranda, contenedor.transform);
                //baranda.transform.position = pos;
                baranda.transform.position = pos + tangente * offsetPivotBaranda;
                baranda.transform.rotation = Quaternion.LookRotation(tangente, Vector3.up);
                distancia += espaciadoBaranda;
            }
        }
    }

    void GenerarMurosLaterales(GameObject contenedor)
    {
        float grosor = 0.2f;
        float[] angulos = { 0f, anguloTotal };
        string[] nombres = { "Muro_Lateral_Inicio", "Muro_Lateral_Fin" };

        for (int lado = 0; lado < 2; lado++)
        {
            if (lado == 0 && !generarMuroLateralInicio) continue;
            if (lado == 1 && !generarMuroLateralFin) continue;

            float angulo = angulos[lado];
            float rad = angulo * Mathf.Deg2Rad;
            int filasEnEsteAngulo = FilasEnAngulo(angulo);

            // Normal: tangente al arco en este angulo
            // Inicio apunta "hacia afuera" del arco, Fin en sentido contrario
            Vector3 normal = lado == 0
                ? new Vector3(Mathf.Sin(rad), 0f, -Mathf.Cos(rad))
                : new Vector3(-Mathf.Sin(rad), 0f, Mathf.Cos(rad));

            // Direccion de grosor: hacia afuera del estadio (tangente)
            Vector3 desplazamiento = normal * grosor;

            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normales = new List<Vector3>();
            List<int> triangulos = new List<int>();

            // Precalcular puntos del perfil (cara frontal e interior)
            Vector3[] sFront = new Vector3[filasEnEsteAngulo + 1];
            Vector3[] sBack = new Vector3[filasEnEsteAngulo + 1];

            for (int f = 0; f <= filasEnEsteAngulo; f++)
            {
                float radio = radioInferior + f * anchoEscalon;
                Vector3 pBase = transform.TransformPoint(CalcularPunto(angulo, radio, f));
                Vector3 local = contenedor.transform.InverseTransformPoint(pBase);
                sFront[f] = local;
                sBack[f] = contenedor.transform.InverseTransformPoint(pBase + desplazamiento);
            }

            for (int f = 0; f < filasEnEsteAngulo; f++)
            {
                Vector3 f0 = sFront[f], f1 = sFront[f + 1];
                Vector3 b0 = sBack[f], b1 = sBack[f + 1];
                float h = alturaMuro;
                int base_i;

                // --- Cara frontal (normal hacia afuera) ---
                base_i = vertices.Count;
                vertices.AddRange(new[] { f0, f0 + Vector3.up * h, f1, f1 + Vector3.up * h });
                normales.AddRange(new[] { normal, normal, normal, normal });
                triangulos.AddRange(new[] {
                base_i, base_i + 1, base_i + 2,
                base_i + 1, base_i + 3, base_i + 2
            });

                // --- Cara trasera (normal invertida) ---
                Vector3 normalInv = -normal;
                base_i = vertices.Count;
                vertices.AddRange(new[] { b0, b0 + Vector3.up * h, b1, b1 + Vector3.up * h });
                normales.AddRange(new[] { normalInv, normalInv, normalInv, normalInv });
                triangulos.AddRange(new[] {
                base_i, base_i + 2, base_i + 1,
                base_i + 1, base_i + 2, base_i + 3
            });

                // --- Techo ---
                base_i = vertices.Count;
                vertices.AddRange(new[] { f0 + Vector3.up * h, b0 + Vector3.up * h, f1 + Vector3.up * h, b1 + Vector3.up * h });
                normales.AddRange(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
                triangulos.AddRange(new[] {
                base_i, base_i + 1, base_i + 2,
                base_i + 1, base_i + 3, base_i + 2
            });

                // --- Piso ---
                base_i = vertices.Count;
                vertices.AddRange(new[] { f0, b0, f1, b1 });
                normales.AddRange(new[] { Vector3.down, Vector3.down, Vector3.down, Vector3.down });
                triangulos.AddRange(new[] {
                base_i, base_i + 2, base_i + 1,
                base_i + 1, base_i + 2, base_i + 3
            });
            }

            // --- Tapa inferior (radio interior, borde del arco) ---
            {
                Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));
                Vector3 f0 = sFront[0], b0 = sBack[0];
                int base_i = vertices.Count;
                vertices.AddRange(new[] { f0, b0, f0 + Vector3.up * alturaMuro, b0 + Vector3.up * alturaMuro });
                normales.AddRange(new[] { -dirRadial, -dirRadial, -dirRadial, -dirRadial });
                triangulos.AddRange(new[] {
                base_i, base_i + 2, base_i + 1,
                base_i + 1, base_i + 2, base_i + 3
            });
            }

            // --- Tapa superior (radio exterior, borde exterior del arco) ---
            {
                Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));
                Vector3 fN = sFront[filasEnEsteAngulo], bN = sBack[filasEnEsteAngulo];
                int base_i = vertices.Count;
                vertices.AddRange(new[] { fN, bN, fN + Vector3.up * alturaMuro, bN + Vector3.up * alturaMuro });
                normales.AddRange(new[] { dirRadial, dirRadial, dirRadial, dirRadial });
                triangulos.AddRange(new[] {
                base_i, base_i + 1, base_i + 2,
                base_i + 1, base_i + 3, base_i + 2
            });
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertices.ToArray();
            mesh.normals = normales.ToArray();
            mesh.triangles = triangulos.ToArray();

            GameObject muroGO = new GameObject(nombres[lado]);
            muroGO.transform.SetParent(contenedor.transform);
            muroGO.transform.localPosition = Vector3.zero;
            muroGO.transform.localRotation = Quaternion.identity;
            muroGO.AddComponent<MeshFilter>().mesh = mesh;
            muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuro;
        }
    }

    void GenerarMuroSuperior(GameObject contenedor, List<Celda> mapa)
    {
        float grosor = 0.2f;
        float anguloPorPieza = anguloTotal / cantidadPiezas;

        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normales = new List<Vector3>();
        List<int> triangulos = new List<int>();

        // Precalcular puntos por seccion
        // pInner/pOuter en local del contenedor, dirRadial en world


        // Unity no permite structs locales en C# < 7.3, asi que usamos arrays paralelos
        Vector3[] sInner = new Vector3[cantidadPiezas + 1];
        Vector3[] sOuter = new Vector3[cantidadPiezas + 1];
        Vector3[] sDirRadial = new Vector3[cantidadPiezas + 1];

        for (int p = 0; p <= cantidadPiezas; p++)
        {
            float angulo = p * anguloPorPieza;

            float filasFloat = FilasEnAnguloFloat(angulo);

            int filaBase = (int)filasFloat;
            float fraccion = filasFloat % 1f;

            float yBase = CalcularAlturaAcumulada(filaBase)
                        + fraccion * altoEscalon * ObtenerFactorParaFila(filaBase);
            
            float radio = radioInferior + filasFloat * anchoEscalon + anchoEscalon
            + (generarPasilloSuperior ? anchoPasilloSuperior : 0f);

            float rad = angulo * Mathf.Deg2Rad;
            Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));

            Vector3 pInner = new Vector3(radio * Mathf.Cos(rad), yBase, radio * Mathf.Sin(rad));
            Vector3 pOuter = new Vector3((radio + grosor) * Mathf.Cos(rad), yBase, (radio + grosor) * Mathf.Sin(rad));

            // Pasar a local del contenedor
            sInner[p] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pInner));
            sOuter[p] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pOuter));
            sDirRadial[p] = dirRadial;
        }

        // Construir caras entre secciones contiguas
        for (int p = 0; p < cantidadPiezas; p++)
        {
            Vector3 i0 = sInner[p], i1 = sInner[p + 1];
            Vector3 o0 = sOuter[p], o1 = sOuter[p + 1];
            Vector3 nL = -sDirRadial[p], nR = -sDirRadial[p + 1]; // normales interior
            Vector3 nLo = sDirRadial[p], nRo = sDirRadial[p + 1]; // normales exterior
            float h = alturaMuroSuperior;

            int base_i = vertices.Count;

            // --- Cara interior (normal hacia adentro del arco) ---
            vertices.AddRange(new[] {
            i0,              i0 + Vector3.up * h,
            i1,              i1 + Vector3.up * h
        });
            normales.AddRange(new[] { nL, nL, nR, nR });
            triangulos.AddRange(new[] {
            base_i,     base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });

            base_i = vertices.Count;

            // --- Cara exterior (normal hacia afuera) ---
            vertices.AddRange(new[] {
            o0,              o0 + Vector3.up * h,
            o1,              o1 + Vector3.up * h
        });
            normales.AddRange(new[] { nLo, nLo, nRo, nRo });
            triangulos.AddRange(new[] {
            base_i,     base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });

            base_i = vertices.Count;

            // --- Techo (normal hacia arriba) ---
            vertices.AddRange(new[] {
            i0 + Vector3.up * h, o0 + Vector3.up * h,
            i1 + Vector3.up * h, o1 + Vector3.up * h
        });
            normales.AddRange(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            triangulos.AddRange(new[] {
            base_i,     base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });

            base_i = vertices.Count;

            // --- Piso (normal hacia abajo) ---
            vertices.AddRange(new[] { i0, o0, i1, o1 });
            normales.AddRange(new[] { Vector3.down, Vector3.down, Vector3.down, Vector3.down });
            triangulos.AddRange(new[] {
            base_i,     base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });
        }

        // --- Tapa lateral inicial (angulo = 0) ---
        {
            float rad = 0f;
            Vector3 normal = new Vector3(Mathf.Sin(rad), 0f, -Mathf.Cos(rad)); // tangente invertida
            Vector3 i0 = sInner[0], o0 = sOuter[0];
            int base_i = vertices.Count;
            vertices.AddRange(new[] {
            i0,                    o0,
            i0 + Vector3.up * alturaMuro, o0 + Vector3.up * alturaMuroSuperior
        });
            normales.AddRange(new[] { normal, normal, normal, normal });
            triangulos.AddRange(new[] {
            base_i,     base_i + 2, base_i + 1,
            base_i + 1, base_i + 2, base_i + 3
        });
        }

        // --- Tapa lateral final (angulo = anguloTotal) ---
        {
            float rad = anguloTotal * Mathf.Deg2Rad;
            Vector3 normal = new Vector3(-Mathf.Sin(rad), 0f, Mathf.Cos(rad)); // tangente
            Vector3 i1 = sInner[cantidadPiezas], o1 = sOuter[cantidadPiezas];
            int base_i = vertices.Count;
            vertices.AddRange(new[] {
            i1,                    o1,
            i1 + Vector3.up * alturaMuroSuperior, o1 + Vector3.up * alturaMuroSuperior
        });
            normales.AddRange(new[] { normal, normal, normal, normal });
            triangulos.AddRange(new[] {
            base_i,     base_i + 1, base_i + 2,
            base_i + 1, base_i + 3, base_i + 2
        });
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.normals = normales.ToArray();
        mesh.triangles = triangulos.ToArray();

        GameObject muroGO = new GameObject("Muro_Superior");
        muroGO.transform.SetParent(contenedor.transform);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;
        muroGO.AddComponent<MeshFilter>().mesh = mesh;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuro;
    }

    //void GenerarMurosVomitos(GameObject contenedor, List<float> angulosVomitos, List<Celda> mapa)
    //{
    //    if (!generarMurosVomitos) return;

    //    foreach (float anguloVomito in angulosVomitos)
    //    {
    //        float izq, der;

    //        if (BordesRealesDelVomito(mapa, anguloVomito, filaInicioBocaVomito, out izq, out der))
    //        {
    //            GenerarMurosVomitoEnAngulos(contenedor, izq, der,
    //                filaInicioBocaVomito, altoBocaVomito);

    //            if (generarEscaleraVomito)
    //                GenerarEscaleraDescendenteVomitoCodo(izq, der, filaInicioBocaVomito, contenedor);
    //        }

    //        if (tieneSegundaLinea && FilasEnAngulo(anguloVomito) > filaInicioBoca2)
    //        {
    //            if (BordesRealesDelVomito(mapa, anguloVomito, filaInicioBoca2, out izq, out der))
    //            {
    //                GenerarMurosVomitoEnAngulos(contenedor, izq, der,
    //                    filaInicioBoca2, altoBocaVomito);

    //                if (generarEscaleraVomito)
    //                    GenerarEscaleraDescendenteVomitoCodo(izq, der, filaInicioBoca2, contenedor);
    //            }
    //        }
    //    }
    //}

    void GenerarMurosVomitos(GameObject contenedor,
    List<float> angulosLinea1, List<float> angulosLinea2, List<Celda> mapa)
    {
        if (!generarMurosVomitos) return;

        foreach (float a in angulosLinea1)
        {
            float izq, der;
            if (BordesRealesDelVomito(mapa, a, filaInicioBocaVomito, out izq, out der))
            {
                GenerarMurosVomitoEnAngulos(contenedor, izq, der, filaInicioBocaVomito, altoBocaVomito);
                if (generarEscaleraVomito)
                    GenerarEscaleraDescendenteVomitoCodo(izq, der, filaInicioBocaVomito, contenedor);
            }
        }

        if (!tieneSegundaLinea) return;

        foreach (float a in angulosLinea2)
        {
            if (FilasEnAngulo(a) <= filaInicioBoca2) continue;

            float izq, der;
            if (BordesRealesDelVomito(mapa, a, filaInicioBoca2, out izq, out der))
            {
                GenerarMurosVomitoEnAngulos(contenedor, izq, der, filaInicioBoca2, altoBocaVomito);
                if (generarEscaleraVomito)
                    GenerarEscaleraDescendenteVomitoCodo(izq, der, filaInicioBoca2, contenedor);
            }
        }
    }


    float GradosPasilloVomitoEnFila(int fila)
    {
        float radio = radioInferior + fila * anchoEscalon;
        float circunferencia = 2f * Mathf.PI * radio;
        if (circunferencia <= 0f) return 0f;
        return (anchoPasilloVomito / circunferencia) * 360f / 2f;
    }


    void GenerarMurosVomitoEnAngulos(GameObject contenedor, float anguloIzq, float anguloDer,
        int filaInicio, int altoVomito)
    {
        // Muros laterales izquierdo y derecho
        float[] angulos = { anguloIzq, anguloDer };
        string[] nombres = { "Muro_Vomito_Izq", "Muro_Vomito_Der" };

        for (int lado = 0; lado < 2; lado++)
        {
            float angulo = angulos[lado];
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangulos = new List<int>();

            for (int f = filaInicio; f <= filaInicio + altoVomito; f++)
            {
                float radio = radioInferior + f * anchoEscalon;
                Vector3 pBase = transform.TransformPoint(CalcularPunto(angulo, radio, f));
                float altoEscalonEnEstaFila = altoEscalon * ObtenerFactorParaFila(f);
                Vector3 pBaseCorregida = pBase + Vector3.up * altoEscalonEnEstaFila;
                Vector3 pTop = pBase + Vector3.up * alturaMuroVomito;
                vertices.Add(pBase);
                vertices.Add(pTop);
            }

            for (int f = 0; f < altoVomito; f++)
            {
                int i = f * 2;
                if (lado == 0) // izquierdo
                {
                    triangulos.Add(i); triangulos.Add(i + 1); triangulos.Add(i + 2);
                    triangulos.Add(i + 1); triangulos.Add(i + 3); triangulos.Add(i + 2);
                }
                else // derecho, cara invertida
                {
                    triangulos.Add(i + 2); triangulos.Add(i + 1); triangulos.Add(i);
                    triangulos.Add(i + 2); triangulos.Add(i + 3); triangulos.Add(i + 1);
                }
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangulos.ToArray();
            mesh.RecalculateNormals();

            GameObject muroGO = new GameObject(nombres[lado]);
            muroGO.transform.SetParent(contenedor.transform);
            muroGO.AddComponent<MeshFilter>().mesh = mesh;
            muroGO.AddComponent<MeshRenderer>().sharedMaterial =
                MaterialMuroVomito != null ? MaterialMuroVomito : MaterialMuro;
        }

        // Muro superior (curvo, sobre la boca del vomito)
        int segmentos = 10; // suficiente para el ancho del vomito

        float anguloSuperiorFila = filaInicio + altoVomito;

        float radioSuperior = radioInferior + (filaInicio + altoVomito) * anchoEscalon;

        List<Vector3> verticesSup = new List<Vector3>();
        List<int> triangulosSup = new List<int>();

        for (int s = 0; s <= segmentos; s++)
        {
            float t = (float)s / segmentos;
            float angulo = Mathf.Lerp(anguloIzq, anguloDer, t);
            int filaTop = filaInicio + altoVomito;
            Vector3 pBase = transform.TransformPoint(CalcularPunto(angulo, radioSuperior, filaTop));
            float altoEscalonTop = altoEscalon * ObtenerFactorParaFila(filaTop);
            Vector3 pBaseCorregida = pBase + Vector3.up * altoEscalonTop;
            Vector3 pTop = pBaseCorregida + Vector3.up * alturaMuroVomito;
            verticesSup.Add(pBaseCorregida);
            verticesSup.Add(pTop);
        }


        for (int s = 0; s < segmentos; s++)
        {
            int i = s * 2;
            triangulosSup.Add(i); triangulosSup.Add(i + 1); triangulosSup.Add(i + 2);
            triangulosSup.Add(i + 1); triangulosSup.Add(i + 3); triangulosSup.Add(i + 2);
        }

        Mesh meshSup = new Mesh();
        meshSup.vertices = verticesSup.ToArray();
        meshSup.triangles = triangulosSup.ToArray();
        meshSup.RecalculateNormals();

        GameObject muroSupGO = new GameObject("Muro_Vomito_Superior");
        muroSupGO.transform.SetParent(contenedor.transform);
        muroSupGO.AddComponent<MeshFilter>().mesh = meshSup;
        muroSupGO.AddComponent<MeshRenderer>().sharedMaterial =
            MaterialMuroVomito != null ? MaterialMuroVomito : MaterialMuro;        
    }

    public void CalcularMetrosLinealesInternos()
    {
        float metros = 0f;
        int pasos = 900;

        for (int f = 0; f < filasMaximas; f++)
        {
            int pasoInicioFila = 0;
            for (int g = 1; g <= pasos; g++)
            {
                float anguloActual = g * (anguloTotal / pasos);
                if (FilasEnAngulo(anguloActual) > f)
                {
                    pasoInicioFila = g - 1;
                    break;
                }
            }

            float[] longitudesAcumuladas = new float[pasos + 1];
            longitudesAcumuladas[0] = 0f;
            int pasoMaximoFila = pasoInicioFila;




            for (int g = pasoInicioFila + 1; g <= pasos; g++)
            {
                float anguloActual = g * (anguloTotal / pasos);
                float anguloAnterior = (g - 1) * (anguloTotal / pasos);

                if (FilasEnAngulo(anguloActual) <= f)
                {
                    pasoMaximoFila = g - 1;
                    break;
                }
                pasoMaximoFila = g;

                Vector3 puntoAnterior = transform.TransformPoint(CalcularPunto(anguloAnterior, radioInferior + f * anchoEscalon, f));
                Vector3 puntoActual = transform.TransformPoint(CalcularPunto(anguloActual, radioInferior + f * anchoEscalon, f));
                longitudesAcumuladas[g] = longitudesAcumuladas[g - 1] + Vector3.Distance(puntoAnterior, puntoActual);
            }

            if (pasoMaximoFila <= pasoInicioFila) continue;
            float longitudTotal = longitudesAcumuladas[pasoMaximoFila];
            if (longitudTotal < 0.5f) continue;

            //esto se agrega para descontar los metros lineales afectados por la boca logistica
            if (generarBocaLogistica)
            {
                int filasAfectadas = Mathf.CeilToInt(altoBocaLogistica / altoEscalon);
                if (f < filasAfectadas)
                {
                    longitudTotal = Mathf.Max(0, longitudTotal - anchoBocaLogistica);
                }
            }

            metros += longitudTotal;
        }

        metrosLinealesCalculados = metros;
    }

    //float FilasEnAnguloFloat(float angulo)
    //{        
    //    float t = angulo / anguloTotal;
    //    if (invertirSentido) t = 1f - t;

    //    float tCurvado;
    //    if (usarRecortePorDeciles)
    //    {
    //        tCurvado = RecorteEnT(t);
    //    }
    //    else if (usarFormaPersonalizada)
    //    {
    //        float tSigmoide = Mathf.Pow(t, exponente) /
    //                          (Mathf.Pow(t, exponente) + Mathf.Pow(1f - t, exponente));
    //        tCurvado = Mathf.Lerp(tSigmoide, t, mezclaLineal);
    //    }
    //    else
    //    {
    //        tCurvado = t;
    //    }

    //    return Mathf.Lerp(filasMaximas, filasMinimas, tCurvado);

    //}


    float FilasEnAnguloFloat(float angulo)
    {
        if (filasMaximas == filasMinimas) return filasMaximas;

        float t = Mathf.Clamp01(angulo / anguloTotal);
        if (invertirSentido) t = 1f - t;

        float tCurvado;
        if (usarRecortePorDeciles)
        {
            tCurvado = RecorteEnT(t);
        }
        else if (usarFormaPersonalizada)
        {
            float a = Mathf.Pow(t, exponente);
            float b = Mathf.Pow(1f - t, exponente);
            float suma = a + b;
            float tSigmoide = (suma > 0.0001f) ? a / suma : t;
            tCurvado = Mathf.Lerp(tSigmoide, t, mezclaLineal);
        }
        else
        {
            tCurvado = t;
        }

        return Mathf.Lerp(filasMaximas, filasMinimas, tCurvado);
    }

    void GenerarSoportesCodo(GameObject contenedor)
    {
        if (!generarSoportes || MaterialVigas == null) return;

        int pasos = 900;

        // Calcular tabla de longitudes del arco interior (fila 0)
        float[] longAcum = new float[pasos + 1];
        longAcum[0] = 0f;
        for (int g = 1; g <= pasos; g++)
        {
            float aA = (g - 1) * (anguloTotal / pasos);
            float aB = g * (anguloTotal / pasos);
            Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radioInferior, 0));
            Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radioInferior, 0));
            longAcum[g] = longAcum[g - 1] + Vector3.Distance(pA, pB);
        }

        float longitudTotal = longAcum[pasos];

        // Distribuir soportes a lo largo del arco interior
        //float distanciaActual = separacionSoportes / 2f;
        float distanciaActual = 0f;

        while (distanciaActual < longitudTotal)
        {
            float paso = BuscarAngulo(longAcum, distanciaActual, pasos);
            float angulo = paso * (anguloTotal / pasos);

            GenerarSoporteCodo(angulo, contenedor);

            distanciaActual += separacionSoportes;
        }
    }

    void GenerarSoporteCodo(float angulo, GameObject contenedor)
    {
        int filasEnEsteAngulo = FilasEnAngulo(angulo);

        int filaExtUsada = Mathf.Min(filaVigaVerticalExterior, filasEnEsteAngulo - 1);

        int filaIntUsada = Mathf.Min(filaVigaVerticalInterior, filasEnEsteAngulo - 1);

        int filaArranqueUsada = Mathf.Min(filaArranqueDiagonal, filasEnEsteAngulo - 1);

        float radioInterior = radioInferior + filaIntUsada * anchoEscalon;
        float radioExterior = radioInferior + filaExtUsada * anchoEscalon;
        float radioArranque = radioInferior + filaArranqueUsada * anchoEscalon;
        float radioFinal = radioInferior + (filasEnEsteAngulo - 1) * anchoEscalon;

        Vector3 pInterior = transform.TransformPoint(CalcularPunto(angulo, radioInterior, filaIntUsada));
        Vector3 pExterior = transform.TransformPoint(CalcularPunto(angulo, radioExterior, filaExtUsada));
        Vector3 pArranque = transform.TransformPoint(CalcularPunto(angulo, radioArranque, filaArranqueUsada));
        Vector3 pFinal = transform.TransformPoint(CalcularPunto(angulo, radioFinal, filasEnEsteAngulo - 1));


        // Direccion radial (perpendicular al arco, en el plano XZ)
        float rad = angulo * Mathf.Deg2Rad;
        Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)).normalized;
        Vector3 dirTangente = new Vector3(-Mathf.Sin(rad), 0, Mathf.Cos(rad)).normalized;


        // Viga vertical interior
        CrearVigaVerticalCodo(contenedor, pInterior, dirRadial, dirTangente, anchoViga, altoViga);

        // Viga vertical exterior
        CrearVigaVerticalCodo(contenedor, pExterior, dirRadial, dirTangente, anchoViga, altoViga);

        // Viga horizontal opcional
        if (tieneVigaHorizontal)
        {
            float yGround = contenedor.transform.InverseTransformPoint(ground0Level.position).y;

            Vector3 pInteriorViga = pInterior;

            pInteriorViga.y = pInterior.y;

            Vector3 pExteriorViga = pExterior;

            pExteriorViga.y = pInterior.y; ;

            CrearVigaHorizontalCodo(contenedor, pInteriorViga, pExteriorViga, dirRadial, dirTangente, anchoViga, altoViga);
        }

        // Viga diagonal

        Vector3 pArranqueSuelo = new Vector3(pArranque.x, CalcularAlturaAcumulada(filaArranqueDiagonal), pArranque.z);

        Vector3 pFinalSuelo = new Vector3(pFinal.x, CalcularAlturaAcumulada(filasMaximas - 1), pFinal.z);

        CrearVigaDiagonalCodo(contenedor, pArranque, pFinal, dirRadial, dirTangente);
    }

    void CrearVigaVerticalCodo(GameObject contenedor, Vector3 posBase, Vector3 dirRadial, Vector3 dirTangente, float ancho, float alto)
    {
        GameObject viga = new GameObject("Viga_Vertical_Codo");
        viga.transform.SetParent(contenedor.transform);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = ancho / 2f;
        float h = alto / 2f;

        // Altura desde el suelo hasta la base de la viga diagonal
        float yGround = contenedor.transform.InverseTransformPoint(ground0Level.position).y;
        float yTop = contenedor.transform.InverseTransformPoint(posBase).y;

        // Posicion en coordenadas locales del contenedor
        Vector3 posBaseLocal = contenedor.transform.InverseTransformPoint(posBase);
        posBaseLocal.y = yGround; // la base arranca en el suelo

        Vector3 dirRadialLocal = contenedor.transform.InverseTransformDirection(dirRadial);
        Vector3 dirTangenteLocal = contenedor.transform.InverseTransformDirection(dirTangente);

        Vector3 base1 = posBaseLocal + dirTangenteLocal * g - dirRadialLocal * h;
        Vector3 base2 = posBaseLocal - dirTangenteLocal * g - dirRadialLocal * h;
        Vector3 base3 = posBaseLocal + dirTangenteLocal * g + dirRadialLocal * h;
        Vector3 base4 = posBaseLocal - dirTangenteLocal * g + dirRadialLocal * h;

        Vector3 top1 = base1 + Vector3.up * (yTop - yGround);
        Vector3 top2 = base2 + Vector3.up * (yTop - yGround);
        Vector3 top3 = base3 + Vector3.up * (yTop - yGround);
        Vector3 top4 = base4 + Vector3.up * (yTop - yGround);

        Vector3[] v = new Vector3[8];
        v[0] = base1; v[1] = top1;
        v[2] = base2; v[3] = top2;
        v[4] = base3; v[5] = top3;
        v[6] = base4; v[7] = top4;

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

        viga.AddComponent<MeshFilter>().mesh = mesh;
        viga.AddComponent<MeshRenderer>().sharedMaterial = MaterialVigas;
    }

    void CrearVigaHorizontalCodo(GameObject contenedor, Vector3 pInterior, Vector3 pExterior, Vector3 dirRadial, Vector3 dirTangente, float ancho, float alto)
    {
        GameObject viga = new GameObject("Viga_Horizontal_Codo");
        viga.transform.SetParent(contenedor.transform);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = ancho / 2f;
        float h = alto / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = contenedor.transform.InverseTransformPoint(pInterior + dirTangente * g - Vector3.up * h);
        v[1] = contenedor.transform.InverseTransformPoint(pInterior + dirTangente * g + Vector3.up * h);
        v[2] = contenedor.transform.InverseTransformPoint(pExterior + dirTangente * g - Vector3.up * h);
        v[3] = contenedor.transform.InverseTransformPoint(pExterior + dirTangente * g + Vector3.up * h);
        v[4] = contenedor.transform.InverseTransformPoint(pInterior - dirTangente * g - Vector3.up * h);
        v[5] = contenedor.transform.InverseTransformPoint(pInterior - dirTangente * g + Vector3.up * h);
        v[6] = contenedor.transform.InverseTransformPoint(pExterior - dirTangente * g - Vector3.up * h);
        v[7] = contenedor.transform.InverseTransformPoint(pExterior - dirTangente * g + Vector3.up * h);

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

        viga.AddComponent<MeshFilter>().mesh = mesh;
        viga.AddComponent<MeshRenderer>().sharedMaterial = MaterialVigas;
    }

    void CrearVigaDiagonalCodo(GameObject contenedor, Vector3 pInicio, Vector3 pFin, Vector3 dirRadial, Vector3 dirTangente)
    {

        if (prolongarVigaDiagonal)
        {
            Transform refNivel = referenciaNivelViga != null ? referenciaNivelViga : ground0Level;

            if (refNivel != null)
            {
                float yDestino = refNivel.position.y - penetracionViga;
                Vector3 dirProlong = (pInicio - pFin).normalized;

                if (Mathf.Abs(dirProlong.y) > 0.0001f)
                {
                    float t = (yDestino - pFin.y) / dirProlong.y;
                    pInicio = pFin + dirProlong * t;
                }
            }
        }


        GameObject viga = new GameObject("Viga_Diagonal_Codo");
        viga.transform.SetParent(contenedor.transform);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = anchoVigaDiagonal / 2f;
        float h = altoVigaDiagonal / 2f;

        Vector3 dir = (pFin - pInicio).normalized;
        Vector3 perp = Vector3.Cross(dir, dirTangente).normalized * h;

        float desplazamientoY = -(altoVigaDiagonal - mordidaViga);
        Vector3 pInicioAdj = pInicio + Vector3.up * desplazamientoY;
        Vector3 pFinAdj = pFin + Vector3.up * desplazamientoY;

        // Extremo inicio diagonal
        Vector3 i0 = pInicioAdj - dirTangente * g - perp;
        Vector3 i1 = pInicioAdj - dirTangente * g + perp;
        Vector3 i4 = pInicioAdj + dirTangente * g - perp;
        Vector3 i5 = pInicioAdj + dirTangente * g + perp;

        // Extremo final con corte vertical
        Vector3 f2 = new Vector3(pFinAdj.x, pFinAdj.y - h, pFinAdj.z) - dirTangente * g;
        Vector3 f3 = new Vector3(pFinAdj.x, pFinAdj.y + h, pFinAdj.z) - dirTangente * g;
        Vector3 f6 = new Vector3(pFinAdj.x, pFinAdj.y - h, pFinAdj.z) + dirTangente * g;
        Vector3 f7 = new Vector3(pFinAdj.x, pFinAdj.y + h, pFinAdj.z) + dirTangente * g;

        Vector3[] v = new Vector3[] {
        contenedor.transform.InverseTransformPoint(i0),
        contenedor.transform.InverseTransformPoint(i1),
        contenedor.transform.InverseTransformPoint(f2),
        contenedor.transform.InverseTransformPoint(f3),
        contenedor.transform.InverseTransformPoint(i4),
        contenedor.transform.InverseTransformPoint(i5),
        contenedor.transform.InverseTransformPoint(f6),
        contenedor.transform.InverseTransformPoint(f7)
    };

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

        viga.AddComponent<MeshFilter>().mesh = mesh;
        viga.AddComponent<MeshRenderer>().sharedMaterial = MaterialVigas;
    }

    void GenerarVigasTransversalesCodo(GameObject contenedor)
    {
        if (!tieneVigasTransversales) return;

        int pasos = 900;

        // Calcular tabla de longitudes del arco interior
        float[] longAcum = new float[pasos + 1];
        longAcum[0] = 0f;
        for (int g = 1; g <= pasos; g++)
        {
            float aA = (g - 1) * (anguloTotal / pasos);
            float aB = g * (anguloTotal / pasos);
            Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radioInferior, 0));
            Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radioInferior, 0));
            longAcum[g] = longAcum[g - 1] + Vector3.Distance(pA, pB);
        }

        float longitudTotal = longAcum[pasos];

        // Lista de angulos de soportes
        List<float> angulosSoportes = new List<float>();
        float distanciaActual = separacionSoportes / 2f;
        while (distanciaActual < longitudTotal)
        {
            float paso = BuscarAngulo(longAcum, distanciaActual, pasos);
            angulosSoportes.Add(paso * (anguloTotal / pasos));
            distanciaActual += separacionSoportes;
        }

        // Generar vigas transversales entre soportes consecutivos
        for (int i = 0; i < angulosSoportes.Count - 1; i++)
        {
            float anguloA = angulosSoportes[i];
            float anguloB = angulosSoportes[i + 1];

            int filasA = FilasEnAngulo(anguloA);
            int filasB = FilasEnAngulo(anguloB);

            int filaIntA = Mathf.Min(filaVigaVerticalInterior, filasA - 1);
            int filaIntB = Mathf.Min(filaVigaVerticalInterior, filasB - 1);
            int filaExtA = Mathf.Min(filaVigaVerticalExterior, filasA - 1);
            int filaExtB = Mathf.Min(filaVigaVerticalExterior, filasB - 1);

            float radioIntA = radioInferior + filaIntA * anchoEscalon;
            float radioIntB = radioInferior + filaIntB * anchoEscalon;
            float radioExtA = radioInferior + filaExtA * anchoEscalon;
            float radioExtB = radioInferior + filaExtB * anchoEscalon;

            Vector3 pIntA = transform.TransformPoint(CalcularPunto(anguloA, radioIntA, filaIntA));
            Vector3 pIntB = transform.TransformPoint(CalcularPunto(anguloB, radioIntB, filaIntB));
            Vector3 pExtA = transform.TransformPoint(CalcularPunto(anguloA, radioExtA, filaExtA));
            Vector3 pExtB = transform.TransformPoint(CalcularPunto(anguloB, radioExtB, filaExtB));

            // Ajustar Y al nivel de alturaUnionVigasInteriores desde ground0Level
            float yGround = ground0Level.position.y;
            pIntA.y = yGround + alturaUnionVigasInteriores;
            pIntB.y = yGround + alturaUnionVigasInteriores;
            pExtA.y = yGround + alturaUnionVigasExteriores;
            pExtB.y = yGround + alturaUnionVigasExteriores;

            // Viga transversal interior
            CrearSegmentoTransversalCodo(contenedor, pIntA, pIntB, anchoVigaTransversal, altoVigaTransversal, "Viga_Transversal_Int_Codo");
            // Viga transversal exterior
            CrearSegmentoTransversalCodo(contenedor, pExtA, pExtB, anchoVigaTransversal, altoVigaTransversal, "Viga_Transversal_Ext_Codo");
        }
    }

    void CrearSegmentoTransversalCodo(GameObject contenedor, Vector3 pA, Vector3 pB, float ancho, float alto, string nombre)
    {
        GameObject viga = new GameObject(nombre);
        viga.transform.SetParent(contenedor.transform);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        // Direccion del segmento
        Vector3 dir = (pB - pA).normalized;
        Vector3 perp = Vector3.Cross(dir, Vector3.up).normalized * ancho / 2f;

        float h = alto / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = contenedor.transform.InverseTransformPoint(pA + perp - Vector3.up * h);
        v[1] = contenedor.transform.InverseTransformPoint(pA + perp + Vector3.up * h);
        v[2] = contenedor.transform.InverseTransformPoint(pB + perp - Vector3.up * h);
        v[3] = contenedor.transform.InverseTransformPoint(pB + perp + Vector3.up * h);
        v[4] = contenedor.transform.InverseTransformPoint(pA - perp - Vector3.up * h);
        v[5] = contenedor.transform.InverseTransformPoint(pA - perp + Vector3.up * h);
        v[6] = contenedor.transform.InverseTransformPoint(pB - perp - Vector3.up * h);
        v[7] = contenedor.transform.InverseTransformPoint(pB - perp + Vector3.up * h);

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

        viga.AddComponent<MeshFilter>().mesh = mesh;
        viga.AddComponent<MeshRenderer>().sharedMaterial = MaterialVigas;
    }

    void GenerarEscaleraDescendenteVomitoCodo(float anguloIzq, float anguloDer, int filaInicio, GameObject contenedor)
    {        
        float anguloMedio = (anguloIzq + anguloDer) / 2f;

        //Debug.Log($"ESCALERA CODO - gameObject={gameObject.name}, anguloMedio={anguloMedio}");

        float rad = anguloMedio * Mathf.Deg2Rad;

        // Direcciones en coordenadas locales del transform
        Vector3 dirRadialLocal = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)).normalized;
        Vector3 dirTangenteLocal = new Vector3(-Mathf.Sin(rad), 0, Mathf.Cos(rad)).normalized;

        float yBase = CalcularAlturaAcumulada(filaInicio);

        float factorY = altoEscalonVomito / altoEscalon;

        // posBase en coordenadas locales
        float radioVomito = radioInferior + filaInicio * anchoEscalon;

        Vector3 posBaseLocal = CalcularPunto(anguloMedio, radioVomito, filaInicio);

        //Vector3 posBaseLocal = CalcularPunto(anguloMedio, radioInferior, filaInicio);
        posBaseLocal.y = yBase;

        float radioFila = radioInferior + filaInicio * anchoEscalon;
        float circunferenciaFila = 2f * Mathf.PI * radioFila;
        float gradosPasillo = (anchoPasilloVomito / circunferenciaFila) * 360f;
        float anchoRealVomito = anchoPasilloVomito; // siempre 2 metros


        for (int e = 0; e < numPrefabsEscalera; e++)
        {
            float yEscalon = yBase - (e + 1) * altoEscalonVomito;
            float distRadial = e * profundidadEscalonVomito + profundidadEscalonVomito / 2f;

            // Posicion local: desplazar en direccion radial
            Vector3 posEscalonLocal = posBaseLocal + dirRadialLocal * distRadial;
            posEscalonLocal.y = yEscalon + altoEscalonVomito / 2f;

            GameObject escalonGO = Instantiate(Escalera, contenedor.transform);

            
            escalonGO.transform.position = transform.TransformPoint(posEscalonLocal);

            // Rotar para que el prefab quede orientado radialmente con 180° igual que SeatedStand
            escalonGO.transform.rotation = transform.rotation *
                Quaternion.LookRotation(dirRadialLocal, Vector3.up) *
                Quaternion.Euler(0, 180, 0);

            float anguloEntrePrefabYTangente = Vector3.Angle(escalonGO.transform.right,
    transform.TransformDirection(dirTangenteLocal));
            float factorCompensacion = 1f / Mathf.Cos(anguloEntrePrefabYTangente * Mathf.Deg2Rad);            

            escalonGO.transform.localScale = new Vector3(
    anchoRealVomito / 2f * factorCompensacion,
    altoEscalonVomito / 0.4f,
    profundidadEscalonVomito / 0.8f);

          

            if (GrisCemento != null)
                AplicarMaterialATodo(escalonGO, GrisCemento);
        }

        if (generarBarandillaEscalera)
            GenerarBarandillaVomitoCodo(posBaseLocal, dirRadialLocal, dirTangenteLocal, filaInicio, contenedor);
    }

    void GenerarBarandillaVomitoCodo(Vector3 posBaseLocal, Vector3 dirRadial, Vector3 dirTangente, int filaInicio, GameObject contenedor)
    {
        float diametro = 0.05f;
        float alturaBarandilla = 1.0f;
        float yBase = CalcularAlturaAcumulada(filaInicio);
        float mitadAncho = anchoPasilloVomito / 2f;

        // Las dos barandillas estan separadas en direccion TANGENTE
        Vector3[] posicionesLado = {
        posBaseLocal - dirTangente * mitadAncho,
        posBaseLocal + dirTangente * mitadAncho
    };

        foreach (Vector3 posLado in posicionesLado)
        {
            // Caño principal sigue direccion RADIAL (la pendiente de descenso)
            Vector3 pInicioLocal = posLado + dirRadial * (profundidadEscalonVomito / 2f);
            pInicioLocal.y = yBase - altoEscalonVomito + alturaBarandilla;

            Vector3 pFinLocal = posLado + dirRadial * (numPrefabsEscalera * profundidadEscalonVomito - profundidadEscalonVomito / 2f);
            pFinLocal.y = yBase - numPrefabsEscalera * altoEscalonVomito + alturaBarandilla;

            Vector3 pInicio = transform.TransformPoint(pInicioLocal);
            Vector3 pFin = transform.TransformPoint(pFinLocal);

            CrearCañoEntreDosPuntos(pInicio, pFin, diametro, contenedor.transform);

            Vector3 baseInicio = pInicio;
            baseInicio.y -= alturaBarandilla;
            CrearCañoEntreDosPuntos(baseInicio, pInicio, diametro, contenedor.transform);

            Vector3 baseFin = pFin;
            baseFin.y -= alturaBarandilla;
            CrearCañoEntreDosPuntos(baseFin, pFin, diametro, contenedor.transform);
        }
    }

    void CrearCañoEntreDosPuntos(Vector3 pA, Vector3 pB, float diametro, Transform padre)
    {
        GameObject caño = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        caño.name = "Caño_Barandilla";
        caño.transform.SetParent(padre);
        DestroyImmediate(caño.GetComponent<CapsuleCollider>());

        Vector3 centro = (pA + pB) / 2f;
        float largo = Vector3.Distance(pA, pB);
        Vector3 direccion = (pB - pA).normalized;

        caño.transform.position = centro;
        caño.transform.up = direccion;
        caño.transform.localScale = new Vector3(diametro, largo / 2f, diametro);

        if (materialBarandilla != null)
            caño.GetComponent<Renderer>().sharedMaterial = materialBarandilla;
    }
    
    bool EsZonaBocaLogistica(float angStart, float angEnd, int fila)
    {
        // Usar el radio de ESTA fila para calcular el ancho angular
        float radioDeFila = radioInferior + fila * anchoEscalon;
        float circunferenciaDeFila = 2f * Mathf.PI * radioDeFila;
        float gradosBoca = (anchoBocaLogistica / circunferenciaDeFila) * 360f;

        float anguloIzqBoca = anguloBocaLogistica - gradosBoca / 2f;
        float anguloDerBoca = anguloBocaLogistica + gradosBoca / 2f;

        int filasAfectadas = Mathf.CeilToInt(altoBocaLogistica / altoEscalon);

        bool enAnguloAfectado = angEnd > anguloIzqBoca && angStart < anguloDerBoca;
        bool enFilaAfectada = fila < filasAfectadas;

        return enAnguloAfectado && enFilaAfectada;
    }

        
    void CrearParedTriangularBocaLogistica(GameObject contenedor,
    out List<Vector3> puntosIzqOut, out List<Vector3> puntosDerOut)
    {
        int filasAfectadas = Mathf.CeilToInt(altoBocaLogistica / altoEscalon);
        int pasos = cantidadPiezas;
        float anguloPorPaso = anguloTotal / pasos;

        List<Vector3> puntosIzq = new List<Vector3>();
        List<Vector3> puntosDer = new List<Vector3>();

        for (int f = 0; f < filasAfectadas; f++)
        {
            float radio = radioInferior + f * anchoEscalon;
            float yFila = CalcularAlturaAcumulada(f);

            float anguloIzq = -1f;
            float anguloDer = -1f;

            for (int s = 0; s < pasos; s++)
            {
                float angA = s * anguloPorPaso;
                float angB = (s + 1) * anguloPorPaso;
                bool esA = EsZonaBocaLogistica(angA, angB, f);
                bool esAnterior = s > 0 && EsZonaBocaLogistica((s - 1) * anguloPorPaso, angA, f);
                bool esSiguiente = s < pasos - 1 && EsZonaBocaLogistica(angB, (s + 2) * anguloPorPaso, f);

                if (esA && !esAnterior) anguloIzq = angA;
                if (esA && !esSiguiente) anguloDer = angB;
            }

            if (anguloIzq < 0 || anguloDer < 0) continue;

            Vector3 pIzqSuelo = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloIzq, radio, f)));
            pIzqSuelo.y = 0f;

            Vector3 pIzqBase = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloIzq, radio, f)));
            pIzqBase.y = yFila;

            puntosIzq.Add(pIzqSuelo);
            puntosIzq.Add(pIzqBase);

            Vector3 pDerSuelo = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloDer, radio, f)));
            pDerSuelo.y = 0f;

            Vector3 pDerBase = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloDer, radio, f)));
            pDerBase.y = yFila;

            puntosDer.Add(pDerSuelo);
            puntosDer.Add(pDerBase);
        }

        List<Vector3> vertsIzq = new List<Vector3>();
        List<int> trisIzq = new List<int>();
        List<Vector3> vertsDer = new List<Vector3>();
        List<int> trisDer = new List<int>();

        for (int f = 0; f < puntosIzq.Count / 2 - 1; f++)
        {
            int i = f * 2;

            vertsIzq.AddRange(new[] {
            puntosIzq[i], puntosIzq[i + 1],
            puntosIzq[i + 2], puntosIzq[i + 3]
        });
            int idxIzq = vertsIzq.Count - 4;
            trisIzq.AddRange(new[] {
            idxIzq, idxIzq + 1, idxIzq + 2,
            idxIzq + 1, idxIzq + 3, idxIzq + 2
        });
            vertsIzq.AddRange(new[] {
            puntosIzq[i], puntosIzq[i + 1],
            puntosIzq[i + 2], puntosIzq[i + 3]
        });
            idxIzq = vertsIzq.Count - 4;
            trisIzq.AddRange(new[] {
            idxIzq, idxIzq + 2, idxIzq + 1,
            idxIzq + 1, idxIzq + 2, idxIzq + 3
        });

            vertsDer.AddRange(new[] {
    puntosDer[i],
    puntosDer[i + 1],
    puntosDer[i + 2],
    puntosDer[i + 3]
});
            int idxDer = vertsDer.Count - 4;
            // Cambiar de:
            // trisDer.AddRange(new[] { idxDer, idxDer + 2, idxDer + 1, idxDer + 1, idxDer + 2, idxDer + 3 });
            // A:
            trisDer.AddRange(new[] { idxDer, idxDer + 1, idxDer + 2, idxDer + 1, idxDer + 3, idxDer + 2 });

            // Cara trasera pared derecha (invertida)
            vertsDer.AddRange(new[] {
    puntosDer[i],
    puntosDer[i + 1],
    puntosDer[i + 2],
    puntosDer[i + 3]
});
            idxDer = vertsDer.Count - 4;
            trisDer.AddRange(new[] { idxDer, idxDer + 2, idxDer + 1, idxDer + 1, idxDer + 2, idxDer + 3 });
        }

        CrearMeshPared(contenedor, vertsIzq, trisIzq, "Pared_Izq_Boca", false);
        CrearMeshPared(contenedor, vertsDer, trisDer, "Pared_Der_Boca", true);

        puntosIzqOut = puntosIzq;
        puntosDerOut = puntosDer;
    }

    void CrearMeshPared(GameObject contenedor, List<Vector3> verts, List<int> tris, string nombre, bool invertirNormales = false)
    {
        if (verts.Count == 0) return;

        Mesh mesh = new Mesh();
        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();

        if (invertirNormales)
        {
            Vector3[] normales = mesh.normals;
            for (int i = 0; i < normales.Length; i++)
                normales[i] = -normales[i];
            mesh.normals = normales;
        }

        GameObject paredGO = new GameObject(nombre);
        paredGO.transform.SetParent(contenedor.transform);
        paredGO.transform.localPosition = Vector3.zero;
        paredGO.transform.localRotation = Quaternion.identity;
        paredGO.AddComponent<MeshFilter>().mesh = mesh;
        paredGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialBocaLogistica != null ? materialBocaLogistica : MaterialMuro;
    }

    void CrearMuroBocaLogistica(GameObject contenedor, List<Vector3> puntosIzq, List<Vector3> puntosDer)
    {
        List<Vector3> vertsIzq = new List<Vector3>();
        List<Vector3> normsIzq = new List<Vector3>();
        List<int> trisIzq = new List<int>();
        List<Vector3> vertsDer = new List<Vector3>();
        List<Vector3> normsDer = new List<Vector3>();
        List<int> trisDer = new List<int>();

        for (int f = 0; f < puntosIzq.Count / 2 - 1; f++)
        {
            int i = f * 2;

            Vector3 izqBaseF = puntosIzq[i + 1];
            Vector3 izqTopF = new Vector3(izqBaseF.x, izqBaseF.y + alturaMuro, izqBaseF.z);
            Vector3 izqBaseF1 = puntosIzq[i + 3];
            Vector3 izqTopF1 = new Vector3(izqBaseF1.x, izqBaseF1.y + alturaMuro, izqBaseF1.z);

            Vector3 tangenteIzq = (izqBaseF1 - izqBaseF).normalized;
            Vector3 normalIzq = Vector3.Cross(Vector3.up, tangenteIzq).normalized;

            vertsIzq.AddRange(new[] { izqBaseF, izqTopF, izqBaseF1, izqTopF1 });
            normsIzq.AddRange(new[] { normalIzq, normalIzq, normalIzq, normalIzq });
            int idx = vertsIzq.Count - 4;
            trisIzq.AddRange(new[] { idx, idx + 1, idx + 2, idx + 1, idx + 3, idx + 2 });

            Vector3 derBaseF = puntosDer[i + 1];
            Vector3 derTopF = new Vector3(derBaseF.x, derBaseF.y + alturaMuro, derBaseF.z);
            Vector3 derBaseF1 = puntosDer[i + 3];
            Vector3 derTopF1 = new Vector3(derBaseF1.x, derBaseF1.y + alturaMuro, derBaseF1.z);

            Vector3 tangenteDer = (derBaseF1 - derBaseF).normalized;
            Vector3 normalDer = Vector3.Cross(tangenteDer, Vector3.up).normalized;

            vertsDer.AddRange(new[] { derBaseF, derTopF, derBaseF1, derTopF1 });
            normsDer.AddRange(new[] { normalDer, normalDer, normalDer, normalDer });
            idx = vertsDer.Count - 4;
            trisDer.AddRange(new[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });
        }

        CrearMeshParedConNormales(contenedor, vertsIzq, normsIzq, trisIzq, "Muro_Izq_Boca");
        CrearMeshParedConNormales(contenedor, vertsDer, normsDer, trisDer, "Muro_Der_Boca");

        CrearDintelBocaLogistica(contenedor, puntosIzq, puntosDer);
    }

    void CrearMeshParedConNormales(GameObject contenedor, List<Vector3> verts, List<Vector3> norms, List<int> tris, string nombre)
    {
        if (verts.Count == 0) return;

        Mesh mesh = new Mesh();
        mesh.vertices = verts.ToArray();
        mesh.normals = norms.ToArray();
        mesh.triangles = tris.ToArray();

        GameObject paredGO = new GameObject(nombre);
        paredGO.transform.SetParent(contenedor.transform);
        paredGO.transform.localPosition = Vector3.zero;
        paredGO.transform.localRotation = Quaternion.identity;
        paredGO.AddComponent<MeshFilter>().mesh = mesh;        
        paredGO.AddComponent<MeshRenderer>().sharedMaterial =
    materialMuroBocaLogistica != null ? materialMuroBocaLogistica : MaterialMuro;

    }

    void CrearDintelBocaLogistica(GameObject contenedor, List<Vector3> puntosIzq, List<Vector3> puntosDer)
    {
        int filasAfectadas = Mathf.CeilToInt(altoBocaLogistica / altoEscalon);
        float yDintel = CalcularAlturaAcumulada(filasAfectadas);
        int segmentos = 10;

        // Encontrar angulos de inicio y fin del dintel
        // Ultimo punto de puntosIzq y puntosDer tiene la posicion correcta
        Vector3 pIzqUltimo = puntosIzq[puntosIzq.Count - 1]; // ultimo base izq
        Vector3 pDerUltimo = puntosDer[puntosDer.Count - 1]; // ultimo base der

        // Calcular angulos desde las posiciones locales
        // Convertir a coordenadas locales del transform
        Vector3 pIzqWorld = contenedor.transform.TransformPoint(pIzqUltimo);
        Vector3 pDerWorld = contenedor.transform.TransformPoint(pDerUltimo);
        Vector3 pIzqLocal = transform.InverseTransformPoint(pIzqWorld);
        Vector3 pDerLocal = transform.InverseTransformPoint(pDerWorld);

        float anguloIzq = Mathf.Atan2(pIzqLocal.z, pIzqLocal.x) * Mathf.Rad2Deg;
        float anguloDer = Mathf.Atan2(pDerLocal.z, pDerLocal.x) * Mathf.Rad2Deg;

        float radioInferiorDintel = radioInferior + (filasAfectadas - 1) * anchoEscalon;
        float grosor = grosorParedBocaLogistica;

        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normales = new List<Vector3>();
        List<int> triangulos = new List<int>();

        Vector3[] sInner = new Vector3[segmentos + 1];
        Vector3[] sOuter = new Vector3[segmentos + 1];
        Vector3[] sDirRadial = new Vector3[segmentos + 1];

        for (int s = 0; s <= segmentos; s++)
        {
            float t = (float)s / segmentos;
            float angulo = Mathf.Lerp(anguloIzq, anguloDer, t);
            float rad = angulo * Mathf.Deg2Rad;

            Vector3 dirRadial = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));
            Vector3 pInner = new Vector3(radioInferiorDintel * Mathf.Cos(rad), yDintel, radioInferiorDintel * Mathf.Sin(rad));
            Vector3 pOuter = new Vector3((radioInferiorDintel + grosor) * Mathf.Cos(rad), yDintel, (radioInferiorDintel + grosor) * Mathf.Sin(rad));

            sInner[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pInner));
            sOuter[s] = contenedor.transform.InverseTransformPoint(transform.TransformPoint(pOuter));
            sDirRadial[s] = dirRadial;
        }

        for (int s = 0; s < segmentos; s++)
        {
            Vector3 i0 = sInner[s], i1 = sInner[s + 1];
            Vector3 o0 = sOuter[s], o1 = sOuter[s + 1];
            Vector3 nLi = sDirRadial[s], nRi = sDirRadial[s + 1];
            Vector3 nLo = -sDirRadial[s], nRo = -sDirRadial[s + 1];
            float h = alturaMuro;
            int base_i;

            // Cara interior
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0, i0 + Vector3.up * h, i1, i1 + Vector3.up * h });
            normales.AddRange(new[] { nLi, nLi, nRi, nRi });
            triangulos.AddRange(new[] { base_i, base_i + 2, base_i + 1, base_i + 1, base_i + 2, base_i + 3 });

            // Cara exterior
            base_i = vertices.Count;
            vertices.AddRange(new[] { o0, o0 + Vector3.up * h, o1, o1 + Vector3.up * h });
            normales.AddRange(new[] { nLo, nLo, nRo, nRo });
            triangulos.AddRange(new[] { base_i, base_i + 1, base_i + 2, base_i + 1, base_i + 3, base_i + 2 });

            // Techo
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0 + Vector3.up * h, o0 + Vector3.up * h, i1 + Vector3.up * h, o1 + Vector3.up * h });
            normales.AddRange(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            triangulos.AddRange(new[] { base_i, base_i + 2, base_i + 1, base_i + 1, base_i + 2, base_i + 3 });

            // Piso
            base_i = vertices.Count;
            vertices.AddRange(new[] { i0, o0, i1, o1 });
            normales.AddRange(new[] { Vector3.down, Vector3.down, Vector3.down, Vector3.down });
            triangulos.AddRange(new[] { base_i, base_i + 1, base_i + 2, base_i + 1, base_i + 3, base_i + 2 });
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.normals = normales.ToArray();
        mesh.triangles = triangulos.ToArray();

        GameObject dintelGO = new GameObject("Dintel_Boca");
        dintelGO.transform.SetParent(contenedor.transform);
        dintelGO.transform.localPosition = Vector3.zero;
        dintelGO.transform.localRotation = Quaternion.identity;
        dintelGO.AddComponent<MeshFilter>().mesh = mesh;
        dintelGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialMuroBocaLogistica != null ? materialMuroBocaLogistica : MaterialMuro;
    }

    void GenerarPisoFrontal(GameObject contenedor)
    {
        if (!generarPisoFrontal) return;

        int segmentos = cantidadPiezas;
        float anguloPorSegmento = anguloTotal / segmentos;

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangulos = new List<int>();

        for (int s = 0; s < segmentos; s++)
        {
            float anguloA = s * anguloPorSegmento;
            float anguloB = (s + 1) * anguloPorSegmento;

            // Borde donde esta el muro (lado campo)
            Vector3 innerA = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloA, radioInferior - profundidadPisoFrontal, 0)));
            Vector3 innerB = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloB, radioInferior - profundidadPisoFrontal, 0)));

            // Borde lado butacas (primera fila)
            Vector3 outerA = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloA, radioInferior, 0)));
            Vector3 outerB = contenedor.transform.InverseTransformPoint(
                transform.TransformPoint(CalcularPunto(anguloB, radioInferior, 0)));

            // Ajustar Y al nivel del piso (base del muro)
            float yPiso = CalcularAlturaAcumulada(0);
            innerA.y = yPiso; innerB.y = yPiso;
            outerA.y = yPiso; outerB.y = yPiso;

            int idx = vertices.Count;
            vertices.AddRange(new[] { outerA, outerB, innerA, innerB });
            triangulos.AddRange(new[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangulos.ToArray();
        mesh.RecalculateNormals();

        GameObject pisoGO = new GameObject("Piso_Frontal");
        pisoGO.transform.SetParent(contenedor.transform);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;
        pisoGO.AddComponent<MeshFilter>().mesh = mesh;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialPisoFrontal != null ? materialPisoFrontal : MaterialMuro;
    }

    void CachearCoronamientoCodo()
    {
        coronamiento.Clear();

        float anguloPorPieza = anguloTotal / cantidadPiezas;

        for (int p = 0; p <= cantidadPiezas; p++)
        {
            float angulo = p * anguloPorPieza;
            int filas = FilasEnAngulo(angulo);
            if (filas <= 0) continue;

            float radio = radioInferior + filas * anchoEscalon;
            Vector3 punto = CalcularPunto(angulo, radio, filas - 1);

            coronamiento.Add(punto);
        }
    }

    float[] ObtenerDecilesValidados()
    {
        float[] d = new float[10];

        // Copiar lo que haya, completando si el array esta mal dimensionado
        for (int i = 0; i < 10; i++)
            d[i] = (porcentajeRecortePorDecil != null && i < porcentajeRecortePorDecil.Length)
                 ? Mathf.Clamp01(porcentajeRecortePorDecil[i])
                 : 1f;

        // Forzar monotonia creciente
        for (int i = 1; i < 10; i++)
            if (d[i] < d[i - 1]) d[i] = d[i - 1];

        // El ultimo decil siempre completa el recorte
        d[9] = 1f;

        return d;
    }

    float RecorteEnT(float t)
    {
        float[] d = ObtenerDecilesValidados();
        t = Mathf.Clamp01(t);

        // Posicion dentro de la grilla de deciles: 0 -> inicio, 10 -> fin
        float pos = t * 10f;
        int idx = Mathf.FloorToInt(pos);
        float frac = pos - idx;

        if (idx >= 10) return 1f;

        // El valor al inicio del decil 0 es 0; el de cualquier otro es el decil anterior
        float valorInicio = (idx == 0) ? 0f : d[idx - 1];
        float valorFin = d[idx];

        return Mathf.Lerp(valorInicio, valorFin, frac);

    }

    bool FilaLlevaAsiento(int fila)
    {
        if (!usarFilasAlternadas) return true;
        return (fila - offsetFilaConAsiento) % 2 == 0;
    }

    float DistanciaArcoAAngulo(float distancia)
    {
        if (_longAcumInterior == null) return 0f;
        int pasos = _longAcumInterior.Length - 1;
        float paso = BuscarAngulo(_longAcumInterior, distancia, pasos);
        return paso * (anguloTotal / pasos);
    }

    void CachearAngulosPasillos()
    {
        _angulosPasillosSueltos = new List<float>();
        foreach (float d in distanciasPasillosSueltos)
            _angulosPasillosSueltos.Add(DistanciaArcoAAngulo(d));
    }

    float GradosParaAncho(float anchoMetros, int fila)
    {
        float radio = radioInferior + fila * anchoEscalon;
        float circunferencia = 2f * Mathf.PI * radio;
        if (circunferencia <= 0f) return 0f;
        return (anchoMetros / circunferencia) * 360f;
    }

    bool EsPasilloSueltoCodo(float angulo, int fila, float margenExtra = 0f)
    {
        if (_angulosPasillosSueltos == null) return false;

        float mitad = GradosParaAncho(anchoPasilloSuelto, fila) / 2f + margenExtra;
        foreach (float a in _angulosPasillosSueltos)
            if (Mathf.Abs(angulo - a) < mitad) return true;

        return false;
    }

    void CachearFranjas()
    {
        _gradosPorFranja = 0f;
        if (!usarFranjasDeColor || anchoFranja <= 0f) return;
        if (radioInferior <= 0f) return;

        float circunferenciaFila0 = 2f * Mathf.PI * radioInferior;
        _gradosPorFranja = (anchoFranja / circunferenciaFila0) * 360f;
    }

    Material MaterialDeFranja(float angulo)
    {
        if (!usarFranjasDeColor) return null;
        if (materialesFranja == null || materialesFranja.Count == 0) return null;
        if (_gradosPorFranja <= 0f) return null;

        float circunferenciaFila0 = 2f * Mathf.PI * radioInferior;
        float gradosOffset = (offsetFranja / circunferenciaFila0) * 360f;

        float t = angulo - gradosOffset;
        if (invertirSentido) t = anguloTotal - t;

        int indice = Mathf.FloorToInt(t / _gradosPorFranja);
        indice = ((indice % materialesFranja.Count) + materialesFranja.Count) % materialesFranja.Count;

        return materialesFranja[indice];
    }

    void GenerarAlambradoFrontal(GameObject contenedor)
    {
        if (!generarAlambradoFrontal || prefabAlambrado == null) return;
        if (espaciadoAlambrado <= 0f) return;


        float anguloIzqBoca = 0f;
        float anguloDerBoca = 0f;
        if (generarBocaLogistica)
        {
            float circunferencia = 2f * Mathf.PI * radioInferior;
            float gradosBoca = (anchoBocaLogistica / circunferencia) * 360f;
            anguloIzqBoca = anguloBocaLogistica - gradosBoca / 2f;
            anguloDerBoca = anguloBocaLogistica + gradosBoca / 2f;
        }

        int pasosMesh = 900;
        float[] longAcum = new float[pasosMesh + 1];
        longAcum[0] = 0f;

        float radio = radioInferior - profundidadPisoFrontal + offsetRadialAlambrado;

        for (int g = 1; g <= pasosMesh; g++)
        {
            float aA = (g - 1) * (anguloTotal / pasosMesh);
            float aB = g * (anguloTotal / pasosMesh);
            Vector3 pA = transform.TransformPoint(CalcularPunto(aA, radio, 0));
            Vector3 pB = transform.TransformPoint(CalcularPunto(aB, radio, 0));
            longAcum[g] = longAcum[g - 1] + Vector3.Distance(pA, pB);
        }

        float longitudTotal = longAcum[pasosMesh];
        float distancia = 0f;

        while (distancia < longitudTotal - espaciadoAlambrado / 2f)
        {
            float paso = BuscarAngulo(longAcum, distancia, pasosMesh);
            float angulo = paso * (anguloTotal / pasosMesh);

            if (generarBocaLogistica && angulo >= anguloIzqBoca && angulo <= anguloDerBoca)
            {
                distancia += espaciadoAlambrado;
                continue;
            }

            Vector3 pos = transform.TransformPoint(CalcularPunto(angulo, radio, 0));
            pos += Vector3.up * (alturaMuroFrontal + alturaAlambrado / 2f);

            float delta = 0.5f;
            float anguloA = Mathf.Max(0, angulo - delta);
            float anguloB = Mathf.Min(anguloTotal, angulo + delta);

            Vector3 pA = transform.TransformPoint(CalcularPunto(anguloA, radio, 0));
            Vector3 pB = transform.TransformPoint(CalcularPunto(anguloB, radio, 0));
            Vector3 tangente = (pB - pA).normalized;

            GameObject alambrado = Instantiate(prefabAlambrado, contenedor.transform);
            alambrado.transform.position = pos + tangente * offsetPivotAlambrado;
            alambrado.transform.rotation = Quaternion.LookRotation(tangente, Vector3.up)
                                         * Quaternion.Euler(rotacionAlambrado);

            distancia += espaciadoAlambrado;
        }
    }

    void GenerarVerjas(GameObject contenedor)
    {
        if (distanciasVerjas == null || distanciasVerjas.Count == 0) return;
        if (materialVerja == null) return;

        foreach (float distancia in distanciasVerjas)
        {
            float angulo = DistanciaArcoAAngulo(distancia);
            int filasAqui = FilasEnAngulo(angulo);
            if (filasAqui < 2) continue;

            GameObject verjaGO = new GameObject("Verja");
            verjaGO.transform.SetParent(contenedor.transform, false);

            // Postes gruesos cada N escalones, finos interpolados entre ellos
            int paso = Mathf.Max(1, escalonesEntrePostesGruesos);
            int divisiones = postesFinosEntreGruesos + 1;

            for (int f = 0; f < filasAqui; f += paso)
            {
                int fSiguiente = Mathf.Min(f + paso, filasAqui - 1);

                // Poste grueso en la fila f
                CrearPosteVerja(verjaGO.transform, angulo, f, diametroPosteGrueso);

                if (fSiguiente == f) break;

                // Postes finos entre f y fSiguiente
                for (int i = 1; i < divisiones; i++)
                {
                    float t = (float)i / divisiones;
                    float filaInterpolada = Mathf.Lerp(f, fSiguiente, t);
                    CrearPosteVerjaInterpolado(verjaGO.transform, angulo, filaInterpolada, diametroPosteFino);
                }
            }

            // Poste grueso final
            CrearPosteVerja(verjaGO.transform, angulo, filasAqui - 1, diametroPosteGrueso);

            // Caños horizontales a 0, 1, 2 y 3 metros
            for (int nivel = 0; nivel <= 3; nivel++)
                CrearCanioVerja(verjaGO.transform, angulo, filasAqui, nivel);
        }
    }

    void CrearPosteVerja(Transform padre, float angulo, int fila, float diametro)
    {
        CrearPosteVerjaInterpolado(padre, angulo, fila, diametro);
    }

    void CrearPosteVerjaInterpolado(Transform padre, float angulo, float filaFloat, float diametro)
    {
        int filaBase = Mathf.FloorToInt(filaFloat);
        float frac = filaFloat - filaBase;

        float radio = radioInferior + filaFloat * anchoEscalon;
        float y = CalcularAlturaAcumulada(filaBase)
                + frac * altoEscalon * ObtenerFactorParaFila(filaBase);

        float rad = angulo * Mathf.Deg2Rad;
        Vector3 posLocal = new Vector3(radio * Mathf.Cos(rad), y, radio * Mathf.Sin(rad));
        Vector3 pos = transform.TransformPoint(posLocal);

        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poste.name = "Poste_Verja";
        poste.transform.SetParent(padre);
        poste.transform.position = pos + Vector3.up * (alturaVerja / 2f);
        poste.transform.rotation = Quaternion.identity;
        poste.transform.localScale = new Vector3(diametro, alturaVerja / 2f, diametro);

        Collider col = poste.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Destroy(col);
            else DestroyImmediate(col);
        }

        poste.GetComponent<Renderer>().sharedMaterial = materialVerja;
    }

    void CrearCanioVerja(Transform padre, float angulo, int filasAqui, float alturaNivel)
    {
        float rad = angulo * Mathf.Deg2Rad;

        // Un segmento por fila, para que el cano siga la pendiente
        for (int f = 0; f < filasAqui - 1; f++)
        {
            float radioA = radioInferior + f * anchoEscalon;
            float radioB = radioInferior + (f + 1) * anchoEscalon;

            Vector3 pA = transform.TransformPoint(new Vector3(
                radioA * Mathf.Cos(rad), CalcularAlturaAcumulada(f), radioA * Mathf.Sin(rad)));
            Vector3 pB = transform.TransformPoint(new Vector3(
                radioB * Mathf.Cos(rad), CalcularAlturaAcumulada(f + 1), radioB * Mathf.Sin(rad)));

            pA += Vector3.up * alturaNivel;
            pB += Vector3.up * alturaNivel;

            CrearCanioEntrePuntos(pA, pB, diametroPosteFino, padre);
        }
    }

    void CrearCanioEntrePuntos(Vector3 pA, Vector3 pB, float diametro, Transform padre)
    {
        GameObject canio = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        canio.name = "Canio_Verja";
        canio.transform.SetParent(padre);

        Collider col = canio.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Destroy(col);
            else DestroyImmediate(col);
        }

        canio.transform.position = (pA + pB) / 2f;
        canio.transform.up = (pB - pA).normalized;
        canio.transform.localScale = new Vector3(diametro, Vector3.Distance(pA, pB) / 2f, diametro);

        canio.GetComponent<Renderer>().sharedMaterial = materialVerja;
    }

    void GenerarPasilloSuperior(GameObject contenedor)
    {
        if (!generarPasilloSuperior) return;

        int segmentos = cantidadPiezas;
        float anguloPorSegmento = anguloTotal / segmentos;

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangulos = new List<int>();

        for (int s = 0; s < segmentos; s++)
        {
            float anguloA = s * anguloPorSegmento;
            float anguloB = (s + 1) * anguloPorSegmento;

            Vector3 interiorA = PuntoCoronamiento(anguloA, 0f);
            Vector3 interiorB = PuntoCoronamiento(anguloB, 0f);
            Vector3 exteriorA = PuntoCoronamiento(anguloA, anchoPasilloSuperior);
            Vector3 exteriorB = PuntoCoronamiento(anguloB, anchoPasilloSuperior);

            interiorA = contenedor.transform.InverseTransformPoint(interiorA);
            interiorB = contenedor.transform.InverseTransformPoint(interiorB);
            exteriorA = contenedor.transform.InverseTransformPoint(exteriorA);
            exteriorB = contenedor.transform.InverseTransformPoint(exteriorB);

            int idx = vertices.Count;
            vertices.AddRange(new[] { interiorA, interiorB, exteriorA, exteriorB });
            triangulos.AddRange(new[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangulos.ToArray();
        mesh.RecalculateNormals();

        GameObject pisoGO = new GameObject("Pasillo_Superior");
        pisoGO.transform.SetParent(contenedor.transform);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;
        pisoGO.AddComponent<MeshFilter>().mesh = mesh;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialPasilloSuperior != null ? materialPasilloSuperior : MaterialMuro;
    }

    Vector3 PuntoCoronamiento(float angulo, float offsetRadial)
    {
        float filasFloat = FilasEnAnguloFloat(angulo);
        int filaBase = (int)filasFloat;
        float fraccion = filasFloat % 1f;

        float yBase = CalcularAlturaAcumulada(filaBase)
                    + fraccion * altoEscalon * ObtenerFactorParaFila(filaBase)
                    + altoEscalon * ObtenerFactorParaFila(filaBase);

        float radio = radioInferior + filasFloat * anchoEscalon + offsetRadial;
        float rad = angulo * Mathf.Deg2Rad;

        return transform.TransformPoint(
            new Vector3(radio * Mathf.Cos(rad), yBase, radio * Mathf.Sin(rad)));
    }

    bool BordesRealesDelVomito(List<Celda> mapa, float anguloVomito, int filaReferencia,
    out float anguloIzq, out float anguloDer)
    {
        anguloIzq = 0f;
        anguloDer = 0f;
        bool encontrado = false;

        foreach (Celda c in mapa)
        {
            if (c.fila != filaReferencia) continue;
            if (c.tipo != TipoCelda.Vacio) continue;

            // Solo las celdas vacias que pertenecen a este vomito
            float centro = (c.angStart + c.angEnd) / 2f;
            if (Mathf.Abs(centro - anguloVomito) > anguloTotal / 4f) continue;

            if (!encontrado)
            {
                anguloIzq = c.angStart;
                anguloDer = c.angEnd;
                encontrado = true;
            }
            else
            {
                if (c.angStart < anguloIzq) anguloIzq = c.angStart;
                if (c.angEnd > anguloDer) anguloDer = c.angEnd;
            }
        }

        return encontrado;
    }

    List<float> AngulosVomitos(float[] longAcumFilaLarga, int pasos, List<float> distanciasExplicitas)
    {
        List<float> angulos = new List<float>();

        if (distanciasExplicitas != null && distanciasExplicitas.Count > 0)
        {
            foreach (float d in distanciasExplicitas)
                angulos.Add(DistanciaArcoAAngulo(d));
            return angulos;
        }

        for (int v = 1; v <= vomitosPorLinea; v++)
        {
            float distObjetivo = longAcumFilaLarga[pasos] * v / (vomitosPorLinea + 1);
            float paso = BuscarAngulo(longAcumFilaLarga, distObjetivo, pasos);
            angulos.Add(paso * (anguloTotal / pasos));
        }

        return angulos;
    }

}
