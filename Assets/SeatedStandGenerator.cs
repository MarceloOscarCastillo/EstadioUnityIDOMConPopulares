using Estadio.Techo;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class SeatedStandGenerator : MonoBehaviour, IProveedorAnclajesTecho
{
    // Estructura simple para definir los cambios de alzada
    [System.Serializable]
    public struct RangoAlzada
    {
        public int filaInicio; // A partir de qué fila aplica
        public float multiplicador; // 1.0 = 40cm, 1.1 = 44cm, etc.
    }

    [Header("Prefabs")]
    public GameObject SeatersStandBlock;
    public GameObject Escalera;
    public GameObject AsientoPlatea;
    public GameObject PrefabPalcoVIP;

    [Header("Dimensiones")]
    public float anchoDeUnaPieza = 1.0f;
    public float largoMaximoTribuna = 118.0f;
    public float altoEscalonBase = 0.40f; // El valor base de 40cm
    public float profundidadEscalon = 0.8f;

    [Header("Prolongacion lateral sin asientos")]
    [Range(0f, 0.99f)] public float prolongacionIzquierda = 0f;
    [Range(0f, 0.99f)] public float prolongacionDerecha = 0f;

    [Header("Posicion butaca en escalon")]
    public float offsetZButaca = -0.35f; // posicion en profundidad del escalon
    public float elevacionCanio = 0f;

    [Header("Lógica de Grada")]
    public int numFilas = 40;
    public int asientosEntrePasillos = 12;
    public float anchoPasilloEscalera = 2.0f;
    public bool invertir = true;

    [Header("Escaleras de circulacion")]
    public GameObject prefabPeldano;          // un cubo 1x1x1
    public float alturaMaximaPeldano = 0.20f;


    [Header("Vomitos con pasillo lateral")]
    [Tooltip("Si true, el hueco va al centro y los pasillos a los costados")]
    public bool vomitosConPasilloLateral = false;
    public float anchoHuecoVomito = 4f;
    public float anchoPasilloLateralVomito = 1.2f;

    [Header("Posiciones de vomitos")]
    [Tooltip("Si esta vacia, los vomitos se derivan de asientosEntrePasillos")]
    public List<float> posicionesVomitos = new List<float>();

    [Header("Pasillo horizontal de vomitos")]
    public bool generarPasilloHorizontal = false;
    [Tooltip("Filas sin butacas que arrancan en la fila de los vomitos")]
    public int alturaPasilloHorizontal = 4;
    public Material materialPasilloHorizontal;

    [Header("Filas alternadas")]
    [Tooltip("Si true, intercala filas con butacas y filas apoyapies")]
    public bool usarFilasAlternadas = false;
    [Tooltip("Con 1, la fila 0 es apoyapies y la fila 1 lleva butacas")]
    public int offsetFilaConAsiento = 1;

    [Header("Pasillos verticales sueltos")]
    public List<float> posicionesPasillosSueltos = new List<float>();
    public float anchoPasilloSuelto = 1.2f;
    public Material materialPasilloSuelto;

    [Header("Configuración de Alzada (Pasos)")]
    // Aquí definís los saltos: Ej: Fila 0 -> 1.0 | Fila 20 -> 1.1 | Fila 35 -> 1.2
    public RangoAlzada[] rangosDeAlzada;

    [Header("Configuración Palco de Lujo (VIP)")]
    public bool tienePalcoVIP = true;
    public float largoPalcoVIP = 104f;
    public int filasQueOcupaPalco = 6;
    public float profundidadTotalVIP = 9.10f;
    public Material BlackVIPMaterial;

    [Header("Seguridad (Vómitos)")]
    public bool generarVomitos = true;
    public int filaInicioBoca = 5;
    public int altoBoca = 4;
    public bool tieneSegundaFilaVomitos = false;
    public int filaInicioBoca2 = 25;
    public Material MaterialMuroVomito;

    [Header("Zona libre alrededor del vómito")]
    [Tooltip("Filas sin asientos por delante del hueco, hacia el campo")]
    public int filasLibresDelanteVomito = 1;
    [Tooltip("Filas sin asientos por detrás del hueco")]
    public int filasLibresDetrasVomito = 1;
    [Tooltip("Metros sin asientos a cada costado, medidos desde el borde del hueco")]
    public float metrosLibresCostadosVomito = 1f;


    [Header("Muro Superior")]
    public bool generarMuroSuperior = true;
    public float alturaMuroSuperior = 2.0f;


    [Header("Pasillo Superior")]
    public bool generarPasilloSuperior = false;
    public float anchoPasilloSuperior = 2f;
    public Material materialPasilloSuperior;


    [Header("Muros Platea")]
    public bool generarMuroFrontal = true;
    public bool generarMurosLateralesPlatea = true;
    public float alturaMuroPlatea = 1.0f;
    public float profundidadPisoFrontal = 0.5f;
    public Material materialPisoFrontal;
    public Material MaterialMuroPlatea;

    [Header("Materiales")]
    public Material RedColour;
    public Material BlueColour;
    public Material GrisCemento;
    public Material Glass;    
    public float anchoFranja = 20f;

    [System.Serializable]
    public struct FranjaColor
    {
        [Tooltip("Metros desde el inicio de la tribuna donde arranca esta franja")]
        public float distanciaInicio;
        public Material material;
    }

    [Header("Franjas de color por tramos")]
    public bool usarFranjasPorTramos = false;
    public List<FranjaColor> franjasPorTramos = new List<FranjaColor>();
    [Tooltip("Material para los tramos no cubiertos por ninguna franja")]
    public Material materialFranjaPorDefecto;


    [Header("Recorte de Filas")]
    public bool usarRecorteFilas = false;
    public int filasEnExtremoIzquierdo = 48;
    public int filasEnExtremoDerecho = 48;
    public bool invertirRecorte = false;

    [Header("Soportes Estructurales")]
    public bool generarSoportes = false;
    public float separacionSoportes = 5f;
    public float alturaTramoVertical = 2f;
    public Material MaterialVigas;

    [Header("Prolongacion de la viga diagonal")]
    public bool prolongarVigaDiagonal = false;
    [Tooltip("Objeto cuya Y define hasta donde baja la viga. Si es null usa ground0Level")]
    public Transform referenciaNivelViga;
    [Tooltip("Metros que la viga penetra por debajo de ese nivel")]
    public float penetracionViga = 0.3f;


    [Header("Viga Vertical Interior")]
    public int filaVigaVerticalInterior = 5;
    public float alturaVigaVerticalInterior = 2f;

    [Header("Viga Vertical Exterior")]
    public int filaVigaVerticalExterior = 20;
    public float alturaVigaVerticalExterior = 4f;

    [Header("Viga Diagonal")]
    public int filaArranqueDiagonal = 3;
    public float mordidaViga = 0.05f;

    [Header("Viga Horizontal")]
    public bool tieneVigaHorizontal = true;

    [Header("Secciones Transversales")]
    public float anchoViga = 0.2f;
    public float altoViga = 0.2f;
    public float anchoVigaDiagonal = 0.2f;
    public float altoVigaDiagonal = 0.3f;

    [Header("Soporte de Techo")]
    public bool vigaDiagonalTerminaConSoportesDeTecho = false;
    public float metrajeExtraDiagonal = 1.0f;
    public float alturasSoporteTecho = 0.5f;
    public float grosorSoporteTecho = 0.2f;
    public float profundidadSoporteTecho = 1.0f;
    public float penetracionTensor = 1.0f;
    private readonly List<Vector3> coronamiento = new List<Vector3>();
    
    public IReadOnlyList<Vector3> CoronamientoLocal =>
    publicarCoronamientoTecho ? (IReadOnlyList<Vector3>)coronamiento : System.Array.Empty<Vector3>();

    [Header("Viga Longitudinal de Tensores")]
    public bool generarVigaLongitudinalTensores = true;
    public float anchoVigaTensores = 0.25f;
    public float altoVigaTensores = 0.35f;

    
    [Header("Vigas Transversales")]
    public bool tieneVigasTransversales = true;
    public float alturaUnionVigasInteriores = 1.5f;
    public float alturaUnionVigasExteriores = 3.5f;
    public float anchoVigaTransversal = 0.2f;
    public float altoVigaTransversal = 0.2f;

    [Header("Túnel de Jugadores")]
    public bool generarTunel = false;
    public float anchoTunel = 6f;
    public float anchoZonaBancas = 11f;
    public int filasQuitadasTunel = 3;
    public int filasQuitadasBancas = 2;
    public float profundidadBancaSuplentes = 0.8f;
    public GameObject prefabBancaSuplentes;

    [Header("Escalera Vómito")]
    public bool generarEscaleraVomito = false;
    public int numEscalonesVomito = 4;
    public float altoEscalonVomito = 0.20f;
    public float profundidadEscalonVomito = 0.30f;
    public Material materialEscaleraVomito;
    public Material materialBarandilla;
    public bool generarBarandillaEscalera = false;

    [Header("Circulación")]
    public bool generarCirculacion = false;
    public float largoCirculacion = 75f;
    public float profundidadCirculacion = 11f;
    public float yCirculacion = 1f;
    public float offsetXCirculacion = 0f;
    public float offsetZCirculacion = 0f;
    public Material materialCirculacion;
    public bool generarMuroCirculacion = false;
    public float alturaMuroCirculacion = 1.4f;
    public Material materialMuroCirculacion;

    [Header("Muro y Baranda Frontal")]
    public float alturaMuroFrontal = 0.20f;
    public bool generarBarandaFrontal = false;
    public GameObject prefabBaranda;
    public float alturaBaranda = 0.90f;
    public float offsetMuroHaciaElCampo = 0f;
    public float offsetPivotBaranda = 0.75f;

    private float zMuroFrontalCalculado = 0f;

    [Header("Nivel del Suelo")]
    public Transform ground0Level;

    [System.Serializable]
    public struct OverrideNumFilas
    {
        public EstadioConfigurator.TipoConfiguracion variante;
        public int numFilas;
    }

    [Header("Overrides por Variante")]
    public List<OverrideNumFilas> overridesNumFilas = new List<OverrideNumFilas>();

    [Header("Publicacion de Anclajes al Techo")]
    public bool publicarAnclajesTecho = false;
    public RolEstructuralTecho rolEnElTecho = RolEstructuralTecho.ParaleloAlCampo;
    public string idTribunaParaTecho = "sinNombre";
    public bool publicarCoronamientoTecho = true;

    private readonly List<Vector3> _cabezasTensores = new List<Vector3>();

    public bool PublicaAnclajesTecho => publicarAnclajesTecho;

    private List<float> _centrosVomitosCache;

    private float _bordeIzqReal;
    private float _bordeDerReal;

    private float _xCentroColIzq;
    private float _xCentroColDer;

    public GeometriaSoporte GeometriaDelSoporte
    {
        get
        {
            if (!generarSoportes) return default;

            float zBorde = ZBordeExteriorGrada(numFilas, 1f);

            float zExterior = filaVigaVerticalExterior * profundidadEscalon;
            float zInterior = filaVigaVerticalInterior * profundidadEscalon;

            float zArranque = filaArranqueDiagonal * profundidadEscalon;
            float yArranque = CalcularAlturaAcumuladaPlatea(filaArranqueDiagonal);
            float yFinal = CalcularAlturaAcumuladaPlatea(numFilas - 1);

            float avance = Mathf.Abs(zBorde - zArranque);
            float pendiente = avance > 1e-3f ? (yFinal - yArranque) / avance : 0f;

            return new GeometriaSoporte
            {
                distanciaVerticalExterior = Mathf.Abs(zBorde - zExterior),
                distanciaVerticalInterior = Mathf.Abs(zBorde - zInterior),
                pendienteDiagonal = pendiente
            };
        }
    }

    public RolEstructuralTecho RolEnElTecho => rolEnElTecho;
    public string IdParaTecho => idTribunaParaTecho;
    public IReadOnlyList<Vector3> CabezasTensoresLocales => _cabezasTensores;

    public Transform TransformSector => transform;


    [ContextMenu("Generar Platea")]

    void Start()
    {
        //if (Application.isPlaying)
        //GenerarSector();
    }

    public void GenerarSector()
    {
        Transform contenedorViejo = transform.Find("Contenedor_Platea_Recta");
        if (contenedorViejo != null) DestroyImmediate(contenedorViejo.gameObject);

        GameObject contenedor = new GameObject("Contenedor_Platea_Recta");
        contenedor.transform.SetParent(this.transform, false);
        contenedor.tag = "SectorEstadio";

        _centrosVomitosCache = CentrosVomitos();

        float multZ = invertir ? -1f : 1f;

        
        float margenLateralPalco = (largoMaximoTribuna - largoPalcoVIP) / 2f - anchoDeUnaPieza / 2f;


        float xActual = 0;
        int colAsiento = 0;

        float xPrimerBloque = float.MaxValue;
        float xUltimoBloque = float.MinValue;

        _xCentroColIzq = float.MaxValue;
        _xCentroColDer = float.MinValue;

        
        while (xActual < largoMaximoTribuna)
        {
            //bool esPasillo = (colAsiento >= asientosEntrePasillos);
            bool esPasillo = !vomitosConPasilloLateral && (colAsiento >= asientosEntrePasillos);

            int filasEnEstaColumna = FilasEnX(xActual);

            float alturaAcumulada = 0f;

            for (int f = 0; f < filasEnEstaColumna; f++)
            {
                float factorEscalaY = ObtenerFactorParaFila(f);
                float altoRealFila = altoEscalonBase * factorEscalaY;

                bool dentroDeXPalco = (xActual >= margenLateralPalco && xActual < (largoMaximoTribuna - margenLateralPalco));
                bool dentroDeFilaPalco = (f < filasQueOcupaPalco);
                bool zonaOcupadaPorPalco = tienePalcoVIP && dentroDeXPalco && dentroDeFilaPalco;

                

                bool esFilaVomito = generarVomitos && (
    (f >= filaInicioBoca && f < filaInicioBoca + altoBoca) ||
    (tieneSegundaFilaVomitos && f >= filaInicioBoca2 && f < filaInicioBoca2 + altoBoca));


                ZonaVomito zona = ClasificarZonaVomito(xActual);

                bool esHuecoVomito = vomitosConPasilloLateral
                    ? (zona == ZonaVomito.Hueco && esFilaVomito)
                    : (esPasillo && esFilaVomito);

                bool esPasilloVertical = EsPasilloSuelto(xActual)
                    || (vomitosConPasilloLateral && zona == ZonaVomito.PasilloLateral);


                bool esZonaEliminada = false;

                bool esSinAsientos = false;

                // Logica de tunel y bancas
                if (generarTunel)
                {
                    float centroX = largoMaximoTribuna / 2f;
                    float inicioTunel = centroX - anchoTunel / 2f;
                    float finTunel = centroX + anchoTunel / 2f;
                    float inicioBancaIzq = inicioTunel - anchoZonaBancas;
                    float finBancaDer = finTunel + anchoZonaBancas;

                    bool enZonaTunel = xActual >= inicioTunel && xActual < finTunel;
                    bool enZonaBancaIzq = xActual >= inicioBancaIzq && xActual < inicioTunel;
                    bool enZonaBancaDer = xActual >= finTunel && xActual < finBancaDer;
                    
                    if (enZonaTunel && f < filasQuitadasTunel) esZonaEliminada = true;
                    if ((enZonaBancaIzq || enZonaBancaDer) && f < filasQuitadasBancas) esZonaEliminada = true;

                    esSinAsientos = false;
                    if (enZonaTunel && f == filasQuitadasTunel) esSinAsientos = true;
                    if ((enZonaBancaIzq || enZonaBancaDer) && f == filasQuitadasBancas) esSinAsientos = true;

                }

                //if (!esZonaEliminada && !esHuecoVomito && !zonaOcupadaPorPalco)
                //{
                //    Vector3 posLocal;
                //    if (esPasillo)
                //        posLocal = new Vector3(
                //            xActual,
                //            alturaAcumulada,
                //            f * profundidadEscalon * multZ
                //        );
                //    else
                //        posLocal = new Vector3(
                //            xActual,
                //            alturaAcumulada + (altoEscalonBase * factorEscalaY / 2f),
                //            f * profundidadEscalon * multZ
                //        );

                //    GameObject bloque = Instantiate(esPasillo ? Escalera : SeatersStandBlock, transform.TransformPoint(posLocal), transform.rotation, contenedor.transform);


                //    if (esPasillo)
                //        bloque.transform.localScale = new Vector3(1, factorEscalaY, 1); // igual que antes
                //    else
                //        bloque.transform.localScale = new Vector3(
                //            anchoDeUnaPieza,
                //            altoEscalonBase * factorEscalaY,
                //            profundidadEscalon
                //        );


                //    if (invertir) bloque.transform.Rotate(0, 180, 0);

                //    bloque.transform.SetParent(contenedor.transform);


                //    bool esCaminable = esPasillo || EsZonaLibreVomito(xActual, f);

                //    bool esPasilloVerticalSuelto = EsPasilloSuelto(xActual);

                //    bool enPasilloHorizontal = EsPasilloHorizontal(xActual, f);


                //    Material matBloque = MaterialDeBloqueEnX(xActual, esCaminable, esPasilloVertical, enPasilloHorizontal);

                //    AplicarMaterialATodo(bloque, matBloque);

                //    bool ponerButacas = !esCaminable
                //                     && !esSinAsientos
                //                     && !esPasilloVertical
                //                     && !enPasilloHorizontal
                //                     && FilaLlevaAsiento(f);

                //    if (ponerButacas) PonerAsientos(bloque.transform, matBloque);


                //}

                if (!esZonaEliminada && !esHuecoVomito && !zonaOcupadaPorPalco)
                {
                    if (esPasillo)
                    {
                        Material matEsc = MaterialDeBloqueEnX(xActual, true, false, false);

                        GenerarEscaleraDeFila(contenedor.transform,
                                              xActual - anchoDeUnaPieza / 2f + anchoPasilloEscalera / 2f,
                                              anchoPasilloEscalera,
                                              f, alturaAcumulada, multZ, matEsc);
                    }
                    else
                    {
                        Vector3 posLocal = new Vector3(
                            xActual,
                            alturaAcumulada + (altoEscalonBase * factorEscalaY / 2f),
                            f * profundidadEscalon * multZ
                        );

                        GameObject bloque = Instantiate(SeatersStandBlock,
                            transform.TransformPoint(posLocal), transform.rotation, contenedor.transform);

                        bloque.transform.localScale = new Vector3(
                            anchoDeUnaPieza,
                            altoEscalonBase * factorEscalaY,
                            profundidadEscalon
                        );

                        if (invertir) bloque.transform.Rotate(0, 180, 0);

                        bloque.transform.SetParent(contenedor.transform);

                        bool esCaminable = EsZonaLibreVomito(xActual, f);
                        bool enPasilloHorizontal = EsPasilloHorizontal(xActual, f);

                        Material matBloque = MaterialDeBloqueEnX(xActual, esCaminable, esPasilloVertical, enPasilloHorizontal);

                        AplicarMaterialATodo(bloque, matBloque);

                        bool ponerButacas = !esCaminable
                                         && !esSinAsientos
                                         && !esPasilloVertical
                                         && !enPasilloHorizontal
                                         && FilaLlevaAsiento(f);

                        if (ponerButacas) PonerAsientos(bloque.transform, matBloque);
                    }
                }


                alturaAcumulada += altoRealFila;
            }

            if (xActual < xPrimerBloque) xPrimerBloque = xActual;
           
            float bordeDerColumna = esPasillo
                ? xActual + anchoPasilloEscalera
                : xActual + anchoDeUnaPieza / 2f;

            if (bordeDerColumna > xUltimoBloque) xUltimoBloque = bordeDerColumna;

            //esto es nuevo 26112026
            if (xActual < _xCentroColIzq) _xCentroColIzq = xActual;
            if (xActual > _xCentroColDer) _xCentroColDer = xActual;


            xActual += esPasillo ? anchoPasilloEscalera : anchoDeUnaPieza;
            colAsiento = esPasillo ? 0 : colAsiento + 1;
        }

        float alturaAcumuladaFinal = 0f;
        for (int i = 0; i < numFilas; i++)
            alturaAcumuladaFinal += altoEscalonBase * ObtenerFactorParaFila(i);

        if (tienePalcoVIP) GenerarEstructuraVIP(multZ, margenLateralPalco, contenedor.transform);

        
        _bordeIzqReal = xPrimerBloque - anchoDeUnaPieza / 2f;
        
        _bordeDerReal = xUltimoBloque + prolongacionDerecha;
       
        float bordeIzqGeom = xPrimerBloque - anchoDeUnaPieza / 2f;
        float bordeDerGeom = xUltimoBloque;

       
        GenerarProlongacionLateral(contenedor.transform, bordeIzqGeom, _xCentroColIzq, prolongacionIzquierda, true, multZ);
        GenerarProlongacionLateral(contenedor.transform, bordeDerGeom, _xCentroColDer, prolongacionDerecha, false, multZ);


        _bordeIzqReal -= prolongacionIzquierda;
     
        GenerarPasilloSuperior(multZ, contenedor.transform);

        if (generarMuroSuperior) CrearMuroCierreSuperior(multZ, contenedor.transform, alturaAcumuladaFinal);

        if (generarMuroFrontal) GenerarMuroFrontal(multZ, contenedor.transform);

        if (generarMurosLateralesPlatea) GenerarMurosLateralesPlatea(multZ, contenedor.transform);

        if (generarTunel)
        {
            GenerarBancasSuplentes(multZ, contenedor.transform);
            GenerarEscalinataJugadores(multZ, contenedor.transform);
            GenerarTunelJugadores(multZ, contenedor.transform);
        }

        if (generarVomitos)
        {
            if (vomitosConPasilloLateral)
            {
                foreach (float xCentro in _centrosVomitosCache)
                {
                    GenerarMurosVomitoLateral(xCentro, filaInicioBoca, multZ, contenedor.transform);
                    if (generarEscaleraVomito)
                        GenerarEscaleraDescendenteVomito(xCentro - anchoHuecoVomito / 2f, filaInicioBoca, multZ, contenedor.transform);

                    if (tieneSegundaFilaVomitos)
                    {
                        GenerarMurosVomitoLateral(xCentro, filaInicioBoca2, multZ, contenedor.transform);
                        if (generarEscaleraVomito)
                            GenerarEscaleraDescendenteVomito(xCentro - anchoHuecoVomito / 2f, filaInicioBoca2, multZ, contenedor.transform);
                    }
                }
            }

            else
            {
                foreach (float xCentro in _centrosVomitosCache)
                {
                    GenerarMurosVomitoCompleto(xCentro - anchoPasilloEscalera / 2f, filaInicioBoca, multZ, contenedor.transform);
                    if (generarEscaleraVomito)
                        GenerarEscaleraDescendenteVomito(xCentro - anchoPasilloEscalera / 2f, filaInicioBoca, multZ, contenedor.transform);

                    if (tieneSegundaFilaVomitos)
                    {
                        GenerarMurosVomitoCompleto(xCentro - anchoPasilloEscalera / 2f, filaInicioBoca2, multZ, contenedor.transform);
                        if (generarEscaleraVomito)
                            GenerarEscaleraDescendenteVomito(xCentro - anchoPasilloEscalera / 2f, filaInicioBoca2, multZ, contenedor.transform);
                    }
                }
            }

        }

        List<float> xSoportes = new List<float>();

        if (generarSoportes)
        {            
            xSoportes = GenerarSoportes(multZ, contenedor.transform, anchoDeUnaPieza, largoMaximoTribuna);
            GenerarVigasTransversales(multZ, contenedor.transform, anchoDeUnaPieza, largoMaximoTribuna);
            GenerarVigaLongitudinalTensores(xSoportes, multZ, contenedor.transform);

        }

        if (generarCirculacion) GenerarCirculacion(multZ, contenedor.transform);

        CachearCoronamiento(multZ);

        Debug.Log($"{gameObject.name}: {contenedor.GetComponentsInChildren<Transform>().Length} objetos");


        foreach (MeshFilter mf in contenedor.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            Bounds b = mf.sharedMesh.bounds;
            if (float.IsNaN(b.center.x) || float.IsNaN(b.center.y) || float.IsNaN(b.center.z) ||
                float.IsNaN(b.size.x) || float.IsNaN(b.size.y) || float.IsNaN(b.size.z))
                Debug.LogError($"Mesh invalido en: {mf.gameObject.name} (padre: {mf.transform.parent?.name})");
        }


        foreach (Transform hijo in contenedor.GetComponentsInChildren<Transform>())
        {
            if (hijo.gameObject != contenedor && Application.isPlaying)
                hijo.gameObject.isStatic = true;
        }

        if (Application.isPlaying)
            StaticBatchingUtility.Combine(contenedor);
    }

    int FilasEnX(float xActual)
    {
        if (!usarRecorteFilas) return numFilas;
        float t = xActual / largoMaximoTribuna;
        if (invertirRecorte) t = 1f - t;
        return Mathf.RoundToInt(Mathf.Lerp(filasEnExtremoIzquierdo, filasEnExtremoDerecho, t));
    }

    /// <summary>
    /// Cantidad de filas en forma continua, sin redondear. La grada avanza en escalones
    /// enteros, pero la estructura que la sostiene no tiene por que hacerlo: interpolando
    /// aca, las puntas de las diagonales quedan alineadas en una recta y la viga
    /// longitudinal deja de hacer zig-zag.
    /// </summary>
    float FilasEnXContinuo(float xActual)
    {
        if (!usarRecorteFilas) return numFilas;
        float t = xActual / largoMaximoTribuna;
        if (invertirRecorte) t = 1f - t;
        return Mathf.Lerp(filasEnExtremoIzquierdo, filasEnExtremoDerecho, t);
    }

    // Método para buscar qué multiplicador aplica a cada fila
    float ObtenerFactorParaFila(int fila)
    {
        float factor = 1.0f; // Default 40cm
        if (rangosDeAlzada == null || rangosDeAlzada.Length == 0) return factor;

        // Buscamos el rango más alto que sea menor o igual a la fila actual
        foreach (var rango in rangosDeAlzada)
        {
            if (fila >= rango.filaInicio) factor = rango.multiplicador;
        }
        return factor;
    }
    
    void GenerarMurosVomitoCompleto(float xInicioPasillo, int filaInicio, float mZ, Transform padre)
    {
        //float compensacionPivote = (anchoDeUnaPieza / 2f);
        //float xAjustado = xInicioPasillo - compensacionPivote;

        float xAjustado = xInicioPasillo;

        float[] posicionesX = { xAjustado, xAjustado + anchoPasilloEscalera };

        float yInicio = CalcularAlturaAcumuladaPlatea(filaInicio);

        //float zInicio = filaInicio * profundidadEscalon * mZ;
        float zInicio = (filaInicio * profundidadEscalon - profundidadEscalon / 2f) * mZ;


        float yFin = CalcularAlturaAcumuladaPlatea(filaInicio + altoBoca);

        //float zFin = (filaInicio + altoBoca) * profundidadEscalon * mZ;
        float zFin = ((filaInicio + altoBoca) * profundidadEscalon - profundidadEscalon / 2f) * mZ;


        foreach (float x in posicionesX)
        {
            GameObject muroGO = new GameObject("Muro_Lateral_Vomito");
            muroGO.transform.SetParent(padre);
            muroGO.transform.localPosition = Vector3.zero;
            muroGO.transform.localRotation = Quaternion.identity;
            muroGO.AddComponent<MeshFilter>().mesh = CrearMeshMuro(x, yInicio, zInicio, yFin, zFin);
            //muroGO.AddComponent<MeshRenderer>().sharedMaterial = BlueColour;
            muroGO.AddComponent<MeshRenderer>().sharedMaterial =
    MaterialMuroVomito != null ? MaterialMuroVomito : BlueColour;

        }

        GameObject dintel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dintel.name = "Muro_Superior_Vomito";
        dintel.transform.SetParent(padre);
        dintel.transform.localScale = new Vector3(anchoPasilloEscalera, 1.0f, 0.1f);
        dintel.transform.localPosition = new Vector3(xAjustado + (anchoPasilloEscalera / 2f), yFin + 0.5f, zFin);
        dintel.transform.localRotation = Quaternion.identity;
        //dintel.GetComponent<Renderer>().sharedMaterial = BlueColour;

        dintel.GetComponent<Renderer>().sharedMaterial =
    MaterialMuroVomito != null ? MaterialMuroVomito : BlueColour;

        DestroyImmediate(dintel.GetComponent<BoxCollider>());
    }

    Mesh CrearMeshMuro(float x, float yI, float zI, float yF, float zF)
    {
        Mesh mesh = new Mesh();
        float g = 0.05f; float hM = 1.0f;
        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, yI, zI); v[1] = new Vector3(x - g, yI + hM, zI);
        v[2] = new Vector3(x - g, yF, zF); v[3] = new Vector3(x - g, yF + hM, zF);
        v[4] = new Vector3(x + g, yI, zI); v[5] = new Vector3(x + g, yI + hM, zI);
        v[6] = new Vector3(x + g, yF, zF); v[7] = new Vector3(x + g, yF + hM, zF);
        mesh.vertices = v;
        mesh.triangles = new int[] { 0, 1, 2, 1, 3, 2, 4, 6, 5, 5, 6, 7, 0, 4, 1, 4, 5, 1, 2, 3, 6, 3, 7, 6, 1, 5, 3, 5, 7, 3, 0, 2, 4, 2, 6, 4 };
        mesh.RecalculateNormals();
        return mesh;
    }

    void CrearMuroCierreSuperior(float mZ, Transform padre, float yFinal)
    {

        float avancePasillo = generarPasilloSuperior ? anchoPasilloSuperior * mZ : 0f;

        

        if (!usarRecorteFilas)
        {
            float anchoTotal = _bordeDerReal - _bordeIzqReal;
            float xCentro = (_bordeIzqReal + _bordeDerReal) / 2f;

            Vector3 posLocal = new Vector3(xCentro, yFinal,
                ZBordeExteriorGrada(numFilas, mZ) + avancePasillo);

            GameObject muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
            muro.name = "Muro_Cierre_Superior";
            muro.transform.SetParent(padre);
            muro.transform.localScale = new Vector3(anchoTotal, alturaMuroSuperior, 0.2f);
            muro.transform.localPosition = posLocal + new Vector3(0, alturaMuroSuperior / 2f, 0);
            muro.transform.localRotation = Quaternion.identity;
            muro.GetComponent<Renderer>().sharedMaterial = BlueColour;
            DestroyImmediate(muro.GetComponent<BoxCollider>());
            return;
        }



        // Calcular los dos extremos del muro
        //int filasIzq = FilasEnX(0);
        //int filasDir = FilasEnX(largoMaximoTribuna);

        int filasIzq = FilasEnX(_bordeIzqReal);
        int filasDir = FilasEnX(_bordeDerReal);

        float yIzq = 0f;
        for (int i = 0; i < filasIzq; i++)
            yIzq += altoEscalonBase * ObtenerFactorParaFila(i);
        
        //float zIzq = filasIzq * profundidadEscalon * mZ;
        float zIzq = ZBordeExteriorGrada(filasIzq, mZ) + avancePasillo;

        float yDer = 0f;
        for (int i = 0; i < filasDir; i++)
            yDer += altoEscalonBase * ObtenerFactorParaFila(i);
        
        //float zDer = filasDir * profundidadEscalon * mZ;
        float zDer = ZBordeExteriorGrada(filasDir, mZ) + avancePasillo;


        float grosor = 0.2f;
        float g = grosor / 2f;

        GameObject muroGO = new GameObject("Muro_Cierre_Superior");
        muroGO.transform.SetParent(padre);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;

        Mesh mesh = new Mesh();
        Vector3[] v = new Vector3[8];

        
        v[0] = new Vector3(_bordeIzqReal, yIzq, zIzq - g);
        v[1] = new Vector3(_bordeIzqReal, yIzq + alturaMuroSuperior, zIzq - g);
        v[2] = new Vector3(_bordeDerReal, yDer, zDer - g);
        v[3] = new Vector3(_bordeDerReal, yDer + alturaMuroSuperior, zDer - g);
        v[4] = new Vector3(_bordeIzqReal, yIzq, zIzq + g);
        v[5] = new Vector3(_bordeIzqReal, yIzq + alturaMuroSuperior, zIzq + g);
        v[6] = new Vector3(_bordeDerReal, yDer, zDer + g);
        v[7] = new Vector3(_bordeDerReal, yDer + alturaMuroSuperior, zDer + g);


        mesh.vertices = v;
        mesh.triangles = new int[] {
        0, 1, 2, 1, 3, 2,  // cara frontal
        4, 6, 5, 5, 6, 7,  // cara trasera
        0, 4, 1, 4, 5, 1,  // lado izquierdo
        2, 3, 6, 3, 7, 6,  // lado derecho
        1, 5, 3, 5, 7, 3,  // techo
        0, 2, 4, 2, 6, 4   // piso
    };
        mesh.RecalculateNormals();

        muroGO.AddComponent<MeshFilter>().mesh = mesh;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea != null ? MaterialMuroPlatea : BlueColour; ;
    }

    void PonerAsientos(Transform padre, Material mat)
    {
        if (AsientoPlatea == null) return;

        float distanciaCentroACaraSuperiorBloque = altoEscalonBase / 2f;
        float yInicioSoporteButaca = distanciaCentroACaraSuperiorBloque + elevacionCanio;

        for (int i = 0; i < 2; i++)
        {
            float xPos = (i == 0) ? -0.25f : 0.25f;
            GameObject asiento = Instantiate(AsientoPlatea);
            asiento.transform.localScale = Vector3.one;
            Vector3 posLocal = new Vector3(xPos, yInicioSoporteButaca, offsetZButaca);
            asiento.transform.position = padre.TransformPoint(posLocal);
            asiento.transform.rotation = padre.rotation * Quaternion.Euler(0, 90f, 0f);
            asiento.transform.SetParent(padre, true);
            AplicarMaterialATodo(asiento, mat);
        }
    }

    void AplicarMaterialATodo(GameObject obj, Material mat)
    {
        foreach (var r in obj.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = mat;
    }

    float CalcularAlturaAcumuladaPlatea(int fila)
    {
        float altura = 0f;
        for (int i = 0; i < fila; i++)
            altura += altoEscalonBase * ObtenerFactorParaFila(i);
        return altura;
    }

    

    void GenerarMuroFrontal(float mZ, Transform padre)
    {
        if (!generarMuroFrontal) return;
        
        float margenLateralPalco = (largoMaximoTribuna - largoPalcoVIP) / 2f - anchoDeUnaPieza / 2f;

        float ySegmentoBajo = 0f;
        float ySegmentoAlto = 0f;
        for (int i = 0; i < filasQueOcupaPalco; i++)
            ySegmentoAlto += altoEscalonBase * ObtenerFactorParaFila(i);


        if (!tienePalcoVIP)
        {
            if (!generarTunel)
            {
                
                CrearSegmentoMuroFrontal(padre, _bordeIzqReal, _bordeDerReal, ySegmentoBajo, 0f, mZ);

            }
            else
            {
                float centroX = largoMaximoTribuna / 2f;
                float inicioTunel = centroX - anchoTunel / 2f;
                float finTunel = centroX + anchoTunel / 2f;
                float inicioBancaIzq = inicioTunel - anchoZonaBancas;
                float finBancaDer = finTunel + anchoZonaBancas;

                float yBancas = CalcularAlturaAcumuladaPlatea(filasQuitadasBancas);
                float yTunel = CalcularAlturaAcumuladaPlatea(filasQuitadasTunel);

                float zBancas = (filasQuitadasBancas * profundidadEscalon - profundidadEscalon / 2f) * mZ;
                float zTunel = (filasQuitadasTunel * profundidadEscalon - profundidadEscalon / 2f) * mZ;

                
                CrearSegmentoMuroFrontal(padre, _bordeIzqReal, inicioBancaIzq, ySegmentoBajo, 0f, mZ);

                CrearSegmentoMuroFrontal(padre, inicioBancaIzq, inicioTunel, yBancas, zBancas, mZ);
                CrearSegmentoMuroFrontal(padre, inicioTunel, finTunel, yTunel, zTunel, mZ);
                CrearSegmentoMuroFrontal(padre, finTunel, finBancaDer, yBancas, zBancas, mZ);
                
                CrearSegmentoMuroFrontal(padre, finBancaDer, _bordeDerReal, ySegmentoBajo, 0f, mZ);

                // Transicion normal -> bancas izquierda
                CrearTransicionMuroFrontal(padre, inicioBancaIzq, ySegmentoBajo, 0f, yBancas, zBancas, mZ);
                // Transicion bancas -> tunel izquierda
                CrearTransicionMuroFrontal(padre, inicioTunel, yBancas, zBancas, yTunel, zTunel, mZ);
                // Transicion tunel -> bancas derecha
                CrearTransicionMuroFrontal(padre, finTunel, yTunel, zTunel, yBancas, zBancas, mZ);
                // Transicion bancas -> normal derecha
                CrearTransicionMuroFrontal(padre, finBancaDer, yBancas, zBancas, ySegmentoBajo, 0f, mZ);

            }
        }


        else
        {
            // Segmento izquierdo (fila 0)
            
            CrearSegmentoMuroFrontal(padre, _bordeIzqReal, margenLateralPalco, ySegmentoBajo, 0f, mZ);


            // Triangulo de transicion izquierdo
            CrearTrianguloTransicion(padre, margenLateralPalco, ySegmentoBajo, ySegmentoAlto, 0f, mZ, true);

            // Segmento central (filasQueOcupaPalco)
            float zEscalonAlto = filasQueOcupaPalco * profundidadEscalon * mZ;
            CrearSegmentoMuroFrontal(padre, margenLateralPalco, largoMaximoTribuna - margenLateralPalco, ySegmentoAlto, zEscalonAlto, mZ);

            // Triangulo de transicion derecho
            CrearTrianguloTransicion(padre, largoMaximoTribuna - margenLateralPalco, ySegmentoBajo, ySegmentoAlto, 0f, mZ, false);

            // Segmento derecho (fila 0)
            

            CrearSegmentoMuroFrontal(padre, largoMaximoTribuna - margenLateralPalco, _bordeDerReal, ySegmentoBajo, 0f, mZ);


            // Pared triangular izquierda
            CrearParedTriangularPalco(padre, margenLateralPalco, ySegmentoAlto, mZ, true);
            // Pared triangular derecha
            CrearParedTriangularPalco(padre, largoMaximoTribuna - margenLateralPalco, ySegmentoAlto, mZ, false);
        }
    }

    void CrearSegmentoMuroFrontal(Transform padre, float xInicio, float xFin, float yBase, float zEscalon, float mZ)
    {
        float grosor = 0.1f;
        float g = grosor / 2f;
        float signo = (mZ >= 0) ? -1f : 1f;

        zEscalon = zEscalon + offsetMuroHaciaElCampo * signo;

        float zPiso = zEscalon + profundidadPisoFrontal * signo;
        zEscalon = zEscalon - offsetMuroHaciaElCampo * signo;
        float zMuro = zPiso + grosor * signo;

        Vector3 posMuroMundo = transform.TransformPoint(new Vector3(0, 0, zMuro));
        Vector3 posMuroLocal = padre.InverseTransformPoint(posMuroMundo);
        zMuroFrontalCalculado = posMuroLocal.z;

        // Piso
        GameObject pisoGO = new GameObject("Piso_Frontal");
        pisoGO.transform.SetParent(padre);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;

        Mesh meshPiso = new Mesh();
        Vector3[] vPiso = new Vector3[4];

        vPiso[0] = new Vector3(xInicio, yBase, zEscalon);
        vPiso[1] = new Vector3(xFin, yBase, zEscalon);
        vPiso[2] = new Vector3(xInicio, yBase, zPiso);
        vPiso[3] = new Vector3(xFin, yBase, zPiso);

        meshPiso.vertices = vPiso;

        meshPiso.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
        meshPiso.RecalculateNormals();
        pisoGO.AddComponent<MeshFilter>().mesh = meshPiso;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial = materialPisoFrontal != null ? materialPisoFrontal : MaterialMuroPlatea;

        // Muro
        GameObject muroGO = new GameObject("Muro_Frontal");
        muroGO.transform.SetParent(padre);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;

        Mesh meshMuro = new Mesh();
        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(xInicio, yBase, zMuro - g);
    
        v[1] = new Vector3(xInicio, yBase + alturaMuroFrontal, zMuro - g);

        v[2] = new Vector3(xFin, yBase, zMuro - g);
        
        v[3] = new Vector3(xFin, yBase + alturaMuroFrontal, zMuro - g);

        v[4] = new Vector3(xInicio, yBase, zMuro + g);
        
        v[5] = new Vector3(xInicio, yBase + alturaMuroFrontal, zMuro + g);
        v[6] = new Vector3(xFin, yBase, zMuro + g);

        v[7] = new Vector3(xFin, yBase + alturaMuroFrontal, zMuro + g);

        meshMuro.vertices = v;
        meshMuro.triangles = new int[] {
        0, 1, 2, 1, 3, 2,
        4, 6, 5, 5, 6, 7,
        0, 4, 1, 4, 5, 1,
        2, 3, 6, 3, 7, 6,
        1, 5, 3, 5, 7, 3,
        0, 2, 4, 2, 6, 4
    };
        meshMuro.RecalculateNormals();
        muroGO.AddComponent<MeshFilter>().mesh = meshMuro;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;

        
        if (generarBarandaFrontal && prefabBaranda != null)
        {
            float anchoPrefab = 1f;
            float longitudSegmento = xFin - xInicio;
            int cantidad = Mathf.FloorToInt(longitudSegmento / anchoPrefab);
            float offsetCentrado = (longitudSegmento - cantidad * anchoPrefab) / 2f;

            for (int i = 0; i < cantidad; i++)
            {
                float xPos = xInicio + offsetCentrado + i * anchoPrefab + offsetPivotBaranda;
                Vector3 posLocal = new Vector3(xPos, yBase + alturaMuroFrontal + alturaBaranda / 2f, zMuro);
                GameObject baranda = Instantiate(prefabBaranda, padre);
                baranda.transform.position = transform.TransformPoint(posLocal);
                baranda.transform.rotation = transform.rotation * Quaternion.Euler(0, -90f, 0);
            }            
        }

    }
   
    void CrearTrianguloTransicion(Transform padre, float x, float yBajo, float yAlto, float zBajo, float mZ, bool esIzquierdo)
    {
            float zAlto = filasQueOcupaPalco * profundidadEscalon * mZ;
            float signo = (mZ >= 0) ? -1f : 1f;
            float zPisoBajo = zBajo + profundidadPisoFrontal * signo;
            float zPisoAlto = zAlto + profundidadPisoFrontal * signo;
            float grosor = 0.1f;
            float g = grosor / 2f;

            GameObject triGO = new GameObject("Triangulo_Transicion");
            triGO.transform.SetParent(padre);
            triGO.transform.localPosition = Vector3.zero;
            triGO.transform.localRotation = Quaternion.identity;

            Mesh mesh = new Mesh();

            // 6 vertices: 3 del triangulo en cara frontal, 3 en cara trasera
            Vector3[] v = new Vector3[6];
            v[0] = new Vector3(x - g, yBajo, zPisoBajo);           // abajo frente
            v[1] = new Vector3(x - g, yAlto, zPisoAlto);           // arriba frente
            v[2] = new Vector3(x - g, yBajo + alturaMuroPlatea, zPisoBajo); // arriba del muro frente
            v[3] = new Vector3(x + g, yBajo, zPisoBajo);           // abajo atras
            v[4] = new Vector3(x + g, yAlto, zPisoAlto);           // arriba atras
            v[5] = new Vector3(x + g, yBajo + alturaMuroPlatea, zPisoBajo); // arriba del muro atras

            mesh.vertices = v;

            if (esIzquierdo)
                mesh.triangles = new int[] {
            0, 1, 2,       // cara frontal
            3, 5, 4,       // cara trasera
            0, 3, 1, 3, 4, 1,  // lado inferior
            1, 4, 2, 4, 5, 2,  // lado superior
            0, 2, 3, 2, 5, 3   // lado vertical
        };
            else
                mesh.triangles = new int[] {
            0, 2, 1,       // cara frontal invertida
            3, 4, 5,       // cara trasera invertida
            0, 1, 3, 3, 1, 4,  // lado inferior
            1, 2, 4, 4, 2, 5,  // lado superior
            0, 3, 2, 2, 3, 5
             };

        mesh.RecalculateNormals();
        triGO.AddComponent<MeshFilter>().mesh = mesh;
        triGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;
    }

    void CrearParedTriangularPalco(Transform padre, float x, float yAlto, float mZ, bool esIzquierdo)
    {
        float zBorde = -profundidadEscalon / 2f * mZ; // borde frontal primer escalon
        float zBordeAlto = (filasQueOcupaPalco * profundidadEscalon - profundidadEscalon / 2f) * mZ;
        float grosor = 0.1f;
        float g = grosor / 2f;

        GameObject paredGO = new GameObject("Pared_Triangular_Palco");
        paredGO.transform.SetParent(padre);
        paredGO.transform.localPosition = Vector3.zero;
        paredGO.transform.localRotation = Quaternion.identity;

        Mesh mesh = new Mesh();

        Vector3[] v = new Vector3[6];
        // Cara frontal (x - g)
        v[0] = new Vector3(x - g, 0f, zBorde);      // esquina inferior frontal
        v[1] = new Vector3(x - g, 0f, zBordeAlto);  // esquina inferior trasera
        v[2] = new Vector3(x - g, yAlto, zBordeAlto); // esquina superior
                                                      // Cara trasera (x + g)
        v[3] = new Vector3(x + g, 0f, zBorde);
        v[4] = new Vector3(x + g, 0f, zBordeAlto);
        v[5] = new Vector3(x + g, yAlto, zBordeAlto);

        mesh.vertices = v;

        if (esIzquierdo)
            mesh.triangles = new int[] {
            0, 2, 1,       // cara frontal
            3, 4, 5,       // cara trasera
            0, 1, 3, 3, 1, 4,  // base inferior
            1, 2, 4, 4, 2, 5,  // cara inclinada
            0, 3, 2, 3, 5, 2   // cara vertical
        };
        else
            mesh.triangles = new int[] {
            0, 1, 2,       // cara frontal
            3, 5, 4,       // cara trasera
            0, 3, 1, 3, 4, 1,  // base inferior
            1, 4, 2, 4, 5, 2,  // cara inclinada
            0, 2, 3, 2, 5, 3   // cara vertical
        };

        mesh.RecalculateNormals();
        paredGO.AddComponent<MeshFilter>().mesh = mesh;
        paredGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;
    }

    void GenerarMurosLateralesPlatea(float mZ, Transform padre)
    {
        if (!generarMurosLateralesPlatea) return;

        
        float margenLateralPalco = (largoMaximoTribuna - largoPalcoVIP) / 2f - anchoDeUnaPieza / 2f;

        // Muros laterales extremos
       
        float medioBloquePlatea = anchoDeUnaPieza / 2f;
        
        CrearMuroLateralPlatea(padre, _bordeIzqReal, _xCentroColIzq, mZ, false);
        CrearMuroLateralPlatea(padre, _bordeDerReal, _xCentroColDer, mZ, true);

        // Muros laterales internos (solo si hay palcos VIP)
        if (tienePalcoVIP)
        {
            CrearMuroLateralInternoPlatea(padre, margenLateralPalco, mZ, true);
            CrearMuroLateralInternoPlatea(padre, largoMaximoTribuna - margenLateralPalco, mZ, false);
        }
    }

    //void CrearMuroLateralPlatea(Transform padre, float x, float mZ, bool esIzquierdo)

    void CrearMuroLateralPlatea(Transform padre, float x, float xRefFilas, float mZ, bool esIzquierdo)

    {
        //int filasAqui = FilasEnX(x);
        int filasAqui = FilasEnX(xRefFilas);

        float grosor = 0.1f;
        float g = grosor / 2f;

        // Calcular altura acumulada total
        float yFinal = 0f;

        for (int i = 0; i < filasAqui; i++)
            yFinal += altoEscalonBase * ObtenerFactorParaFila(i);

        float zInicio = -profundidadEscalon / 2f * mZ; // borde frontal primer escalon
        float zFin = (filasAqui - 1) * profundidadEscalon * mZ + profundidadEscalon / 2f * mZ;

        // Pendiente del ultimo tramo
        int filaUltimoRango = 0;
       
        if (rangosDeAlzada != null && rangosDeAlzada.Length > 0)
            filaUltimoRango = Mathf.Min(rangosDeAlzada[rangosDeAlzada.Length - 1].filaInicio, filasAqui - 1);


        float yUltimoRangoInicio = CalcularAlturaAcumuladaPlatea(filaUltimoRango);
        float zUltimoRangoInicio = (filaUltimoRango * profundidadEscalon - profundidadEscalon / 2f) * mZ;
        float longitudZ = Mathf.Abs(zFin - zInicio);
        float pendiente = (yFinal - yUltimoRangoInicio) / Mathf.Abs(zFin - zUltimoRangoInicio);
        float yFinalCorregida = 0f + longitudZ * pendiente;

        GameObject muroGO = new GameObject("Muro_Lateral_Extremo");
        muroGO.transform.SetParent(padre);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;

        Mesh mesh = new Mesh();
        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, 0f, zInicio);
        v[1] = new Vector3(x - g, alturaMuroPlatea, zInicio);
        v[2] = new Vector3(x - g, yFinalCorregida, zFin);
        v[3] = new Vector3(x - g, yFinalCorregida + alturaMuroPlatea, zFin);
        v[4] = new Vector3(x + g, 0f, zInicio);
        v[5] = new Vector3(x + g, alturaMuroPlatea, zInicio);
        v[6] = new Vector3(x + g, yFinalCorregida, zFin);
        v[7] = new Vector3(x + g, yFinalCorregida + alturaMuroPlatea, zFin);

        mesh.vertices = v;

        if (esIzquierdo)
            mesh.triangles = new int[] {
            0, 1, 2, 1, 3, 2,
            4, 6, 5, 5, 6, 7,
            0, 4, 1, 4, 5, 1,
            2, 3, 6, 3, 7, 6,
            1, 5, 3, 5, 7, 3,
            0, 2, 4, 2, 6, 4
        };
        else
            mesh.triangles = new int[] {
            0, 2, 1, 1, 2, 3,
            4, 5, 6, 5, 7, 6,
            0, 1, 4, 4, 1, 5,
            2, 6, 3, 3, 6, 7,
            1, 3, 5, 5, 3, 7,
            0, 4, 2, 2, 4, 6
        };

        mesh.RecalculateNormals();
        muroGO.AddComponent<MeshFilter>().mesh = mesh;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;
    }

    void CrearMuroLateralInternoPlatea(Transform padre, float x, float mZ, bool esIzquierdo)
    {
        float grosor = 0.1f;
        float g = grosor / 2f;

        // Solo cubre las filas cortadas por los palcos
        float yFinal = CalcularAlturaAcumuladaPlatea(filasQueOcupaPalco);
        float zInicio = -profundidadEscalon / 2f * mZ;
        float zFin = (filasQueOcupaPalco * profundidadEscalon - profundidadEscalon / 2f) * mZ;

        GameObject muroGO = new GameObject("Muro_Lateral_Interno");
        muroGO.transform.SetParent(padre);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;

        Mesh mesh = new Mesh();
        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, 0f, zInicio);
        v[1] = new Vector3(x - g, alturaMuroPlatea, zInicio);
        v[2] = new Vector3(x - g, yFinal, zFin);
        v[3] = new Vector3(x - g, yFinal + alturaMuroPlatea, zFin);
        v[4] = new Vector3(x + g, 0f, zInicio);
        v[5] = new Vector3(x + g, alturaMuroPlatea, zInicio);
        v[6] = new Vector3(x + g, yFinal, zFin);
        v[7] = new Vector3(x + g, yFinal + alturaMuroPlatea, zFin);

        mesh.vertices = v;

        if (esIzquierdo)
            mesh.triangles = new int[] {
            0, 1, 2, 1, 3, 2,
            4, 6, 5, 5, 6, 7,
            0, 4, 1, 4, 5, 1,
            2, 3, 6, 3, 7, 6,
            1, 5, 3, 5, 7, 3,
            0, 2, 4, 2, 6, 4
        };
        else
            mesh.triangles = new int[] {
            0, 2, 1, 1, 2, 3,
            4, 5, 6, 5, 7, 6,
            0, 1, 4, 4, 1, 5,
            2, 6, 3, 3, 6, 7,
            1, 3, 5, 5, 3, 7,
            0, 4, 2, 2, 4, 6
        };

        mesh.RecalculateNormals();
        muroGO.AddComponent<MeshFilter>().mesh = mesh;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;
    }


    void GenerarEstructuraVIP(float multZ, float margenLateralPalco, Transform padre)
    {
        float anchoPalcoUnitario = 4.0f;
        int cantidadPalcos = Mathf.FloorToInt(largoPalcoVIP / anchoPalcoUnitario);

        float zInicioBajoPlatea = (profundidadEscalon * filasQueOcupaPalco) - (profundidadEscalon / 2f);
        float zCentro = (zInicioBajoPlatea + 9.1f / 2f+0.5f) * multZ;
        float yCentro = 3.6f / 2f + 0.5f;

        for (int i = 0; i < cantidadPalcos; i++)
        {
            float posX = margenLateralPalco + (i * anchoPalcoUnitario) + (anchoPalcoUnitario / 2f);

            GameObject palco = Instantiate(PrefabPalcoVIP, padre);
            palco.transform.localPosition = new Vector3(posX, yCentro, zCentro);
           
            palco.transform.localRotation = invertir ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);
        }
    }

    void GenerarSoporte(float x, float mZ, Transform padre)
    {
        // La cantidad de filas depende de la posicion: con recorte activo la platea sube
        // dentro de si misma, y cada viga tiene que llegar hasta donde llega la grada.
        //int filasAqui = FilasEnX(x);

        float filasAqui = FilasEnXContinuo(x);

        
       

        float zInterior = filaVigaVerticalInterior * profundidadEscalon * mZ;
        float zExterior = filaVigaVerticalExterior * profundidadEscalon * mZ;
        float zArranque = filaArranqueDiagonal * profundidadEscalon * mZ;

        float zFinal = ZBordeExteriorGrada(filasAqui, mZ) + (0.2f + metrajeExtraDiagonal) * mZ;
        
        float yArranque = CalcularAlturaAcumuladaCabecera(filaArranqueDiagonal);
        //float yFinDiagonal = CalcularAlturaAcumuladaCabecera(filasAqui - 1);
        float yFinDiagonal = AlturaAcumuladaContinua(filasAqui);

        float yBase = ground0Level != null ?
            padre.InverseTransformPoint(ground0Level.position).y : 0f;

        float alturaInterior = alturaVigaVerticalInterior - yBase;
        float alturaExterior = alturaVigaVerticalExterior - yBase;

        CrearVigaVertical(padre, x, yBase, zInterior, alturaInterior, anchoViga, altoViga);
        CrearVigaVertical(padre, x, yBase, zExterior, alturaExterior, anchoViga, altoViga);

        if (tieneVigaHorizontal)
            CrearVigaHorizontalZ(padre, x, alturaVigaVerticalInterior, zInterior, zExterior, anchoViga, altoViga);

        CrearVigaDiagonal(padre, x, zArranque, yArranque, zFinal, yFinDiagonal, mZ);

        if (vigaDiagonalTerminaConSoportesDeTecho)
        //CrearTensorTecho(padre, x, mZ);
        { CrearTensorTecho(padre, x, mZ, zFinal, yFinDiagonal); }
    }

    /// <summary>
    /// Punto donde nace el cable del techo: la esquina superior exterior de la viga
    /// diagonal, mas la altura del tensor. En coordenadas locales de la tribuna.
    /// </summary>
    public Vector3 PosicionCabezaViga(float x, float mZ, bool incluirTensor = true)
    {
        int filasAqui = FilasEnX(x);
        float zFinal = (filasAqui - 1) * profundidadEscalon * mZ + profundidadEscalon / 2f * mZ;
        float yFinDiagonal = CalcularAlturaAcumuladaCabecera(filasAqui - 1);

        float desplazamientoY = -(altoVigaDiagonal - mordidaViga);
        float y = yFinDiagonal + desplazamientoY + altoVigaDiagonal / 2f;

        if (incluirTensor && vigaDiagonalTerminaConSoportesDeTecho)
            y += alturasSoporteTecho;

        return new Vector3(x, y, zFinal);
    }

    void CrearTensorTecho(Transform padre, float x, float mZ, float zFinalDiagonal, float yFinDiagonal)
    {
        // Corrido hacia adentro medio espesor para que el cubo quede entero sobre la viga,
        // y hundido penetracionTensor para que se solape con ella en vez de apoyarse en su
        // borde superior.
        float zTensor = zFinalDiagonal - (profundidadSoporteTecho / 2f) * mZ;
        float yBase = yFinDiagonal - penetracionTensor;

        GameObject tensor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tensor.name = "Tensor_Techo";
        tensor.transform.SetParent(padre);
        tensor.transform.localScale = new Vector3(grosorSoporteTecho, alturasSoporteTecho, profundidadSoporteTecho);
        tensor.transform.localPosition = new Vector3(x, yBase + alturasSoporteTecho / 2f, zTensor);
        tensor.transform.localRotation = Quaternion.identity;
        tensor.GetComponent<Renderer>().sharedMaterial = MaterialVigas;
        DestroyImmediate(tensor.GetComponent<BoxCollider>());
    }
    
    List<float> GenerarSoportes(float mZ, Transform padre, float anchoDeUnaPieza, float largoMaximoTribuna)
    {
        var posicionesUsadas = new List<float>();

        if (!generarSoportes || MaterialVigas == null) { _cabezasTensores.Clear(); return posicionesUsadas; }
        
        List<(float xInicio, float xFin)> zonasProhibidas = new List<(float, float)>();

        if (generarTunel)
        {
            float centroX = largoMaximoTribuna / 2f;
            zonasProhibidas.Add((centroX - anchoTunel / 2f, centroX + anchoTunel / 2f));
        }

        float xActualVomito = 0;
        int colAsientoVomito = 0;
        while (xActualVomito < largoMaximoTribuna)
        {
            bool esPasillo = (colAsientoVomito >= asientosEntrePasillos);
            if (esPasillo)
                zonasProhibidas.Add((xActualVomito, xActualVomito + anchoPasilloEscalera));

            xActualVomito += esPasillo ? anchoPasilloEscalera : anchoDeUnaPieza;
            colAsientoVomito = esPasillo ? 0 : colAsientoVomito + 1;
        }

        float anchoTotal = largoMaximoTribuna;

        float xActual = 0f;

        float xAnterior = -1f;

        while (xActual < anchoTotal)
        {
            float xAjustada = AjustarXSoporte(xActual, zonasProhibidas);

            if (Mathf.Abs(xAjustada - xAnterior) > 0.01f)
            {
                GenerarSoporte(xAjustada, mZ, padre);
                posicionesUsadas.Add(xAjustada);
                xAnterior = xAjustada;
            }

            xActual += separacionSoportes;
        }

        _cabezasTensores.Clear();
        if (vigaDiagonalTerminaConSoportesDeTecho)
        {
            foreach (float x in posicionesUsadas)
                _cabezasTensores.Add(PosicionCabezaTensor(x, mZ));
        }

        return posicionesUsadas;
    }

    float AjustarXSoporte(float x, List<(float xInicio, float xFin)> zonasProhibidas)
    {
        foreach (var zona in zonasProhibidas)
        {
            if (x > zona.xInicio && x < zona.xFin)
            {
                float distIzq = x - zona.xInicio;
                float distDer = zona.xFin - x;
                return distIzq < distDer ? zona.xInicio : zona.xFin;
            }
        }
        return x;
    }


    void CrearVigaVertical(Transform padre, float x, float yBase, float z, float altura, float ancho, float alto)
    {
        GameObject viga = new GameObject("Viga_Vertical");
        viga.transform.SetParent(padre);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = ancho / 2f;
        float h = alto / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, yBase, z - h);
        v[1] = new Vector3(x - g, yBase + altura, z - h);
        v[2] = new Vector3(x - g, yBase, z + h);
        v[3] = new Vector3(x - g, yBase + altura, z + h);
        v[4] = new Vector3(x + g, yBase, z - h);
        v[5] = new Vector3(x + g, yBase + altura, z - h);
        v[6] = new Vector3(x + g, yBase, z + h);
        v[7] = new Vector3(x + g, yBase + altura, z + h);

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

    void CrearVigaHorizontalZ(Transform padre, float x, float y, float zInicio, float zFin, float ancho, float alto)
    {
        GameObject viga = new GameObject("Viga_Horizontal");
        viga.transform.SetParent(padre);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = ancho / 2f;
        float h = alto / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, y - h, zInicio);
        v[1] = new Vector3(x - g, y + h, zInicio);
        v[2] = new Vector3(x - g, y - h, zFin);
        v[3] = new Vector3(x - g, y + h, zFin);
        v[4] = new Vector3(x + g, y - h, zInicio);
        v[5] = new Vector3(x + g, y + h, zInicio);
        v[6] = new Vector3(x + g, y - h, zFin);
        v[7] = new Vector3(x + g, y + h, zFin);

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
    

    void CrearVigaDiagonal(Transform padre, float x, float zInicio, float yInicio, float zFin, float yFin, float mZ)
    {
        GameObject viga = new GameObject("Viga_Diagonal");
        viga.transform.SetParent(padre);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = anchoVigaDiagonal / 2f;
        float h = altoVigaDiagonal / 2f;

        // Direccion de la diagonal
        Vector3 dir = new Vector3(0, yFin - yInicio, zFin - zInicio).normalized;
        Vector3 perp = Vector3.Cross(dir, Vector3.right).normalized * h;

        // Desplazamiento Y para que la viga quede debajo de los escalones
        float desplazamientoY = -(altoVigaDiagonal - mordidaViga);

        Vector3 pInicio = new Vector3(x, yInicio + desplazamientoY, zInicio);

        Vector3 pFin = new Vector3(x, yFin + desplazamientoY, zFin);

        if (prolongarVigaDiagonal)
        {
            Transform refNivel = referenciaNivelViga != null ? referenciaNivelViga : ground0Level;

            if (refNivel != null)
            {
                float yDestinoLocal = transform.InverseTransformPoint(refNivel.position).y - penetracionViga;
                Vector3 dirProlong = (pFin - pInicio).normalized;

                if (Mathf.Abs(dirProlong.y) > 0.0001f)
                {
                    float t = (yDestinoLocal - pInicio.y) / dirProlong.y;
                    pFin = pInicio + dirProlong * t;
                }
            }
        }

        zFin = pFin.z;

        // Extremo inicio (diagonal)
        Vector3 i0 = new Vector3(x - g, pInicio.y - perp.y, pInicio.z - perp.z);
        Vector3 i1 = new Vector3(x - g, pInicio.y + perp.y, pInicio.z + perp.z);
        Vector3 i4 = new Vector3(x + g, pInicio.y - perp.y, pInicio.z - perp.z);
        Vector3 i5 = new Vector3(x + g, pInicio.y + perp.y, pInicio.z + perp.z);

        // Extremo final con corte VERTICAL (perpendicular al suelo)
        float yFinSuperior = pFin.y + h;
        float yFinInferior = pFin.y - h;
        Vector3 f2 = new Vector3(x - g, yFinInferior, zFin);
        Vector3 f3 = new Vector3(x - g, yFinSuperior, zFin);
        Vector3 f6 = new Vector3(x + g, yFinInferior, zFin);
        Vector3 f7 = new Vector3(x + g, yFinSuperior, zFin);

        Vector3[] v = new Vector3[] { i0, i1, f2, f3, i4, i5, f6, f7 };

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

    void GenerarVigasTransversales(float mZ, Transform padre, float anchoDeUnaPieza, float largoMaximoTribuna)
    {
        
        if (!tieneVigasTransversales) return;

        float anchoTotal = (largoMaximoTribuna/anchoDeUnaPieza) * anchoDeUnaPieza;
        float xInicio = separacionSoportes / 2f;
        float xFin = xInicio;

        while (xFin + separacionSoportes < anchoTotal)
            xFin += separacionSoportes;

        float zInterior = filaVigaVerticalInterior * profundidadEscalon * mZ;
        float zExterior = filaVigaVerticalExterior * profundidadEscalon * mZ;

        // Viga transversal interior
        CrearVigaTransversal(padre, xInicio, xFin, alturaUnionVigasInteriores, zInterior);
        // Viga transversal exterior
        CrearVigaTransversal(padre, xInicio, xFin, alturaUnionVigasExteriores, zExterior);
    }

    void CrearVigaTransversal(Transform padre, float xInicio, float xFin, float y, float z)
    {
        GameObject viga = new GameObject("Viga_Transversal");
        viga.transform.SetParent(padre);
        viga.transform.localPosition = Vector3.zero;
        viga.transform.localRotation = Quaternion.identity;

        float g = anchoVigaTransversal / 2f;
        float h = altoVigaTransversal / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(xInicio, y - h, z - g);
        v[1] = new Vector3(xInicio, y + h, z - g);
        v[2] = new Vector3(xInicio, y - h, z + g);
        v[3] = new Vector3(xInicio, y + h, z + g);
        v[4] = new Vector3(xFin, y - h, z - g);
        v[5] = new Vector3(xFin, y + h, z - g);
        v[6] = new Vector3(xFin, y - h, z + g);
        v[7] = new Vector3(xFin, y + h, z + g);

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

    float CalcularAlturaAcumuladaCabecera(int fila)
    {
        float altura = 0f;
        for (int i = 0; i < fila; i++)
            altura += altoEscalonBase * ObtenerFactorParaFila(i);
        return altura;
    }

    void GenerarBancasSuplentes(float mZ, Transform padre)
    {
        if (!generarTunel || prefabBancaSuplentes == null) return;

        float centroX = (largoMaximoTribuna / 2f)+1.8f;
        float inicioTunel = centroX - anchoTunel / 2f;
        float finTunel = centroX + anchoTunel / 2f;
        float inicioBancaIzq = inicioTunel - anchoZonaBancas;
        float finBancaDer = finTunel + anchoZonaBancas;

        float yBanca = CalcularAlturaAcumuladaPlatea(filasQuitadasBancas) + altoEscalonBase * (filasQuitadasBancas + 1);
        

        MeshFilter mf = null;
        foreach (MeshFilter m in prefabBancaSuplentes.GetComponentsInChildren<MeshFilter>())
        {
            if (m.gameObject.name == "MuroFrontal")
            {
                mf = m;
                break;
            }
        }
        float largoHorizontalBanca = mf != null ? mf.sharedMesh.bounds.size.x : 11.1f;

        float zBanca = (largoHorizontalBanca / 2f - profundidadEscalon / 2f) * mZ;


        float xCentroIzq = (inicioBancaIzq + inicioTunel) / 2f;
        GameObject bancaIzq = Instantiate(prefabBancaSuplentes, padre);
        bancaIzq.transform.localPosition = new Vector3(xCentroIzq, yBanca, zBanca);
        bancaIzq.transform.localRotation = Quaternion.Euler(0, 180, 0);

        float xCentroDer = (finTunel + finBancaDer) / 2f;
        GameObject bancaDer = Instantiate(prefabBancaSuplentes, padre);
        bancaDer.transform.localPosition = new Vector3(xCentroDer, yBanca, zBanca);
        bancaDer.transform.localRotation = Quaternion.Euler(0, 180, 0);
    }

    void GenerarEscalinataJugadores(float mZ, Transform padre)
    {
        if (!generarTunel) return;

        int numEscalones = 8;
        float profEscalon = 0.30f;
        float altoEscalon = 0.20f;
        float anchoEscalinata = anchoTunel;
        float centroX = largoMaximoTribuna / 2f;


        //float zInicio = 1.89001012f;

        float yInicio = -(numEscalones * altoEscalon - altoEscalon / 2f);
        float zInicio = filasQuitadasTunel * profundidadEscalon - profundidadEscalon / 2f;

        for (int e = 0; e < numEscalones; e++)
        {
            float yEscalon = yInicio + e * altoEscalon;
            float zEscalon = zInicio + (e * profEscalon + profEscalon / 2f) * (invertir ? 1f : -1f);

            GameObject escalonGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            escalonGO.name = $"Escalon_Tunel_{e}";
            escalonGO.transform.SetParent(padre);
            escalonGO.transform.localPosition = new Vector3(centroX, yEscalon + altoEscalon / 2f, zEscalon);
            escalonGO.transform.localScale = new Vector3(anchoEscalinata, altoEscalon, profEscalon);
            escalonGO.transform.localRotation = Quaternion.identity;

            if (GrisCemento != null)
                escalonGO.GetComponent<Renderer>().sharedMaterial = GrisCemento;

            DestroyImmediate(escalonGO.GetComponent<BoxCollider>());
        }
    }

    void CrearTransicionMuroFrontal(Transform padre, float x, float yInicio, float zInicio, float yFin, float zFin, float mZ)
    {
        float grosor = 0.1f;
        float g = grosor / 2f;
        float signo = (mZ >= 0) ? -1f : 1f;

        float zPisoInicio = zInicio + profundidadPisoFrontal * signo;
        float zMuroInicio = zPisoInicio + grosor * signo;

        float zPisoFin = zFin + profundidadPisoFrontal * signo;
        float zMuroFin = zPisoFin + grosor * signo;

        // Piso inclinado
        GameObject pisoGO = new GameObject("Piso_Transicion");
        pisoGO.transform.SetParent(padre);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;

        Mesh meshPiso = new Mesh();
        Vector3[] vPiso = new Vector3[4];
        vPiso[0] = new Vector3(x - g, yInicio, zInicio);
        vPiso[1] = new Vector3(x + g, yInicio, zInicio);
        vPiso[2] = new Vector3(x - g, yFin, zFin);
        vPiso[3] = new Vector3(x + g, yFin, zFin);
        meshPiso.vertices = vPiso;
        meshPiso.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
        meshPiso.RecalculateNormals();
        pisoGO.AddComponent<MeshFilter>().mesh = meshPiso;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;

        // Muro inclinado
        GameObject muroGO = new GameObject("Muro_Transicion");
        muroGO.transform.SetParent(padre);
        muroGO.transform.localPosition = Vector3.zero;
        muroGO.transform.localRotation = Quaternion.identity;

        Mesh meshMuro = new Mesh();
        Vector3[] v = new Vector3[8];
        v[0] = new Vector3(x - g, yInicio, zMuroInicio - g);
        v[1] = new Vector3(x - g, yInicio + alturaMuroPlatea, zMuroInicio - g);
        v[2] = new Vector3(x - g, yFin, zMuroFin - g);
        v[3] = new Vector3(x - g, yFin + alturaMuroPlatea, zMuroFin - g);
        v[4] = new Vector3(x + g, yInicio, zMuroInicio + g);
        v[5] = new Vector3(x + g, yInicio + alturaMuroPlatea, zMuroInicio + g);
        v[6] = new Vector3(x + g, yFin, zMuroFin + g);
        v[7] = new Vector3(x + g, yFin + alturaMuroPlatea, zMuroFin + g);

        meshMuro.vertices = v;
        meshMuro.triangles = new int[] {
        0, 1, 2, 1, 3, 2,
        4, 6, 5, 5, 6, 7,
        0, 4, 1, 4, 5, 1,
        2, 3, 6, 3, 7, 6,
        1, 5, 3, 5, 7, 3,
        0, 2, 4, 2, 6, 4
    };
        meshMuro.RecalculateNormals();
        muroGO.AddComponent<MeshFilter>().mesh = meshMuro;
        muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroPlatea;
    }

    void GenerarTunelJugadores(float mZ, Transform padre)
    {
        if (!generarTunel) return;

        int numEscalones = 8;
        float profEscalon = 0.30f;
        float altoEscalon = 0.20f;
        float largoPiso = 20f;
        float alturaMaxParedes = 3.5f;
        float alturaMaxTecho = 7f;
        float centroX = largoMaximoTribuna / 2f;
        float xIzq = centroX - anchoTunel / 2f;
        float xDer = centroX + anchoTunel / 2f;
        float grosor = 0.1f;

        // Z y Y del inicio de la escalinata (escalon 0, el mas bajo)
        float zInicioEscalinata = filasQuitadasTunel * profundidadEscalon - profundidadEscalon / 2f;
        float yInicioEscalinata = -(numEscalones * altoEscalon - altoEscalon / 2f);

        // Z del final de la escalinata = inicio de la platea del tunel
        float zFinEscalinata = zInicioEscalinata + numEscalones * profEscalon;
        //float zFinPiso = zFinEscalinata + largoPiso;

        float zFinPiso = zInicioEscalinata + largoPiso;


        // --- PISO ---
        GameObject pisoGO = new GameObject("Piso_Tunel");
        pisoGO.transform.SetParent(padre);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;

        Mesh meshPiso = new Mesh();
        Vector3[] vPiso = new Vector3[4];

        vPiso[0] = new Vector3(xIzq, yInicioEscalinata, zInicioEscalinata);
        vPiso[1] = new Vector3(xDer, yInicioEscalinata, zInicioEscalinata);
        vPiso[2] = new Vector3(xIzq, yInicioEscalinata, zFinPiso);
        vPiso[3] = new Vector3(xDer, yInicioEscalinata, zFinPiso);

        meshPiso.vertices = vPiso;
        meshPiso.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
        meshPiso.RecalculateNormals();
        pisoGO.AddComponent<MeshFilter>().mesh = meshPiso;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial = BlueColour;

        // --- PAREDES LATERALES ---
        float[] posicionesX = { xIzq, xDer };
        string[] nombres = { "Pared_Lateral_Izq", "Pared_Lateral_Der" };

        for (int lado = 0; lado < 2; lado++)
        {
            float x = posicionesX[lado];
            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            // TRAMO 1: Triangulo bajo la escalinata
            // La altura maxima es desde yInicioEscalinata hasta Y=0
            float alturaTriangulo = Mathf.Abs(yInicioEscalinata); // = 1.50

            for (int e = 0; e < numEscalones; e++)
            {
                float yBaseEscalon = yInicioEscalinata + e * altoEscalon;
                float zEscalon = zInicioEscalinata - e * profEscalon;
                //float zSiguiente = zEscalon - profEscalon;
                float zSiguiente = zEscalon + profEscalon;

                // Cada escalon genera un segmento rectangular
                int idx = verts.Count;
                verts.Add(new Vector3(x, yBaseEscalon, zEscalon));
                verts.Add(new Vector3(x, yBaseEscalon + alturaTriangulo, zEscalon));
                verts.Add(new Vector3(x, yBaseEscalon, zSiguiente));
                verts.Add(new Vector3(x, yBaseEscalon + alturaTriangulo, zSiguiente));

                if (lado == 0)
                {
                    tris.AddRange(new int[] { idx, idx + 1, idx + 2, idx + 1, idx + 3, idx + 2 });
                }
                else
                {
                    tris.AddRange(new int[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });
                }
            }

            // TRAMO 2: Bajo la platea siguiendo pendiente hasta 3.5m, luego horizontal

            float zActual = zInicioEscalinata;
            float yTecho = 0f; // altura de la cara inferior del escalon de platea
            int filaActual = filasQuitadasTunel;

            while (zActual < zFinPiso)
            {
                float zSiguiente = Mathf.Min(zActual + profundidadEscalon, zFinPiso);
                float yTechoSiguiente = Mathf.Min(yTecho + altoEscalonBase * ObtenerFactorParaFila(filaActual), alturaMaxParedes);

                int idx = verts.Count;
                verts.Add(new Vector3(x, yInicioEscalinata, zActual));        // base
                verts.Add(new Vector3(x, yTecho, zActual));                    // techo
                verts.Add(new Vector3(x, yInicioEscalinata, zSiguiente));     // base
                verts.Add(new Vector3(x, yTechoSiguiente, zSiguiente));       // techo

                if (lado == 0)
                    tris.AddRange(new int[] { idx, idx + 1, idx + 2, idx + 1, idx + 3, idx + 2 });
                else
                    tris.AddRange(new int[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });

                zActual = zSiguiente;
                yTecho = yTechoSiguiente;
                filaActual++;
            }


            Mesh mesh = new Mesh();
            mesh.vertices = verts.ToArray();
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();

            GameObject paredGO = new GameObject(nombres[lado]);
            paredGO.transform.SetParent(padre);
            paredGO.transform.localPosition = Vector3.zero;
            paredGO.transform.localRotation = Quaternion.identity;
            paredGO.AddComponent<MeshFilter>().mesh = mesh;
            paredGO.AddComponent<MeshRenderer>().sharedMaterial = BlueColour;
        }

        // --- TECHO ---
        List<Vector3> vertsTecho = new List<Vector3>();
        List<int> trisTecho = new List<int>();

        float zTechoActual = zInicioEscalinata;
        float yTechoActual = 0f;
        int filaTecho = filasQuitadasTunel;
        bool techoComenzado = false;
        float zInicioTecho = zInicioEscalinata;

        // Primero encontrar donde la altura llega a 3 metros
        while (zTechoActual < zFinPiso && yTechoActual < alturaMaxTecho)
        {
            float yTechoSiguiente = yTechoActual + altoEscalonBase * ObtenerFactorParaFila(filaTecho);
            float zTechoSiguiente = Mathf.Min(zTechoActual + profundidadEscalon, zFinPiso);

            if (!techoComenzado && yTechoActual >= 3f)
            {
                techoComenzado = true;
                zInicioTecho = zTechoActual;
            }

            if (techoComenzado)
            {
                if (yTechoSiguiente > alturaMaxTecho) yTechoSiguiente = alturaMaxTecho;

                int idx = vertsTecho.Count;
                vertsTecho.Add(new Vector3(xIzq, yTechoActual, zTechoActual));
                vertsTecho.Add(new Vector3(xDer, yTechoActual, zTechoActual));
                vertsTecho.Add(new Vector3(xIzq, yTechoSiguiente, zTechoSiguiente));
                vertsTecho.Add(new Vector3(xDer, yTechoSiguiente, zTechoSiguiente));

                trisTecho.AddRange(new int[] { idx, idx + 2, idx + 1, idx + 1, idx + 2, idx + 3 });
            }

            zTechoActual = zTechoSiguiente;
            yTechoActual = yTechoSiguiente;
            filaTecho++;
        }

        Mesh meshTecho = new Mesh();
        meshTecho.vertices = vertsTecho.ToArray();
        meshTecho.triangles = trisTecho.ToArray();
        meshTecho.RecalculateNormals();

        GameObject techoGO = new GameObject("Techo_Tunel");
        techoGO.transform.SetParent(padre);
        techoGO.transform.localPosition = Vector3.zero;
        techoGO.transform.localRotation = Quaternion.identity;
        techoGO.AddComponent<MeshFilter>().mesh = meshTecho;
        techoGO.AddComponent<MeshRenderer>().sharedMaterial = BlueColour;
    }

    //void GenerarEscaleraDescendenteVomito(float xPasillo, int filaInicio, float mZ, Transform padre)
    //{
    //    float yBase = CalcularAlturaAcumuladaPlatea(filaInicio);
    //    float zBase = filaInicio * profundidadEscalon * mZ;
    //    float anchoPasillo = anchoPasilloEscalera;
    //    float xCentro = xPasillo + anchoPasillo / 2f;

    //    float anchoReal = 1f;
    //    Renderer r = Escalera.GetComponentInChildren<Renderer>();
    //    if (r != null) anchoReal = r.bounds.size.x;

    //    float factorY = altoEscalonVomito / altoEscalonBase;

    //    List<GameObject> escalonesGenerados = new List<GameObject>();


    //    for (int e = 0; e < numEscalonesVomito; e++)
    //    {
    //        float yEscalon = yBase - (e + 1) * altoEscalonVomito;
    //        float zEscalon = zBase + (e * profundidadEscalonVomito + profundidadEscalonVomito / 2f) * mZ;

    //        GameObject escalonGO = Instantiate(Escalera, padre);

    //        escalonGO.transform.position = transform.TransformPoint(
    //            new Vector3(xCentro, yEscalon + altoEscalonVomito / 2f, zEscalon));

    //        escalonGO.transform.rotation = transform.rotation * Quaternion.Euler(0, 180, 0);

    //        escalonGO.transform.localScale = new Vector3(anchoPasillo/2, factorY, profundidadEscalonVomito / profundidadEscalon);

    //        if (materialEscaleraVomito != null) 
    //        {
    //            AplicarMaterialATodo(escalonGO, materialEscaleraVomito);
    //        }

    //        else if (GrisCemento != null) 
    //        {
    //            AplicarMaterialATodo(escalonGO, GrisCemento);
    //        }


    //        escalonesGenerados.Add(escalonGO);
    //    }

    //    if (generarEscaleraVomito && materialBarandilla != null)
    //        GenerarBarandillaEscalera(xPasillo, filaInicio, mZ, padre);
    //}

    void GenerarEscaleraDescendenteVomito(float xPasillo, int filaInicio, float mZ, Transform padre)
    {
        float yBase = CalcularAlturaAcumuladaPlatea(filaInicio);
        float zBase = (filaInicio * profundidadEscalon - profundidadEscalon / 2f) * mZ;

        float ancho = anchoPasilloEscalera;
        float xCentro = xPasillo + ancho / 2f;

        Material mat = materialEscaleraVomito != null ? materialEscaleraVomito : GrisCemento;

        for (int e = 0; e < numEscalonesVomito; e++)
        {
            float yCentro = yBase - (e + 1) * altoEscalonVomito + altoEscalonVomito / 2f;
            float zCentro = zBase + (e * profundidadEscalonVomito + profundidadEscalonVomito / 2f) * mZ;

            GameObject p = Instantiate(SeatersStandBlock,
                transform.TransformPoint(new Vector3(xCentro, yCentro, zCentro)),
                transform.rotation, padre);

            p.transform.localScale = new Vector3(ancho, altoEscalonVomito, profundidadEscalonVomito);
            p.name = "Peldano_Vomito";

            AplicarMaterialATodo(p, mat);
        }

        if (generarEscaleraVomito && materialBarandilla != null)
            GenerarBarandillaEscalera(xPasillo, filaInicio, mZ, padre);
    }


    void GenerarBarandillaEscalera(float xPasillo, int filaInicio, float mZ, Transform padre)
    {
        float diametro = 0.05f;
        float alturaBarandilla = 1.0f;
        
        float xIzq = xPasillo;

        float xDer = xPasillo + anchoPasilloEscalera;
        
        float yBase = CalcularAlturaAcumuladaPlatea(filaInicio);

        float zBase = (filaInicio * profundidadEscalon - profundidadEscalon / 2f) * mZ;

        float[] posicionesX = { xIzq + diametro, xDer - diametro };

        foreach (float x in posicionesX)
        {
            // Top del primer escalon
            Vector3 pInicio = transform.TransformPoint(new Vector3(x,
                yBase - altoEscalonVomito + alturaBarandilla,
                zBase + profundidadEscalonVomito / 2f * mZ));

            // Top del ultimo escalon
            Vector3 pFin = transform.TransformPoint(new Vector3(x,
                yBase - numEscalonesVomito * altoEscalonVomito + alturaBarandilla,
                zBase + (numEscalonesVomito * profundidadEscalonVomito - profundidadEscalonVomito / 2f) * mZ));

            // Caño principal inclinado
            CrearCañoEntreDosPuntos(pInicio, pFin, diametro, padre);

            // Soporte vertical primer escalon
            Vector3 baseInicio = transform.TransformPoint(new Vector3(x,
                yBase - altoEscalonVomito,
                zBase + profundidadEscalonVomito / 2f * mZ));
            CrearCañoEntreDosPuntos(baseInicio, pInicio, diametro, padre);

            // Soporte vertical ultimo escalon
            Vector3 baseFin = transform.TransformPoint(new Vector3(x,
                yBase - numEscalonesVomito * altoEscalonVomito,
                zBase + (numEscalonesVomito * profundidadEscalonVomito - profundidadEscalonVomito / 2f) * mZ));
            CrearCañoEntreDosPuntos(baseFin, pFin, diametro, padre);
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

    void GenerarCirculacion(float mZ, Transform padre)
    {
        if (!generarCirculacion) return;

        GameObject circulacionGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        circulacionGO.name = "Circulacion";
        circulacionGO.transform.SetParent(padre);
        circulacionGO.transform.localScale = new Vector3(largoCirculacion, 0.1f, profundidadCirculacion);
        circulacionGO.transform.position = transform.TransformPoint(
            new Vector3(offsetXCirculacion, yCirculacion, offsetZCirculacion * mZ));
        circulacionGO.transform.rotation = transform.rotation;

        if (materialCirculacion != null)
            circulacionGO.GetComponent<Renderer>().sharedMaterial = materialCirculacion;

        DestroyImmediate(circulacionGO.GetComponent<BoxCollider>());

        if (generarMuroCirculacion)
        {
            GameObject muroGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            muroGO.name = "Muro_Circulacion";
            muroGO.transform.SetParent(padre);
            muroGO.transform.localScale = new Vector3(largoCirculacion, alturaMuroCirculacion, 0.1f);
            muroGO.transform.position = transform.TransformPoint(
                new Vector3(offsetXCirculacion,
                            yCirculacion + alturaMuroCirculacion / 2f,
                            (offsetZCirculacion + profundidadCirculacion / 2f) * mZ));
            muroGO.transform.rotation = transform.rotation;

            if (materialMuroCirculacion != null)
                muroGO.GetComponent<Renderer>().sharedMaterial = materialMuroCirculacion;

            DestroyImmediate(muroGO.GetComponent<BoxCollider>());
        }
    }

    float ZBordeExteriorGrada(float filas, float mZ)
    {
        if (usarRecorteFilas) 
        {
            return filas * profundidadEscalon * mZ;
        }


        return ((filas - 0.35f) * profundidadEscalon) * mZ;
    }

    // ============================================================================
    //  2. Punto de la cabeza del tensor, en coordenadas locales de la tribuna
    // ============================================================================

    /// <summary>
    /// Extremo superior del tensor de techo en la posicion X dada. Es de donde nace el
    /// cable, y es lo que se publica al registro del techo. Replica exactamente el
    /// calculo de GenerarSoporte y CrearTensorTecho.
    /// </summary>
    public Vector3 PosicionCabezaTensor(float x, float mZ)
    {
        

        float filasAqui = FilasEnXContinuo(x);
        float zFinal = ZBordeExteriorGrada(filasAqui, mZ) + (0.2f + metrajeExtraDiagonal) * mZ;
        float yFinDiagonal = AlturaAcumuladaContinua(filasAqui);

        float zFinalDiagonal = ZBordeExteriorGrada(filasAqui, mZ) + (0.2f + metrajeExtraDiagonal) * mZ;
        

        float zTensor = zFinalDiagonal - (profundidadSoporteTecho / 2f) * mZ;
        float yBase = yFinDiagonal - penetracionTensor;

        return new Vector3(x, yBase + alturasSoporteTecho, zTensor);
    }


    // ============================================================================
    //  3. Viga longitudinal que ata todos los tensores
    // ============================================================================

    /// <summary>
    /// Corre apoyada sobre la arista superior interior de los tensores, la del lado del
    /// campo. Como la platea puede ganar filas a lo largo de X, los tensores estan a
    /// distinta altura y la viga sale como polilinea siguiendo la rampa.
    /// </summary>
    void GenerarVigaLongitudinalTensores(List<float> posicionesX, float mZ, Transform padre)
    {
        if (!generarVigaLongitudinalTensores) return;
        if (posicionesX == null || posicionesX.Count < 2) return;

        var ejes = new List<Vector3>(posicionesX.Count);

        foreach (float x in posicionesX)
        {
            Vector3 cabeza = PosicionCabezaTensor(x, mZ);

            // Arista interior del tensor (lado campo), y desde ahi el eje de la viga.
            float zArista = cabeza.z - (profundidadSoporteTecho / 2f) * mZ;

            ejes.Add(new Vector3(
                x,
                cabeza.y + altoVigaTensores / 2f,
                zArista + (anchoVigaTensores / 2f) * mZ));
        }

        var verts = new List<Vector3>();
        var tris = new List<int>();

        float g = anchoVigaTensores / 2f;
        float h = altoVigaTensores / 2f;

        for (int i = 0; i < ejes.Count; i++)
        {
            Vector3 e = ejes[i];
            verts.Add(new Vector3(e.x, e.y - h, e.z - g));
            verts.Add(new Vector3(e.x, e.y + h, e.z - g));
            verts.Add(new Vector3(e.x, e.y + h, e.z + g));
            verts.Add(new Vector3(e.x, e.y - h, e.z + g));
        }

        for (int i = 0; i < ejes.Count - 1; i++)
        {
            int a = i * 4;
            int b = (i + 1) * 4;

            for (int c = 0; c < 4; c++)
            {
                int c1 = c;
                int c2 = (c + 1) % 4;
                tris.AddRange(new[] { a + c1, a + c2, b + c1, a + c2, b + c2, b + c1 });
            }
        }

        // Tapas de los extremos
        tris.AddRange(new[] { 0, 2, 1, 0, 3, 2 });
        int u = (ejes.Count - 1) * 4;
        tris.AddRange(new[] { u, u + 1, u + 2, u, u + 2, u + 3 });

        Mesh mesh = new Mesh();
        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();

        GameObject vigaGO = new GameObject("Viga_Longitudinal_Tensores");
        vigaGO.transform.SetParent(padre);
        vigaGO.transform.localPosition = Vector3.zero;
        vigaGO.transform.localRotation = Quaternion.identity;
        vigaGO.AddComponent<MeshFilter>().mesh = mesh;
        vigaGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialVigas;
    }


    // ============================================================================
    //  4. Publicacion al registro del techo
    // ============================================================================

    /// <summary>
    /// Publica un anclaje por tensor, mas los dos de los extremos de la viga longitudinal,
    /// que es donde se cuelgan los cables en la zona del codo, alli donde ya no hay vigas
    /// diagonales de la grada.
    ///
    /// IMPORTANTE: se llama ANTES del Static Batching. Despues de batchear, las posiciones
    /// se pierden.
    /// </summary>
    /// 
    

    float AlturaAcumuladaContinua(float filas)
    {
        int entera = Mathf.FloorToInt(filas);
        float fraccion = filas - entera;

        float altura = CalcularAlturaAcumuladaCabecera(entera);
        if (fraccion > 0f)
            altura += altoEscalonBase * ObtenerFactorParaFila(entera) * fraccion;

        return altura;
    }

    /// <summary>
    /// Recorre el ancho de la platea registrando la cara superior del ultimo escalon de cada
    /// columna. Con recorte de filas la altura varia a lo largo de X, y esta polilinea la
    /// sigue.
    /// </summary>
    void CachearCoronamiento(float mZ)
    {
        coronamiento.Clear();

        float paso = 2f;   // un punto cada dos metros alcanza para el faldon
        for (float x = 0f; x <= largoMaximoTribuna; x += paso)
        {
            int filas = FilasEnX(x);
            if (filas <= 0) continue;

            float y = CalcularAlturaAcumuladaPlatea(filas - 1);
            float z = ZBordeExteriorGrada(filas, mZ);

            coronamiento.Add(new Vector3(x, y, z));
        }
    }

    bool FilaLlevaAsiento(int fila)
    {
        if (!usarFilasAlternadas) return true;
        return (fila - offsetFilaConAsiento) % 2 == 0;
    }

    bool EsPasilloSuelto(float xActual)
    {
        if (posicionesPasillosSueltos == null) return false;

        foreach (float xPasillo in posicionesPasillosSueltos)
        {
            float mitad = anchoPasilloSuelto / 2f;
            if (xActual >= xPasillo - mitad && xActual < xPasillo + mitad)
                return true;
        }

        return false;
    }

    List<float> CentrosVomitos()
    {
        if (posicionesVomitos != null && posicionesVomitos.Count > 0)
            return posicionesVomitos;

        // Modo clasico: derivados del conteo de columnas
        List<float> centros = new List<float>();
        float x = 0f;
        int col = 0;

        while (x < largoMaximoTribuna)
        {
            bool esPasillo = (col >= asientosEntrePasillos);
            if (esPasillo)
                //centros.Add(x + anchoPasilloEscalera / 2f);
                centros.Add(x - anchoDeUnaPieza / 2f + anchoPasilloEscalera / 2f);

            float avance = esPasillo ? anchoPasilloEscalera : anchoDeUnaPieza;
            if (avance <= 0f) break;

            x += avance;
            col = esPasillo ? 0 : col + 1;
        }
    
        return centros;
    }

    enum ZonaVomito { Fuera, Hueco, PasilloLateral }

    ZonaVomito ClasificarZonaVomito(float xActual)
    {
        if (!vomitosConPasilloLateral) return ZonaVomito.Fuera;
        if (_centrosVomitosCache == null) return ZonaVomito.Fuera;

        foreach (float xCentro in _centrosVomitosCache)
        {
            float mitadHueco = anchoHuecoVomito / 2f;
            float mitadTotal = mitadHueco + anchoPasilloLateralVomito;

            float d = Mathf.Abs(xActual - xCentro);
            if (d < mitadHueco) return ZonaVomito.Hueco;
            if (d < mitadTotal) return ZonaVomito.PasilloLateral;
        }

        return ZonaVomito.Fuera;
    }

    void GenerarMurosVomitoLateral(float xCentro, int filaInicio, float mZ, Transform padre)
    {
        Debug.Log($"GenerarMurosVomitoLateral llamado: xCentro={xCentro}, filaInicio={filaInicio}");


        float mitadHueco = anchoHuecoVomito / 2f;
        float[] posicionesX = { xCentro - mitadHueco, xCentro + mitadHueco};

        float yInicio = CalcularAlturaAcumuladaPlatea(filaInicio);
        float zInicio = filaInicio * profundidadEscalon * mZ;
        

        float yFin = CalcularAlturaAcumuladaPlatea(filaInicio + altoBoca);

        float zFin = (filaInicio + altoBoca) * profundidadEscalon * mZ;
        

        foreach (float x in posicionesX)
        {
            GameObject muroGO = new GameObject("Muro_Lateral_Vomito");
            muroGO.transform.SetParent(padre);
            muroGO.transform.localPosition = Vector3.zero;
            muroGO.transform.localRotation = Quaternion.identity;
            muroGO.AddComponent<MeshFilter>().mesh = CrearMeshMuro(x, yInicio, zInicio, yFin, zFin);
            muroGO.AddComponent<MeshRenderer>().sharedMaterial = MaterialMuroVomito != null ? MaterialMuroVomito : BlueColour;
        }

        GameObject dintel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dintel.name = "Muro_Superior_Vomito";
        dintel.transform.SetParent(padre);
        dintel.transform.localScale = new Vector3(anchoHuecoVomito, 1.0f, 0.1f);
        dintel.transform.localPosition = new Vector3(xCentro, yFin + 0.5f, zFin);
        dintel.transform.localRotation = Quaternion.identity;
        dintel.GetComponent<Renderer>().sharedMaterial = MaterialMuroVomito != null ? MaterialMuroVomito : BlueColour;
        DestroyImmediate(dintel.GetComponent<BoxCollider>());
    }

    bool EsPasilloHorizontal(float xActual, int fila)
    {
        if (!generarPasilloHorizontal) return false;
        if (_centrosVomitosCache == null || _centrosVomitosCache.Count == 0) return false;

        float xMin = float.MaxValue;
        float xMax = float.MinValue;
        foreach (float x in _centrosVomitosCache)
        {
            if (x < xMin) xMin = x;
            if (x > xMax) xMax = x;
        }

        if (xActual < xMin || xActual > xMax) return false;

        
        int desde = Mathf.Max(0, filaInicioBoca - AlturaRealPasilloHorizontal());
        int hasta = filaInicioBoca - 1;

        if (fila >= desde && fila <= hasta) return true;

        if (tieneSegundaFilaVomitos)
        {
            int desde2 = Mathf.Max(0, filaInicioBoca2 - AlturaRealPasilloHorizontal());
            int hasta2 = filaInicioBoca2 - 1;
            if (fila >= desde2 && fila <= hasta2) return true;
        }

        return false;
    }

    int AlturaRealPasilloHorizontal()
    {
        int alto = Mathf.Max(1, alturaPasilloHorizontal);
        if (!usarFilasAlternadas) return alto;

        // La primera fila despues del pasillo (donde arranca el vomito)
        // debe respetar la paridad: si ahi va butaca, extendemos una fila
        if (FilaLlevaAsiento(filaInicioBoca)) alto++;

        return alto;
    }

    void GenerarPasilloSuperior(float mZ, Transform padre)
    {
        if (!generarPasilloSuperior) return;

        float avance = anchoPasilloSuperior * mZ;

        if (!usarRecorteFilas)
        {
            float yFinal = 0f;
            for (int i = 0; i < numFilas; i++)
                yFinal += altoEscalonBase * ObtenerFactorParaFila(i);

            float zInterior = ZBordeExteriorGrada(numFilas, mZ);
            float zExterior = zInterior + avance;

            CrearPisoPasilloSuperior(padre,
                new Vector3(0f, yFinal, zInterior),
                new Vector3(largoMaximoTribuna, yFinal, zInterior),
                new Vector3(0f, yFinal, zExterior),
                new Vector3(largoMaximoTribuna, yFinal, zExterior));
            return;
        }

        // Con recorte: el pasillo sigue la linea de coronamiento
        int filasIzq = FilasEnX(0);
        int filasDer = FilasEnX(largoMaximoTribuna);

        float yIzq = 0f;
        for (int i = 0; i < filasIzq; i++)
            yIzq += altoEscalonBase * ObtenerFactorParaFila(i);

        float yDer = 0f;
        for (int i = 0; i < filasDer; i++)
            yDer += altoEscalonBase * ObtenerFactorParaFila(i);

        float zIzq = ZBordeExteriorGrada(filasIzq, mZ);
        float zDer = ZBordeExteriorGrada(filasDer, mZ);

        CrearPisoPasilloSuperior(padre,
            new Vector3(0f, yIzq, zIzq),
            new Vector3(largoMaximoTribuna, yDer, zDer),
            new Vector3(0f, yIzq, zIzq + avance),
            new Vector3(largoMaximoTribuna, yDer, zDer + avance));
    }

    void CrearPisoPasilloSuperior(Transform padre, Vector3 iA, Vector3 iB, Vector3 eA, Vector3 eB)
    {
        GameObject pisoGO = new GameObject("Pasillo_Superior");
        pisoGO.transform.SetParent(padre);
        pisoGO.transform.localPosition = Vector3.zero;
        pisoGO.transform.localRotation = Quaternion.identity;

        Mesh mesh = new Mesh();
        mesh.vertices = new Vector3[] { iA, iB, eA, eB };
        mesh.triangles = new int[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateNormals();

        pisoGO.AddComponent<MeshFilter>().mesh = mesh;
        pisoGO.AddComponent<MeshRenderer>().sharedMaterial =
            materialPasilloSuperior != null ? materialPasilloSuperior : MaterialMuroPlatea;
    }

    Material MaterialDeFranjaEnX(float xActual)
    {
        if (!usarFranjasPorTramos) return null;
        if (franjasPorTramos == null || franjasPorTramos.Count == 0) return null;

        Material elegido = null;
        float mejorInicio = float.MinValue;

        foreach (FranjaColor f in franjasPorTramos)
        {
            if (f.distanciaInicio <= xActual && f.distanciaInicio > mejorInicio)
            {
                mejorInicio = f.distanciaInicio;
                elegido = f.material;
            }
        }

        return elegido != null ? elegido : materialFranjaPorDefecto;
    }

    bool EsZonaLibreVomito(float xActual, int fila)
    {
        if (!generarVomitos) return false;

        if (_centrosVomitosCache == null || _centrosVomitosCache.Count == 0) return false;

        bool filaAfectada = (fila >= filaInicioBoca - filasLibresDelanteVomito
                          && fila < filaInicioBoca + altoBoca + filasLibresDetrasVomito);

        if (!filaAfectada && tieneSegundaFilaVomitos)
            filaAfectada = (fila >= filaInicioBoca2 - filasLibresDelanteVomito
                         && fila < filaInicioBoca2 + altoBoca + filasLibresDetrasVomito);

        if (!filaAfectada) return false;

        float mitadHueco = (vomitosConPasilloLateral ? anchoHuecoVomito : anchoPasilloEscalera) / 2f;
        float alcance = mitadHueco + metrosLibresCostadosVomito;

        foreach (float xCentro in _centrosVomitosCache)
            if (Mathf.Abs(xActual - xCentro) <= alcance) return true;

        return false;
    }

    

    void GenerarProlongacionLateral(Transform contenedor, float xBordeExterior, float xRefFilas,
                                float ancho, bool haciaIzquierda, float multZ)
    {
        if (ancho <= 0.001f) return;

        float signo = haciaIzquierda ? -1f : 1f;
        float xCentro = xBordeExterior + signo * (ancho / 2f);

        int filas = FilasEnX(xRefFilas);
        
        float alturaAcumulada = 0f;

        for (int f = 0; f < filas; f++)
        {
            
            float altoRealFila = altoEscalonBase * ObtenerFactorParaFila(f);

            Vector3 posLocal = new Vector3(
                xCentro,
                alturaAcumulada + altoRealFila / 2f,
                f * profundidadEscalon * multZ
            );

            GameObject bloque = Instantiate(SeatersStandBlock,
                transform.TransformPoint(posLocal), transform.rotation, contenedor);

            bloque.transform.localScale = new Vector3(ancho, altoRealFila, profundidadEscalon);
            bloque.name = "Escalon_Prolongacion";

            Material mat = MaterialDeBloqueEnX(
                xRefFilas,
                false,
                EsPasilloSuelto(xRefFilas),
                EsPasilloHorizontal(xRefFilas, f));

            AplicarMaterialATodo(bloque, mat);

            alturaAcumulada += altoRealFila;
        }
    }



    Material MaterialDeBloqueEnX(float x, bool esCaminable, bool esPasilloVertical, bool enPasilloHorizontal)
    {
        if (esPasilloVertical && materialPasilloSuelto != null) return materialPasilloSuelto;
        if (esCaminable || esPasilloVertical) return GrisCemento;
        if (enPasilloHorizontal && materialPasilloHorizontal != null) return materialPasilloHorizontal;

        Material matTramo = MaterialDeFranjaEnX(x);
        if (matTramo != null) return matTramo;

        return (Mathf.FloorToInt(x / anchoFranja) % 2 == 0) ? BlueColour : RedColour;
    }

    //void GenerarEscaleraDeFila(Transform contenedor, float xCentro, float ancho,
    //                       int fila, float alturaAcumulada, float multZ, Material mat)
    //{
    //    float hFila = altoEscalonBase * ObtenerFactorParaFila(fila);

    //    int n = Mathf.Max(1, Mathf.CeilToInt(hFila / alturaMaximaPeldano));
    //    float hPeldano = hFila / n;
    //    float pPeldano = profundidadEscalon / n;

    //    for (int k = 0; k < n; k++)
    //    {
    //        Vector3 posLocal = new Vector3(
    //            xCentro,
    //            alturaAcumulada + k * hPeldano + hPeldano / 2f,
    //            (fila * profundidadEscalon + k * pPeldano) * multZ
    //        );

    //        GameObject p = Instantiate(SeatersStandBlock,
    //            transform.TransformPoint(posLocal), transform.rotation, contenedor);

    //        p.transform.localScale = new Vector3(ancho, hPeldano, pPeldano);
    //        p.name = "Peldano";

    //        AplicarMaterialATodo(p, mat);
    //    }
    //}

    void GenerarEscaleraDeFila(Transform contenedor, float xCentro, float ancho,
                           int fila, float alturaAcumulada, float multZ, Material mat)
    {
        float hFila = altoEscalonBase * ObtenerFactorParaFila(fila);

        int n = Mathf.Max(1, Mathf.CeilToInt(hFila / alturaMaximaPeldano));
        float hPeldano = hFila / n;
        float pPeldano = profundidadEscalon / n;

        float zBordeFila = fila * profundidadEscalon - profundidadEscalon / 2f;

        for (int k = 0; k < n; k++)
        {
            Vector3 posLocal = new Vector3(
                xCentro,
                alturaAcumulada + k * hPeldano + hPeldano / 2f,
                (zBordeFila + (k + 0.5f) * pPeldano) * multZ
            );

            GameObject p = Instantiate(SeatersStandBlock,
                transform.TransformPoint(posLocal), transform.rotation, contenedor);

            p.transform.localScale = new Vector3(ancho, hPeldano, pPeldano);
            p.name = "Peldano";

            AplicarMaterialATodo(p, mat);
        }
    }


}