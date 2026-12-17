using CesiumForUnity;
using Estadio.Techo;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EstadioConfigurator : MonoBehaviour
{
    // Las distintas variantes de tu estadio
    public enum TipoConfiguracion
    {        
        Inauguracion = 0,
        EstadioPopularesSoloCabecerasYCodosInferiores = 1,
        EstadioPopularesEn2CodosSuperiores = 2,
        EstadioConPopularLateralBaja = 3,
        EstadioTodosLosCodosPopulares = 4,
        EstadioConPopularLateralAlta = 5,
        PopularesAbajoPlateasArriba = 6,
        CabecerasProlongadas = 7,
        MaximaCapacidad = 8,
        Asimetrico = 9,
        IDOMOriginal = 10,
        Sugerida = 11,
        SugeridaAmpliada = 12,
        TerceraBandejaMarmol = 13,
        PlateasYCodosMarmolAmpliados = 14,
        Preinauguracion = 15,
        Recitales = 16,
        AmpliacionFinal = 17,
        TooMuch = 18,
        OficinaUrbana = 19,
        Bidegain_Actual = 100,
        Bidegain_Terminado = 101,
        Bidegain_Arena = 102,
        Bidegain_Arena_Corto = 103,
        Bidegain_Terminado_Plus = 104,
        Bidegain_Ampliado = 105,
        Bidegain_Cerrado_Populares = 106,
        Bidegain_Cerrado_Plateas = 107,
        PolideportivoMasEventosTransitorio = 20,
        PolideportivoTransitorioPreparadoParaRecital = 21,
        PolideportivoTransitorioPreparadoParaRecitalCorto = 22,
    }

    [Header("Predio")]
    public GameObject raizEstadioBoedo;
    public GameObject raizUsoTransitorio;
    public GameObject tilesGoogle;

    [Header("Recorte de tiles")]
    public CesiumPolygonRasterOverlay overlayPredio;
    public CesiumCartographicPolygon poligonoEstadio;
    public CesiumCartographicPolygon poligonoUsoTransitorio;


    [System.Serializable]
    public struct DatosVariante
    {
        public TipoConfiguracion variante;
        public string nombre;
        public int capacidadTotal;
        public int capacidadPopulares;
        public int capacidadPlateas;
        public int capacidadPalcos;
        
    }

    [System.NonSerialized]
    public List<DatosVariante> variantesConsultadas = new List<DatosVariante>();

    [System.Serializable]
    public struct PerfilEstadio
    {
        [Tooltip("Nombre de la variante que estás configurando (Ej: Estadio Grande)")]
        public TipoConfiguracion nombreVariante;

        [Tooltip("Arrastrá acá todos los objetos de tu jerarquía que querés que se VEAN en esta variante.")]
        // Al usar MonoBehaviour, Unity guarda la referencia exacta a ESE objeto de la escena.
        // Un mismo objeto (Ej: Platea Norte) puede estar metido en las listas de varios perfiles a la vez.
        public List<MonoBehaviour> sectoresActivos;

        public PisoOperativoController.TipoPisoOperativo pisoOperativo;


        public bool muestraEstadio;
        public bool muestraUsoTransitorio;
        public CesiumCartographicPolygon poligonoRecorte;

    }

    [Header("Variante del Estadio Seleccionada")]
    [Tooltip("Elegí qué variante querés aplicar en el Inspector.")]
    public TipoConfiguracion varianteAActivar;

    [Header("Perfiles de Configuración")]
    [Tooltip("Definí acá tus variantes y qué objetos (controllers) se prenden en cada una.")]
    public List<PerfilEstadio> perfilesDeEstadio = new List<PerfilEstadio>();

    private TipoConfiguracion? varianteAnterior = null;
    private PerfilEstadio perfilAnterior;

    [Header("Techo")]
    [Tooltip("Objeto que define el origen y la orientacion del sistema del techo: " +
         "centro del campo, ejes alineados. Si queda vacio se usa el mundo.")]
    public Transform origenTecho;    
    public Estadio.Techo.ControladorTecho controladorTecho;

    private readonly RegistroAnclajesTecho registroTecho = new RegistroAnclajesTecho();
    public RegistroAnclajesTecho RegistroTecho => registroTecho;

    public Matrix4x4 MatrizTecho => origenTecho != null
        ? origenTecho.worldToLocalMatrix
        : Matrix4x4.identity;

    private readonly RegistroCoronamientos registroCoronamientos = new RegistroCoronamientos();
    public RegistroCoronamientos RegistroCoronamientos => registroCoronamientos;

    private GeometriaSoporte geometriaSoporteXNegativo;
    private GeometriaSoporte geometriaSoporteXPositivo;

    public GeometriaSoporte GeometriaSoporteXNegativo => geometriaSoporteXNegativo;
    public GeometriaSoporte GeometriaSoporteXPositivo => geometriaSoporteXPositivo;



    [ContextMenu("Aplicar Configuración Seleccionada")]
public void AplicarConfiguracionEstadio()
{
    if (perfilesDeEstadio == null || perfilesDeEstadio.Count == 0)
    {
        Debug.LogWarning("No hay perfiles configurados en el Inspector.");
        return;
    }

    // 1. Buscamos el perfil que elegiste en el menú desplegable
    PerfilEstadio perfilElegido = default;

    bool encontrado = false;
    foreach (PerfilEstadio perfil in perfilesDeEstadio)
    {
        if (perfil.nombreVariante == varianteAActivar)
        {
            perfilElegido = perfil;
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
    {
        Debug.LogError($"No creaste ningún perfil en la lista para la variante: {varianteAActivar}");
        return;
    }

        AplicarRecortePredio(perfilElegido);

        if (raizEstadioBoedo != null)
            raizEstadioBoedo.SetActive(perfilElegido.muestraEstadio);

        if (raizUsoTransitorio != null)
            raizUsoTransitorio.SetActive(perfilElegido.muestraUsoTransitorio);        
        
        PisoOperativoController piso = Object.FindFirstObjectByType<PisoOperativoController>();
        if (piso != null) piso.CambiarTipo(perfilElegido.pisoOperativo);

        GeneradorTorresTechoBidegain torres =
    Object.FindFirstObjectByType<GeneradorTorresTechoBidegain>(FindObjectsInactive.Include);
        if (torres != null)
        {
            bool hayTechoActual = perfilElegido.sectoresActivos.Contains(torres);

            foreach (GameObject go in torres.objetosLigados)
                if (go != null) go.SetActive(hayTechoActual);
        }


        if (controladorTecho != null) controladorTecho.Ocultar();

        // En modo diseño, regenerar primero los sectores del perfil
        if (!Application.isPlaying)
    {
        foreach (MonoBehaviour sector in perfilElegido.sectoresActivos)
        {
                Debug.Log($"Sector en perfil: {sector?.gameObject.name}, tipo: {sector?.GetType().Name}");

                if (sector is StandGenerator sg)
                {
                    var ovrd = sg.overridesNumFilas.Find(o => o.variante == varianteAActivar);
                    if (ovrd.variante == varianteAActivar)
                    {
                        int numFilasOriginal = sg.numFilas;
                        var rangosOriginal = sg.rangosDeAlzada;

                        sg.numFilas = ovrd.numFilas;
                        if (ovrd.noConsiderarRangosAlzada) sg.rangosDeAlzada = null;


                        sg.GenerarSector();

                        sg.numFilas = numFilasOriginal;
                        sg.rangosDeAlzada = rangosOriginal;
                    }
                    else
                        sg.GenerarSector();
                }

                else if (sector is SeatedStandGenerator ssg)
                {
                    // Aplicar override si existe para esta variante
                    var ovrd = ssg.overridesNumFilas.Find(o => o.variante == varianteAActivar);
                    if (ovrd.variante == varianteAActivar)
                    {
                        int numFilasOriginal = ssg.numFilas;
                        ssg.numFilas = ovrd.numFilas;
                        ssg.GenerarSector();
                        ssg.numFilas = numFilasOriginal; // restaurar valor original
                    }
                    else
                        ssg.GenerarSector();

                }
                else if (sector is UpperCurveStandWithWalkpathScript uc)
                {
                    var ovrd = uc.overridesParametros.Find(o => o.variante == varianteAActivar);
                    if (ovrd.variante == varianteAActivar)
                    {
                        float radioOriginal = uc.radioInferior;
                        int filasMaxOriginal = uc.filasMaximas;
                        int filasMinOriginal = uc.filasMinimas;

                        uc.radioInferior = ovrd.radioInferior;
                        uc.filasMaximas = ovrd.filasMaximas;
                        uc.filasMinimas = ovrd.filasMinimas;

                        uc.GenerarCodo();

                        uc.radioInferior = radioOriginal;
                        uc.filasMaximas = filasMaxOriginal;
                        uc.filasMinimas = filasMinOriginal;
                    }
                    else
                        uc.GenerarCodo();
                }
                else if (sector is PalcosBuilderScript pb) pb.GenerarPalcos();

                else if (sector is FrenteVidriadoGenerator fvg)
                    fvg.GenerarFrenteVidriado();

                else if (sector is SportsFieldsGenerator sfg)
                    sfg.GenerarCanchas();

                else if (sector is TubularSupportGenerator tsg)
                    tsg.GenerarSoporte();

                else if (sector is SharedComponentsController sc) sc.GenerarComponentesCompartidos();

                else if (sector is ShopsLineGenerator slg) slg.GenerarComercios();

                else if (sector is CarpaGenerator cg)
                    cg.GenerarCarpa();

            }
    }

    // 2. Juntamos una lista maestra de TODOS los controladores que existen en tu estadio
    HashSet<MonoBehaviour> todosLosSectoresDelEstadio = ObtenerTodosLosSectores();


        // 3. Prendemos o apagamos cada objeto de la escena según corresponda
        //SharedComponentsController compartidos = Object.FindFirstObjectByType<SharedComponentsController>();


        SharedComponentsController[] compartidos =
    Object.FindObjectsByType<SharedComponentsController>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (MonoBehaviour sector in todosLosSectoresDelEstadio)
    {
        if (sector == null) continue;

            //if (compartidos != null && compartidos.componentesCompartidos.Contains(sector)) continue;

            bool esCompartido = false;
            foreach (SharedComponentsController c in compartidos)
                if (c != null && c.componentesCompartidos.Contains(sector)) { esCompartido = true; break; }

            if (esCompartido) continue;


            if (sector.GetComponent<ExcluidoDelConfigurador>() != null) continue;


            bool debeActivarse = perfilElegido.sectoresActivos.Contains(sector)
    || perfilElegido.sectoresActivos.Exists(s => s != null && s.gameObject == sector.gameObject);

            Debug.Log($"[Punto3] {sector.gameObject.name} ({sector.GetType().Name}) -> {debeActivarse}");

            SetearEstadoSector(sector, debeActivarse);
    }

    // Recalcular la capacidad global automáticamente
    
        ContadorDeCapacidad contador =
    Object.FindFirstObjectByType<ContadorDeCapacidad>(FindObjectsInactive.Include);



        if (contador != null) 
        {  
            contador.CalcularCapacidad();

            DatosVariante datos = new DatosVariante
            {
                variante = varianteAActivar,
                nombre = varianteAActivar.ToString(),
                capacidadTotal = contador.capacidadTotal,
                capacidadPopulares = contador.capacidadPopulares,
                capacidadPlateas = contador.capacidadPlateas,
                capacidadPalcos = contador.capacidadPalcos
            };

            int idx = variantesConsultadas.FindIndex(v => v.nombre == datos.nombre);
            if (idx >= 0) variantesConsultadas[idx] = datos;
            else variantesConsultadas.Add(datos);

            Debug.Log($"Variante guardada: {datos.nombre}, Total: {datos.capacidadTotal}, Populares: {datos.capacidadPopulares}, Plateas: {datos.capacidadPlateas}, Palcos: {datos.capacidadPalcos}");
        }

        RecolectarAnclajesTecho(perfilElegido);

        if (controladorTecho != null) controladorTecho.ConstruirGeometria();

        Debug.Log($"[EstadioConfigurator] Se aplicó la variante '{varianteAActivar}'. Se encendieron {perfilElegido.sectoresActivos.Count} controladores.");
}

    private HashSet<MonoBehaviour> ObtenerTodosLosSectores()
    {
        HashSet<MonoBehaviour> listaMaestra = new HashSet<MonoBehaviour>();

        // Buscar todos los controllers en la escena directamente
        foreach (var s in Object.FindObjectsByType<StandGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<SeatedStandGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<UpperCurveStandWithWalkpathScript>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<PalcosBuilderScript>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<SharedComponentsController>(FindObjectsSortMode.None))
            listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<FrenteVidriadoGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<SportsFieldsGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<TubularSupportGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<ObjetoDeVariante>(FindObjectsInactive.Include, FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<ShopsLineGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        foreach (var s in Object.FindObjectsByType<CarpaGenerator>(FindObjectsSortMode.None)) listaMaestra.Add(s);
        return listaMaestra;
    }

    private void SetearEstadoSector(MonoBehaviour controller, bool activar)
    {
        if (controller is ObjetoDeVariante)
        {
            controller.gameObject.SetActive(activar);
            return;
        }

        foreach (Transform hijo in controller.transform)
        {
            if (hijo.CompareTag("SectorEstadio"))
            {
                if (activar)
                    hijo.gameObject.SetActive(true);
                else
                {
                    if (Application.isPlaying)
                        Destroy(hijo.gameObject);
                    else
                        DestroyImmediate(hijo.gameObject);
                }
            }
        }

        if (controller is SharedComponentsController sc)
        {
            foreach (MonoBehaviour componente in sc.componentesCompartidos)
            {
                if (componente == null) continue;
                foreach (Transform hijo in componente.transform)
                {
                    if (hijo.CompareTag("SectorEstadio"))
                    {
                        if (activar)
                            hijo.gameObject.SetActive(true);
                        else
                            DestroyImmediate(hijo.gameObject);
                    }
                }
            }
        }
    }


    void Start()
    {

        //Comentar todos los Start() de los generadores antes de usar esto
        //StartCoroutine(GenerarYConfigurar());
    }

    public System.Collections.IEnumerator GenerarYConfigurar()
    {
        UIEstadioController ui = Object.FindFirstObjectByType<UIEstadioController>();
        if (ui != null) ui.MostrarCarga();

        // Buscar perfil nuevo
        PerfilEstadio perfilNuevo = default;
        bool encontrado = false;
        foreach (PerfilEstadio perfil in perfilesDeEstadio)
        {
            if (perfil.nombreVariante == varianteAActivar)
            {
                perfilNuevo = perfil;
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Debug.LogError($"No encontre perfil para: {varianteAActivar}");
            yield break;
        }

        if (varianteAnterior == null)
        {
            // Primera vez: generar todo
            foreach (MonoBehaviour sector in perfilNuevo.sectoresActivos)
            {
                GenerarSector(sector);
                yield return null;
            }
        }
        else
        {
            // Comparar con variante anterior
            // Desactivar/destruir los que estaban y ya no estan
            foreach (MonoBehaviour sectorEnPerfilAnterior in perfilAnterior.sectoresActivos)
            {
                if (sectorEnPerfilAnterior == null)
                {
                    Debug.LogWarning("[Configurador] Entrada nula en sectoresActivos de la variante anterior");
                    continue;
                }

                if (!perfilNuevo.sectoresActivos.Contains(sectorEnPerfilAnterior))
                {
                    // Destruir contenedor
                    foreach (Transform hijo in sectorEnPerfilAnterior.transform)
                    {
                        if (hijo.CompareTag("SectorEstadio")) 
                        {
                            Debug.Log($"Destruyendo contenedor de {sectorEnPerfilAnterior.gameObject.name}");
                            Destroy(hijo.gameObject);
                        }
                            
                    }

                    yield return null; // esperar que se destruyan
                }

                else
                {
                    bool tieneOverride = TieneOverrideEnVariante(sectorEnPerfilAnterior, varianteAnterior);

                    if (tieneOverride)
                    {
                        // Si tiene override, destruirlo primero

                        foreach (Transform hijo in sectorEnPerfilAnterior.transform)
                        {
                            if (hijo.CompareTag("SectorEstadio"))
                                Destroy(hijo.gameObject);
                        }
                        yield return null;

                        GenerarSector(sectorEnPerfilAnterior);

                        yield return null;
                    }
                }
            }
            // Generar los sectores específicos de esta variante
            foreach (MonoBehaviour sectorEnPerfilNuevo in perfilNuevo.sectoresActivos)
            {
                if (sectorEnPerfilNuevo == null)
                {
                    Debug.LogWarning("[Configurador] Entrada nula en sectoresActivos de la variante nueva");
                    continue;
                }

                if (perfilAnterior.sectoresActivos.Contains(sectorEnPerfilNuevo))
                {
                    bool tieneOverrideAnterior = TieneOverrideEnVariante(sectorEnPerfilNuevo, varianteAnterior);
                    bool tieneOverrideNuevo = TieneOverrideEnVariante(sectorEnPerfilNuevo, varianteAActivar);

                    if (tieneOverrideAnterior || tieneOverrideNuevo)
                    {
                        GenerarSector(sectorEnPerfilNuevo);
                        yield return null;
                    }
                }
                else
                {
                    GenerarSector(sectorEnPerfilNuevo);
                    yield return null;
                }
            }

        }
        // Guardar variante actual como anterior
        varianteAnterior = varianteAActivar;
        perfilAnterior = perfilNuevo;

        PisoOperativoController piso = Object.FindFirstObjectByType<PisoOperativoController>();
        if (piso != null) piso.CambiarTipo(perfilNuevo.pisoOperativo);


        GeneradorTorresTechoBidegain torres =
     Object.FindFirstObjectByType<GeneradorTorresTechoBidegain>(FindObjectsInactive.Include);
        if (torres != null)
        {
            bool hayTechoActual = perfilNuevo.sectoresActivos.Contains(torres);

            foreach (GameObject go in torres.objetosLigados)
                if (go != null) go.SetActive(hayTechoActual);
        }


        AplicarConfiguracionEstadio();

        if (ui != null) ui.MostrarStats(NombresVariantes.ObtenerNombre(varianteAActivar));
    }
    

    private void GenerarSector(MonoBehaviour sector)
    {
        Debug.Log($"GenerarSector llamado para: {sector?.gameObject.name}, tipo: {sector?.GetType().Name}");

        if (sector is StandGenerator sg)
        {
            var ovrd = sg.overridesNumFilas.Find(o => o.variante == varianteAActivar);
            if (ovrd.variante == varianteAActivar)
            {
                int original = sg.numFilas;
                var rangosOriginal = sg.rangosDeAlzada;

                sg.numFilas = ovrd.numFilas;
                if (ovrd.noConsiderarRangosAlzada) sg.rangosDeAlzada = null;

                sg.GenerarSector();

                sg.numFilas = original;
                sg.rangosDeAlzada = rangosOriginal;
            }
            else sg.GenerarSector();
        }
        else if (sector is SeatedStandGenerator ssg)
        {
            var ovrd = ssg.overridesNumFilas.Find(o => o.variante == varianteAActivar);
            if (ovrd.variante == varianteAActivar)
            {
                int original = ssg.numFilas;
                ssg.numFilas = ovrd.numFilas;
                ssg.GenerarSector();
                ssg.numFilas = original;
            }
            else ssg.GenerarSector();
        }
        else if (sector is UpperCurveStandWithWalkpathScript uc)
        {
            var ovrd = uc.overridesParametros.Find(o => o.variante == varianteAActivar);
            if (ovrd.variante == varianteAActivar)
            {
                float radioOriginal = uc.radioInferior;
                int filasMaxOriginal = uc.filasMaximas;
                int filasMinOriginal = uc.filasMinimas;
                uc.radioInferior = ovrd.radioInferior;
                uc.filasMaximas = ovrd.filasMaximas;
                uc.filasMinimas = ovrd.filasMinimas;
                uc.GenerarCodo();
                uc.radioInferior = radioOriginal;
                uc.filasMaximas = filasMaxOriginal;
                uc.filasMinimas = filasMinOriginal;
            }
            else uc.GenerarCodo();
        }
        else if (sector is PalcosBuilderScript pb) pb.GenerarPalcos();

        else if (sector is SportsFieldsGenerator sfg)
            sfg.GenerarCanchas();

        else if (sector is TubularSupportGenerator tsg)
            tsg.GenerarSoporte();


        else if (sector is SharedComponentsController sc) sc.GenerarComponentesCompartidos();

        else if (sector is GeneradorTorresTechoBidegain torres)
        {
            torres.GenerarTorres();
        }

        else if (sector is ShopsLineGenerator slg) slg.GenerarComercios();

        else if (sector is CarpaGenerator cg) cg.GenerarCarpa();

    }

    [ContextMenu("Limpiar Escena")]
    public void LimpiarEscena()
    {
        HashSet<MonoBehaviour> todos = ObtenerTodosLosSectores();
        foreach (MonoBehaviour sector in todos)
        {
            foreach (Transform hijo in sector.transform)
            {
                if (hijo.CompareTag("SectorEstadio"))
                    DestroyImmediate(hijo.gameObject);
            }

            if (sector is SharedComponentsController sc)
            {
                foreach (MonoBehaviour componente in sc.componentesCompartidos)
                {
                    if (componente == null) continue;
                    foreach (Transform hijo in componente.transform)
                    {
                        if (hijo.CompareTag("SectorEstadio"))
                            DestroyImmediate(hijo.gameObject);
                    }
                }
            }
        }
        
        Debug.Log("[EstadioConfigurator] Escena limpiada.");
    }

    private bool TieneOverrideEnVariante(MonoBehaviour sector, TipoConfiguracion? variante)
    {
        if(variante == null) return false;

        if (sector is StandGenerator sg)
            return sg.overridesNumFilas.Exists(o => o.variante == variante);
        if (sector is SeatedStandGenerator ssg)
            return ssg.overridesNumFilas.Exists(o => o.variante == variante);
        if (sector is UpperCurveStandWithWalkpathScript uc)
            return uc.overridesParametros.Exists(o => o.variante == variante);
        return false;
    }


    /// <summary>
    /// Recolecta las cabezas de tensor de todos los sectores activos que sostienen el
    /// techo. Se llama despues de generar todos los sectores; es seguro porque las
    /// cabezas estan cacheadas desde la generacion y no dependen del estado actual de
    /// los parametros ni de los transforms, que a esta altura ya fueron batcheados.
    /// </summary>
   
    public void RecolectarAnclajesTecho(PerfilEstadio perfil)
    {
        registroTecho.Limpiar();
        registroCoronamientos.Limpiar();

        geometriaSoporteXNegativo = default;
        geometriaSoporteXPositivo = default;

        Matrix4x4 mundoALocal = MatrizTecho;
        int anclajes = 0;
        int coronamiento = 0;

        foreach (MonoBehaviour sector in perfil.sectoresActivos)
        {
            if (!(sector is IProveedorAnclajesTecho proveedor)) continue;

            Transform t = proveedor.TransformSector;

            // Anclajes: solo los sectores que sostienen el techo.
            if (proveedor.PublicaAnclajesTecho)
            {
                IReadOnlyList<Vector3> cabezas = proveedor.CabezasTensoresLocales;
                for (int i = 0; cabezas != null && i < cabezas.Count; i++)
                {
                    Vector3 local = mundoALocal.MultiplyPoint3x4(t.TransformPoint(cabezas[i]));
                    Vector3 eje = mundoALocal.MultiplyVector(t.TransformVector(Vector3.up));

                    registroTecho.Publicar(local, eje, proveedor.IdParaTecho, i);
                    anclajes++;
                }

                GeometriaSoporte geo = proveedor.GeometriaDelSoporte;
                if (geo.EsValida && cabezas.Count > 0)
                {
                    Vector3 muestra = mundoALocal.MultiplyPoint3x4(t.TransformPoint(cabezas[0]));
                    if (muestra.x > 0f) geometriaSoporteXPositivo = geo;
                    else geometriaSoporteXNegativo = geo;
                }

            }

            // Coronamiento: TODOS los sectores, sostengan o no el techo.
            IReadOnlyList<Vector3> borde = proveedor.CoronamientoLocal;
            for (int i = 0; borde != null && i < borde.Count; i++)
            {
                Vector3 local = mundoALocal.MultiplyPoint3x4(t.TransformPoint(borde[i]));
                registroCoronamientos.Publicar(local, proveedor.IdParaTecho);
                coronamiento++;
            }
        }

        Debug.Log($"[Techo] {anclajes} anclajes y {coronamiento} puntos de coronamiento " +
                  $"recolectados de {perfil.sectoresActivos.Count} sectores.");
    }

    void AplicarRecortePredio(PerfilEstadio perfil)
    {
        ResolverOverlayPredio();

        Debug.Log($"[Recorte] overlay={(overlayPredio != null ? overlayPredio.name : "NULL")} | " +
              $"poligonoPerfil={(perfil.poligonoRecorte != null ? perfil.poligonoRecorte.name : "NULL")} | " +
              $"polygonsAntes={(overlayPredio != null && overlayPredio.polygons != null ? overlayPredio.polygons.Count : -1)}");

        if (overlayPredio == null) return;

        CesiumCartographicPolygon elegido = perfil.poligonoRecorte != null
            ? perfil.poligonoRecorte
            : poligonoEstadio;

        overlayPredio.polygons.Clear();
        overlayPredio.polygons.Add(elegido);
        overlayPredio.Refresh();
    }

    void ResolverOverlayPredio()
    {
        if (overlayPredio != null || tilesGoogle == null) return;

        foreach (CesiumPolygonRasterOverlay o in tilesGoogle.GetComponents<CesiumPolygonRasterOverlay>())
            if (o.polygons != null && o.polygons.Contains(poligonoEstadio))
            {
                overlayPredio = o;
                return;
            }
    }

}



