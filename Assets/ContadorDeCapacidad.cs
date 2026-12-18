using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class ContadorDeCapacidad : MonoBehaviour
{
    [Header("Configuración de Aforo (Populares/Codos Inf)")]
    [Tooltip("Espectadores por metro lineal en sectores sin asientos físicos")]
    public float personasPorMetroLineal = 2.0f; // 1 persona cada 0.50m = 2 por metro

    [Header("Referencias de Prefabs para Conteo")]
    public GameObject prefabAsientoPlatea;
    public GameObject prefabPalco;

    [Header("Deteccion de asientos")]
    public List<string> nombresPrefabsAsiento = new List<string>()
    { "AsientoPlatea", "AsientoBidegain", "AsientoCodoSurPopular" };

    [Header("Filtros de Contenedores")]
    public string tagContenedores = "SectorEstadio";

    [Header("Anchos de pieza por sector")]
    public float anchoPiezaCabecera = 1.0f;

    [Header("Correccion por paraavalanchas")]
    [Tooltip("Espectadores que se descuentan por cada paraavalanchas instanciado")]
    public int espectadoresPorParaavalancha = 4;

    [HideInInspector] public int totalParaavalanchas = 0;
    [HideInInspector] public int descuentoParaavalanchas = 0;


    public PisoOperativoController pisoOperativo;
    //public PisoDeEventoController pisoDeEvento;
    public List<PisoDeEventoController> pisosDeEvento = new List<PisoDeEventoController>();
    [HideInInspector] public int capacidadPisoEventos = 0;
    [HideInInspector] public float areaPisoEventos = 0f;
    [HideInInspector] public float densidadPisoEventos = 0f;

    [HideInInspector] public int capacidadTotal;
    [HideInInspector] public int capacidadPopulares;
    [HideInInspector] public int capacidadPlateas;
    [HideInInspector] public int capacidadPalcos;

    [System.Serializable]
    public class DetalleSubsector
    {
        public string sector;
        public string subsector;
        public int orden;
        public int capacidad;
    }


    private Dictionary<ElementoDeServicio.Categoria, int> serviciosContados =
    new Dictionary<ElementoDeServicio.Categoria, int>();

    static readonly ElementoDeServicio.Categoria[] ordenReporte =
{
    ElementoDeServicio.Categoria.BanoQuimico,
    ElementoDeServicio.Categoria.FoodTruck,
    ElementoDeServicio.Categoria.PuestoMerchandising
};


    [HideInInspector] public List<DetalleSubsector> detallePorSubsector = new List<DetalleSubsector>();



    [ContextMenu("Calcular Capacidad Total")]
    public void CalcularCapacidad()
    {
        ContarServicios();

        capacidadPisoEventos = 0;
        areaPisoEventos = 0f;
        totalParaavalanchas = 0;
        densidadPisoEventos = 0f;

        HashSet<MonoBehaviour> generadoresYaContados = new HashSet<MonoBehaviour>();

        // 1. Buscamos todos los contenedores generados por tus scripts
        GameObject[] contenedores = GameObject.FindGameObjectsWithTag(tagContenedores);

        int aforoAsientos = 0;
        int aforoPorMetros = 0;
        int totalPalcos = 0;
        float metrosLinealesTotales = 0f;

       
        UnityEngine.Debug.Log($"Buscando con tag: {tagContenedores}. Encontrados: {contenedores.Length}");

        
        detallePorSubsector.Clear();

        foreach (GameObject contenedor in contenedores)
        {
            if (contenedor.GetComponent<NoContarCapacidad>() != null) continue;

            int aporteContenedor = 0;

            int asientosEncontrados = ContarHijosPorNombre(contenedor, "Asiento");

            if (asientosEncontrados > 0)
            {
                aforoAsientos += asientosEncontrados;
                aporteContenedor += asientosEncontrados;
            }
            
            else
            {
                float metrosDeEsteContenedor = 0f;

                UpperCurveStandWithWalkpathScript generador =
                    contenedor.transform.parent?.GetComponent<UpperCurveStandWithWalkpathScript>();

                if (generador != null)
                {
                    metrosDeEsteContenedor = generadoresYaContados.Add(generador)
                        ? generador.metrosLinealesCalculados : 0f;
                }
                else
                {
                    SeatedStandGenerator plateaRecta =
                        contenedor.transform.parent?.GetComponent<SeatedStandGenerator>();

                    if (plateaRecta != null)
                        metrosDeEsteContenedor = generadoresYaContados.Add(plateaRecta)
                            ? plateaRecta.metrosLinealesCalculados : 0f;
                    else
                        metrosDeEsteContenedor = CalcularMetrosLineales(contenedor);
                }

                if (metrosDeEsteContenedor > 0)
                {
                    int personas = Mathf.FloorToInt(metrosDeEsteContenedor * personasPorMetroLineal);
                    metrosLinealesTotales += metrosDeEsteContenedor;
                    aforoPorMetros += personas;
                    aporteContenedor += personas;
                }
            }



            int palcosAqui = ContarHijosPorNombre(contenedor, "Palco");
            totalPalcos += palcosAqui;
            aporteContenedor += palcosAqui * 8;

            int paraAqui = ContarHijosPorNombre(contenedor, "Paraavalanchas");
            totalParaavalanchas += paraAqui;
            aporteContenedor -= paraAqui * espectadoresPorParaavalancha;

            IdentidadSector identidad = contenedor.transform.parent?.GetComponent<IdentidadSector>();

            if (identidad != null && !string.IsNullOrEmpty(identidad.sector))
            {
                detallePorSubsector.Add(new DetalleSubsector
                {
                    sector = identidad.sector,
                    subsector = identidad.subsector,
                    orden = identidad.orden,
                    capacidad = aporteContenedor
                });
            }
        }

        descuentoParaavalanchas = totalParaavalanchas * espectadoresPorParaavalancha;

        // Asumimos una capacidad promedio por Palco (puedes ajustar este número)
        int aforoPalcos = totalPalcos * 8;


        capacidadPisoEventos = 0;
        if (pisoOperativo != null)
        {
            pisoOperativo.CalcularCapacidadPiso();
            capacidadPisoEventos = pisoOperativo.SumaCapacidad ? pisoOperativo.capacidadPisoOperativo : 0;
            areaPisoEventos = pisoOperativo.areaPisoOperativo;
            densidadPisoEventos = pisoOperativo.espectadoresPorM2;
        }
       
        else
        {
            foreach (PisoDeEventoController p in pisosDeEvento)
            {
                if (p == null || !p.gameObject.activeInHierarchy || !p.sumaCapacidad) continue;

                p.CalcularCapacidad();
                capacidadPisoEventos += p.capacidadCalculada;
                areaPisoEventos += p.areaCalculada;
                densidadPisoEventos = p.espectadoresPorM2;
            }
        }


        foreach (GameObject contenedor in contenedores)
        {
            UnityEngine.Debug.Log($"Contenedor: {contenedor.name}, activo: {contenedor.activeSelf}, activoEnJerarquia: {contenedor.activeInHierarchy}");
        }


        ImprimirReporteDeCapacidades(aforoPorMetros, aforoAsientos, totalPalcos, aforoPalcos, metrosLinealesTotales);

        UnityEngine.Debug.Log(ArmarTextoDetalle());

    }


    private float CalcularMetrosLineales(GameObject padre)
    {
        float metros = 0;

        Transform[] todosLosHijos = padre.GetComponentsInChildren<Transform>(false);

        foreach (Transform hijo in todosLosHijos)
        {
            if (hijo.name == "Escalon_Cabecera")
                metros += anchoPiezaCabecera;
        }
        return metros;
    }

   
    private int ContarHijosPorNombre(GameObject padre, string fragmentoNombre)
    {
        int cuenta = 0;
        Transform[] todosLosHijos = padre.GetComponentsInChildren<Transform>(false);

        foreach (Transform hijo in todosLosHijos)
        {
            if (fragmentoNombre == "Asiento")
            {
                foreach (string nombre in nombresPrefabsAsiento)
                {
                    if (hijo.name.StartsWith(nombre))
                    {
                        cuenta++;
                        break;
                    }
                }
            }
            else
            {
                if (hijo.name.Contains(fragmentoNombre)) cuenta++;
            }
        }

        return cuenta;
    }
    
    private void ImprimirReporteDeCapacidades(int aforoMetros, int aforoAsientos, int palcos, int aforoPalcos, float metros)
    {
        string servicios = TextoServicios();
        if (!string.IsNullOrEmpty(servicios))
            UnityEngine.Debug.Log("--- Servicios ---\n" + servicios);

        int granTotal = aforoMetros + aforoAsientos + aforoPalcos + capacidadPisoEventos -descuentoParaavalanchas;

        capacidadPopulares = aforoMetros - descuentoParaavalanchas;
        capacidadPlateas = aforoAsientos;
        capacidadPalcos = aforoPalcos;
        capacidadTotal = granTotal;

        UnityEngine.Debug.Log($"<color=cyan><b>--- REPORTE TÉCNICO DE AFORO ---</b></color>");
        UnityEngine.Debug.Log($"<b>Sectores Populares Bruto:</b> {aforoMetros} personas ({metros:F1} metros lineales)");

        if (totalParaavalanchas > 0)
            UnityEngine.Debug.Log($"<b>Descuento Paraavalanchas:</b> {totalParaavalanchas} unidades (-{descuentoParaavalanchas} personas)");

        UnityEngine.Debug.Log($"<b>Sectores Populares Neto:</b> {capacidadPopulares} personas ({metros:F1} metros lineales)");

        UnityEngine.Debug.Log($"<b>Sectores Plateas:</b> {aforoAsientos} asientos físicos");
        UnityEngine.Debug.Log($"<b>Palcos:</b> {palcos} unidades (Est. {aforoPalcos} personas)");

       
        if (capacidadPisoEventos > 0)
            UnityEngine.Debug.Log($"<b>Piso de evento:</b> {capacidadPisoEventos} personas ({areaPisoEventos:F1} m²) a {densidadPisoEventos} pers/m²");


        UnityEngine.Debug.Log($"<color=yellow><b>CAPACIDAD TOTAL FINAL: {granTotal} espectadores</b></color>");
        UnityEngine.Debug.Log($"-------------------------------------------");
    }
    

    public string ArmarTextoDetalle()
    {
        var porSector = new Dictionary<string, List<DetalleSubsector>>();

        foreach (DetalleSubsector d in detallePorSubsector)
        {
            if (!porSector.ContainsKey(d.sector))
                porSector[d.sector] = new List<DetalleSubsector>();
            porSector[d.sector].Add(d);
        }

        var sb = new System.Text.StringBuilder();

        foreach (var par in porSector)
        {
            int totalSector = 0;
            foreach (DetalleSubsector d in par.Value) totalSector += d.capacidad;

            sb.AppendLine($"<b>{par.Key}: {totalSector:N0} espectadores</b>");

            par.Value.Sort((a, b) => a.orden.CompareTo(b.orden));

            foreach (DetalleSubsector d in par.Value)
                sb.AppendLine($"    {d.subsector}: {d.capacidad:N0}");

            sb.AppendLine();
        }
       
        if (capacidadPisoEventos > 0)
        {
            sb.AppendLine($"<b>Piso de evento: {capacidadPisoEventos:N0} espectadores</b>");
            sb.AppendLine($"    {areaPisoEventos:F0} m² a {densidadPisoEventos} personas por m²");
            sb.AppendLine();
        }

        sb.AppendLine($"<b>TOTAL: {capacidadTotal:N0} espectadores</b>");

        string servicios = TextoServicios();
        if (!string.IsNullOrEmpty(servicios))
        {
            sb.AppendLine();
            sb.AppendLine("SERVICIOS");
            sb.Append(servicios);
        }


        return sb.ToString();
    }

    void ContarServicios()
    {
        serviciosContados.Clear();

        ShopsLineGenerator[] tiras = Object.FindObjectsByType<ShopsLineGenerator>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (ShopsLineGenerator t in tiras)
        {
            if (t == null || !t.gameObject.activeInHierarchy) continue;
            t.AcumularServicios(serviciosContados);
        }
    }


    string TextoServicios()
    {
        if (serviciosContados.Count == 0) return "";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (ElementoDeServicio.Categoria c in ordenReporte)
        {
            int n;
            if (!serviciosContados.TryGetValue(c, out n) || n == 0) continue;

            sb.Append(NombreCategoria(c) + ": " + n);

            if (capacidadTotal > 0)
                sb.Append("  (1 cada " + Mathf.RoundToInt((float)capacidadTotal / n) + " personas)");

            sb.AppendLine();
        }

        return sb.ToString();
    }


    string NombreCategoria(ElementoDeServicio.Categoria c)
    {
        switch (c)
        {
            case ElementoDeServicio.Categoria.BanoQuimico: return "Baños químicos";
            case ElementoDeServicio.Categoria.FoodTruck: return "Food trucks";
            case ElementoDeServicio.Categoria.PuestoMerchandising: return "Puestos de merchandising";
            default: return "Otros servicios";
        }
    }

}