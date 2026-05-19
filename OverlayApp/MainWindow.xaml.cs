using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace OverlayApp
{
    public partial class MainWindow : Window
    {
        private List<OverlayPanel> _panels = new List<OverlayPanel>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddPanelBtn_Click(object sender, RoutedEventArgs e)
        {
            var panel = new OverlayPanel(MainGrid);
            _panels.Add(panel);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var presets = new List<PanelPreset>();

            foreach (var panel in _panels)
            {
                presets.Add(panel.GetPreset());
            }

            string json = JsonSerializer.Serialize(presets, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText("preset.json", json);
            MessageBox.Show("Preset saved!", "Success");
        }

        private void LoadBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists("preset.json"))
            {
                MessageBox.Show("No preset found!", "Error");
                return;
            }

            string json = File.ReadAllText("preset.json");
            var presets = JsonSerializer.Deserialize<List<PanelPreset>>(json);

            // Clear existing panels
            _panels.Clear();
            MainGrid.Children.Clear();

            foreach (var preset in presets!)
            {
                var panel = OverlayPanel.FromPreset(MainGrid, preset);
                _panels.Add(panel);
            }
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}