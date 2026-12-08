using System;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media;

namespace GoSPanel.Widget
{
    /// <summary>
    /// Paleta del widget, tomada de Scarlett: fondo casi negro, superficies #161818, texto blanco y acento blanco.
    /// Se cambian los colores de los pinceles compartidos de App.xaml, así que todo lo que los usa se repinta solo;
    /// lo que cambia de forma (pestañas, etiqueta del perfil) escucha <see cref="Changed"/>.
    /// </summary>
    internal static class Theme
    {
        public const string Simple = "simple", Contrast = "contrast";

        public static string Current { get; private set; } = Simple;
        public static bool IsContrast => false;   // un solo tema: el de Scarlett

        /// <summary>Texto e iconos sobre el relleno de color (acción principal blanca).</summary>
        public static readonly Color OnAccent = Color.FromArgb(0xFF, 0x10, 0x12, 0x14);

        public static event EventHandler Changed;

        public static void Apply(string name)
        {
            Current = Simple;
            // El fondo es un degradado (PageBrush en App.xaml): no se toca aquí.
            // Superficies de Scarlett: tarjetas #161818, filas resaltadas #2A2E2E y bordes al 6–10 % de blanco.
            Set("PanelBrush", 0x0F, 0xFF, 0xFF, 0xFF);
            Set("Panel2Brush", 0xFF, 0x16, 0x18, 0x18);
            Set("RowFocusBrush", 0xFF, 0x2A, 0x2E, 0x2E);
            Set("Panel3Brush", 0x1F, 0xFF, 0xFF, 0xFF);
            Set("DockBrush", 0xFF, 0x0C, 0x10, 0x10);
            Set("LineBrush", 0x1A, 0xFF, 0xFF, 0xFF);
            Set("TrackBrush", 0x26, 0xFF, 0xFF, 0xFF);
            Set("TextBrush", 0xFF, 0xF7, 0xF7, 0xF7);
            Set("MutedBrush", 0xFF, 0x9A, 0x9D, 0xA0);
            Set("IconBrush", 0xFF, 0xD6, 0xD8, 0xD8);

            // Si Game Bar cerró una ventana anterior del widget, sus controles ya no existen: se quitan sus
            // suscripciones en vez de dejar que el error tumbe la ventana nueva.
            foreach (var handler in Changed?.GetInvocationList() ?? new Delegate[0])
            {
                try { ((EventHandler)handler)(null, EventArgs.Empty); }
                catch (Exception) { Changed -= (EventHandler)handler; }
            }
        }

        private static void Set(string key, byte a, byte r, byte g, byte b)
        {
            object brush;
            if (Application.Current.Resources.TryGetValue(key, out brush) && brush is SolidColorBrush solid)
                solid.Color = Color.FromArgb(a, r, g, b);
        }
    }
}
