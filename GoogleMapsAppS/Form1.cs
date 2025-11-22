using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

namespace GoogleMapsApp
{
    public class Form1 : Form
    {
        private Panel headerPanel;
        private TextBox txtQuery;
        private Button btnGo;
        private WebView2 wv2;

        public Form1()
        {
            // Inicialización asíncrona
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            // 1. Crear instancia
            wv2 = new WebView2();

            // 2. Inicializar Core (Espera a que el navegador esté listo)
            // Esto descarga el runtime si es necesario
            await wv2.EnsureCoreWebView2Async(null);

            // 3. Construir la UI una vez que el motor está listo
            BuildUI();

            // Opcional: Navegar a una vista inicial (ej. el mundo o ubicación actual)
            wv2.CoreWebView2.Navigate("https://www.google.com/maps");
        }

        private void BuildUI()
        {
            // --- Configuración del Formulario ---
            Text = "GeoNavigator Pro";
            Size = new Size(1100, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(32, 32, 32); // Fondo oscuro general

            // --- Panel Superior (Header) ---
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(45, 45, 48), // Un poco más claro que el fondo
                Padding = new Padding(15)
            };

            // --- Caja de Búsqueda ---
            txtQuery = new TextBox
            {
                Font = new Font("Segoe UI", 14), // Letra grande y legible
                Anchor = AnchorStyles.Left | AnchorStyles.Right, // Se estira
                Location = new Point(20, 18), // Posición relativa al panel
                Width = 900, // Ancho inicial
                BorderStyle = BorderStyle.FixedSingle
            };
            // Placeholder simulado (si está vacío al iniciar)
            // txtQuery.Text = "Buscar ciudad, calle o lugar...";

            // --- Botón Buscar ---
            btnGo = new Button
            {
                Text = "BUSCAR",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.DodgerBlue, // Azul Google Maps
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right, // Pegado a la derecha
                Location = new Point(940, 16),
                Size = new Size(120, 35)
            };
            btnGo.FlatAppearance.BorderSize = 0;

            // --- Configuración WebView2 ---
            // IMPORTANTE: Usar Dock Fill para que el mapa llene todo el espacio debajo del panel
            wv2.Dock = DockStyle.Fill;

            // --- Eventos ---

            btnGo.Click += (s, e) => PerformSearch();

            txtQuery.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    PerformSearch();
                    e.SuppressKeyPress = true; // Evita el sonido de "ding"
                }
            };

            // --- Ensamblaje ---
            // Añadir controles al Panel Header
            headerPanel.Controls.Add(txtQuery);
            headerPanel.Controls.Add(btnGo);

            // Añadir al Formulario (Orden importante para el Dock)
            Controls.Add(wv2);          // El mapa llena el fondo
            Controls.Add(headerPanel);  // El panel queda arriba
        }

        private void PerformSearch()
        {
            var queryText = txtQuery.Text.Trim();
            if (string.IsNullOrEmpty(queryText)) return;

            var encodedQuery = Uri.EscapeDataString(queryText);

            // URL Estándar de búsqueda de Google Maps
            // Usamos 'maps?q=' para una búsqueda directa
            string mapsUrl = $"https://www.google.com/maps?q={encodedQuery}";

            if (wv2.CoreWebView2 != null)
            {
                wv2.CoreWebView2.Navigate(mapsUrl);
            }
        }
    }
}