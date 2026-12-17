using System.Collections.Generic;

public static class NombresVariantes
{
    public static Dictionary<EstadioConfigurator.TipoConfiguracion, string> Nombres =
        new Dictionary<EstadioConfigurator.TipoConfiguracion, string>()
    {
        { EstadioConfigurator.TipoConfiguracion.IDOMOriginal, "IDOM Original" },

        { EstadioConfigurator.TipoConfiguracion.OficinaUrbana, "Oficina Urbana - 2023" },
        { EstadioConfigurator.TipoConfiguracion.Preinauguracion, "Preinauguración" },
        { EstadioConfigurator.TipoConfiguracion.EstadioPopularesSoloCabecerasYCodosInferiores, "Populares Solo Cabeceras y Codos Inferiores" },
        { EstadioConfigurator.TipoConfiguracion.EstadioPopularesEn2CodosSuperiores, "Populares Cabeceras y 2 Codos Superiores" },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralBaja, "Popular Lateral Baja" },
        { EstadioConfigurator.TipoConfiguracion.EstadioTodosLosCodosPopulares, "Todos los Codos Populares" },
        { EstadioConfigurator.TipoConfiguracion.EstadioConPopularLateralAlta, "Popular Lateral Alta" },
        { EstadioConfigurator.TipoConfiguracion.PopularesAbajoPlateasArriba, "Populares Abajo, Plateas Arriba" },
        { EstadioConfigurator.TipoConfiguracion.PlateasYCodosMarmolAmpliados, "Plateas y codos ampliados sector José Mármol" },
        { EstadioConfigurator.TipoConfiguracion.CabecerasProlongadas, "Cabeceras Prolongadas" },
        { EstadioConfigurator.TipoConfiguracion.MaximaCapacidad, "Máxima Capacidad" },
        { EstadioConfigurator.TipoConfiguracion.Asimetrico, "Asimétrico" },

        { EstadioConfigurator.TipoConfiguracion.Sugerida, "Sugerida" },
        { EstadioConfigurator.TipoConfiguracion.SugeridaAmpliada, "Sugerida Ampliada" },        
        { EstadioConfigurator.TipoConfiguracion.Recitales, "Recitales" },
        { EstadioConfigurator.TipoConfiguracion.AmpliacionFinal, "Ampliación final" },
        { EstadioConfigurator.TipoConfiguracion.TooMuch, "No será demasiado?" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Actual, "Estadio Pedro Bidegain actual" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado, "Estadio Pedro Bidegain terminado" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena, "Pedro Bidegain Arena" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Arena_Corto, "Pedro Bidegain Arena, version corta" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Terminado_Plus, "El Bidegain terminado, pero haciendo popular las plateas del codo sur de la popular local" },

            { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Populares, "El Bidegain cerrado con populares en los intersticios" },

        { EstadioConfigurator.TipoConfiguracion.Bidegain_Cerrado_Plateas, "El Bidegain cerrado con plateas en los intersticios" },
        { EstadioConfigurator.TipoConfiguracion.Bidegain_Ampliado, "El Bidegain terminado y con 20 filas más" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoMasEventosTransitorio, "Polideportivo más eventos, transitorio" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecital, "Polideportivo transitorio preparado para recital" },

        { EstadioConfigurator.TipoConfiguracion.PolideportivoTransitorioPreparadoParaRecitalCorto, "Polideportivo transitorio para recital version reducida" }

    };

    public static string ObtenerNombre(EstadioConfigurator.TipoConfiguracion variante)
    {
        if (Nombres.TryGetValue(variante, out string nombre))
            return nombre;
        return variante.ToString();
    }
}
