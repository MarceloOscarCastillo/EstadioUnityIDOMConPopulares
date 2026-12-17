using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MenuSeleccionController : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject canvasMenu;
    public Transform panelCards;
    public GameObject panelTooltip;
    public TextMeshProUGUI textTooltip;

    [Header("Prefabs")]
    public GameObject prefabCard;

    [Header("Referencias Sistema")]
    public EstadioConfigurator configurator;
    public UIEstadioController uiEstadio;

    [Header("Referencias Recaudaciones")]
    public Button buttonRecaudaciones;
    public RecaudacionesController recaudacionesController;

    // Diccionario de nombres cortos
    private Dictionary<EstadioConfigurator.TipoConfiguracion, string> nombresCortos =
        new Dictionary<EstadioConfigurator.TipoConfiguracion, string>()
    {
        { EstadioConfigurator.TipoConfiguracion.IDOMOriginal, "IDOM Original" },

        { EstadioConfigurator.TipoConfiguracion.OficinaUrbana, "Oficina Urbana - 2023" },
            { EstadioConfigurator.TipoConfiguracion.Preinauguracion, "Preinauguración" },{ EstadioConfigurator.TipoConfiguracion.EstadioPopularesSoloCabecerasYCodosInferiores, "Populares Solo Cabeceras" },
        { EstadioConfigurator.TipoConfiguracion.EstadioPopularesEn2CodosSuperiores, "Populares Cabeceras y 2 Codos Sup." },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralBaja, "Popular Lateral Baja" },
        { EstadioConfigurator.TipoConfiguracion.EstadioTodosLosCodosPopulares, "Todos los Codos Populares" },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralAlta, "Popular Lateral Alta" },
        { EstadioConfigurator.TipoConfiguracion.PopularesAbajoPlateasArriba, "Populares Abajo, Plateas Arriba" },
        { EstadioConfigurator.TipoConfiguracion.PlateasYCodosMarmolAmpliados, "Plateas y codos ampliados sector José Mármol" },
        { EstadioConfigurator.TipoConfiguracion.CabecerasProlongadas, "Cabeceras Prolongadas" },
        { EstadioConfigurator.TipoConfiguracion.MaximaCapacidad, "Máxima Capacidad" },
        { EstadioConfigurator.TipoConfiguracion.Asimetrico, "Cabeceras asimetricas" },
         { EstadioConfigurator.TipoConfiguracion.Recitales, "Recitales" },
        { EstadioConfigurator.TipoConfiguracion.Sugerida, "Sugerida" },
        { EstadioConfigurator.TipoConfiguracion.SugeridaAmpliada, "SugeridaAmpliada" },
        { EstadioConfigurator.TipoConfiguracion.AmpliacionFinal, "Ampliación Final" },
         { EstadioConfigurator.TipoConfiguracion.TooMuch, "No será demasiado?" },
         { EstadioConfigurator.TipoConfiguracion.Bidegain_Actual, "Estadio Pedro Bidegain Actual" },      { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado, "Estadio Pedro Bidegain terminado" },
         
         { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado_Plus, "Bidegain terminado, con más populares" },
         { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Populares, "Bidegain 100% cerrado con populares" },
         { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Plateas, "Bidegain 100% cerrado con plateas" },

         { EstadioConfigurator.TipoConfiguracion.Bidegain_Ampliado, "Bidegain terminado, con 20 filas más" },

         { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena, "Bidegain Arena" },
         { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena_Corto, "Bidegain Arena, versión corta" },

         { EstadioConfigurator.TipoConfiguracion.PolideportivoMasEventosTransitorio, "Polideportivo más eventos, transitorio" },

         { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecital,
            "Polideportivo transitorio preparado para recital" },

         { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecitalCorto,
            "Polideportivo transitorio preparado para recital, versión reducida" }

    };

    // Diccionario de descripciones (tooltips)
    private Dictionary<EstadioConfigurator.TipoConfiguracion, string> descripciones =
        new Dictionary<EstadioConfigurator.TipoConfiguracion, string>()
    {
        { EstadioConfigurator.TipoConfiguracion.IDOMOriginal,
            "Es la versión original del proyecto IDOM. Es all seater, no hay tribunas sin asientos.\n\nLas cabeceras tienen dos bandejas." },
            { EstadioConfigurator.TipoConfiguracion.OficinaUrbana,
            "Es la versión que el estudio Oficina Urbana presentó en 2023. Sólo tiene populares en 2 codos." },

{ EstadioConfigurator.TipoConfiguracion.Preinauguracion,
            "Esta versión permitiría hacer una preinauguración con una capacidad cercana a las 60.000 personas. No cuenta con los codos superiores" },
{ EstadioConfigurator.TipoConfiguracion.EstadioPopularesSoloCabecerasYCodosInferiores,
            "Esta versión tiene populares sólo en las cabeceras y en los codos inferiores. Los 4 codos superiores son plateas.\n\nTodas las tribunas laterales tienen asientos." },
        { EstadioConfigurator.TipoConfiguracion.EstadioPopularesEn2CodosSuperiores,
            "Esta versión tiene populares en las cabeceras, en los codos inferiores y en 2 de los codos superiores, del lado de la calle Inclán.\n\nTodas las tribunas laterales tienen asientos." },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralBaja,
            "Esta versión tiene populares en las cabeceras, en los codos inferiores y en 2 de los codos superiores, del lado de la calle Inclán.\n\nTodas las tribunas laterales tienen asientos con la excepción de la tribuna baja sobre Mármol." },
        { EstadioConfigurator.TipoConfiguracion.EstadioTodosLosCodosPopulares,
            "En esta versión las cabeceras son populares, así como los codos inferiores y superiores.\n\nTodas las tribunas laterales son plateas con asientos." },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralAlta,
            "En esta versión las cabeceras son populares, así como los codos interiores y superiores.\n\nTodas las tribunas laterales son plateas con asientos con la excepción de la segunda bandeja sobre José Mármol." },
        { EstadioConfigurator.TipoConfiguracion.PopularesAbajoPlateasArriba,
            "Esta versión tiene todo el anillo inferior de populares, mientras que el nivel superior es de plateas" },
        { EstadioConfigurator.TipoConfiguracion.PlateasYCodosMarmolAmpliados,
            "Esta versión tiene una platea de 40 filas en el sector José Mármol, lo que además implica codos más grandes en ese sector"},
        { EstadioConfigurator.TipoConfiguracion.CabecerasProlongadas,
            "En esta versión las populares de las cabeceras se prolongan, ocupando parte de las plateas laterales inferiores." },
        { EstadioConfigurator.TipoConfiguracion.MaximaCapacidad,
            "En esta versión además de prolongarse las cabeceras se agrega una popular lateral alta." },
        { EstadioConfigurator.TipoConfiguracion.Asimetrico,
            "En esta versión una cabecera tiene una bandeja y la otra dos" },
        { EstadioConfigurator.TipoConfiguracion.Recitales,
            "Versión especialmente apta para recitales. La mayoría de las populares están de un lado (que quedaría de espaldas al escenario), de forma de dejar del otro lado las plateas con vista al escenario"},
        { EstadioConfigurator.TipoConfiguracion.Sugerida,
            "Presenta un equilibrio entre capacidad, perfecta visibilidad y variantes para ubicar al público. Es asimétrico, con dos bandejas en una cabecera y una sola en la otra. Tiene muchas plateas bajas y una popular lateral alta." },
        { EstadioConfigurator.TipoConfiguracion.SugeridaAmpliada,
            "Es la ampliación de la variante llamada 'Sugerida'. La tribuna lateral alta tiene 20 escalones más, los codos superiores sobre Mármol son más amplios y tiene una segunda bandeja sobre la popular local" },
        { EstadioConfigurator.TipoConfiguracion.AmpliacionFinal,
            "Es la máxima ampliacíon posible y requiere la compra de propiedades sobre la calle Las Casas. Incluye la ampliación de los codos sobre José Marmol (ambos), del codo en Las Casas y Av. La Plata y de la segunda bandeja sobre Las Casas" },
        { EstadioConfigurator.TipoConfiguracion.TooMuch,
            "Similar a Amplicación Final pero con más populares" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Actual,
            "Estadio Pedro Bidegain, situación actual" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado,
            "Estadio Pedro Bidegain terminado" },
        
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado_Plus,
            "Estadio Pedro Bidegain terminado plus, con más populares" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Populares,
            "Estadio Pedro Bidegain 100% cerrado con populares" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Plateas,
            "Estadio Pedro Bidegain 100% cerrado con plateas" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Ampliado,
            "Estadio Pedro Bidegain terminado, con 20 filas más" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena,
            "Estadio Pedro Bidegain reconvertido a Arena para eventos" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena_Corto,
            "Estadio Pedro Bidegain reconvertido a Arena para eventos. Es una versión corta, donde no se construyen prolongaciones para las plateas" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoMasEventosTransitorio,
            "Instalación transitoria en Boedo, previa a la construcción del estadio. Con inversiones mínimas se construiría un polideportivo utilizable también para eventos musicales, culturales y sociales" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecital, 
            "Polideportivo transitorio preparado para recital. Incluye una popular y una platea en los laterales y un palco frontal hacia el escenario" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecitalCorto,
            "Polideportivo transitorio preparado para recital, versión reducida" }

    };

    void Start()
    {
        panelTooltip.SetActive(false);
        GenerarCards();

        buttonRecaudaciones.onClick.AddListener(OnRecaudacionesClick);
    }

    void GenerarCards()
    {
        foreach (var variante in nombresCortos)
        {
            if (!ExisteEnConfigurador(variante.Key)) continue;

            GameObject cardGO = Instantiate(prefabCard, panelCards);
            TextMeshProUGUI texto = cardGO.GetComponentInChildren<TextMeshProUGUI>();
            texto.text = variante.Value;

            // Capturar variante para el closure
            EstadioConfigurator.TipoConfiguracion varianteCapturada = variante.Key;

            // Click: cargar estadio
            Button boton = cardGO.GetComponent<Button>();
            boton.onClick.AddListener(() => OnCardClick(varianteCapturada));

            // Hover: mostrar tooltip
            var trigger = cardGO.AddComponent<UnityEngine.EventSystems.EventTrigger>();

            var entradaEnter = new UnityEngine.EventSystems.EventTrigger.Entry();
            entradaEnter.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
            entradaEnter.callback.AddListener((e) => MostrarTooltip(varianteCapturada));
            trigger.triggers.Add(entradaEnter);

            var entradaExit = new UnityEngine.EventSystems.EventTrigger.Entry();
            entradaExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
            entradaExit.callback.AddListener((e) => OcultarTooltip());
            trigger.triggers.Add(entradaExit);
        }
    }

    void MostrarTooltip(EstadioConfigurator.TipoConfiguracion variante)
    {
        if (!descripciones.ContainsKey(variante)) return;
        panelTooltip.SetActive(true);
        textTooltip.text = descripciones[variante];
    }

    void OcultarTooltip()
    {
        panelTooltip.SetActive(false);
    }

    void OnCardClick(EstadioConfigurator.TipoConfiguracion variante)
    {
        configurator.varianteAActivar = variante;
        canvasMenu.SetActive(false);
        StartCoroutine(configurator.GenerarYConfigurar());
    }

    void OnRecaudacionesClick()
    {
        Debug.Log($"OnRecaudacionesClick, recaudacionesController={recaudacionesController}");
        canvasMenu.SetActive(false);
        recaudacionesController.MostrarPantalla();
    }

    bool ExisteEnConfigurador(EstadioConfigurator.TipoConfiguracion variante)
    {
        if (configurator == null) return true;

        foreach (EstadioConfigurator.PerfilEstadio p in configurator.perfilesDeEstadio)
            if (p.nombreVariante == variante) return true;

        return false;
    }
}
