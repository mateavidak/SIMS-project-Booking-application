using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using BookingApp.Localization;

namespace BookingApp.ViewModel.Guide
{
    public class ShortcutsViewModel
    {
        public ObservableCollection<string> Lines { get; } = new();

        public ShortcutsViewModel()
        {
            Reload(TranslationSource.Instance.CurrentCulture?.Name
                   ?? System.Globalization.CultureInfo.CurrentUICulture.Name);

            TranslationSource.Instance.PropertyChanged += (_, __) =>
                Reload(TranslationSource.Instance.CurrentCulture?.Name
                       ?? System.Globalization.CultureInfo.CurrentUICulture.Name);
        }

        void Reload(string cultureName)
        {
            Lines.Clear();

            var path = "Resources/Data/shortcuts.csv"; 
            if (!File.Exists(path)) { Lines.Add("shortcuts.csv not found"); return; }

            var lines = File.ReadAllLines(path);
            var sep = System.StringSplitOptions.TrimEntries;
            var sr = cultureName.StartsWith("sr");

            for (int i = 1; i < lines.Length; i++) 
            {
                var parts = lines[i].Split(new[] { '|' }, sr ? 3 : 3);
                for (int p = 0; p < parts.Length; p++) parts[p] = parts[p].Trim();
                if (parts.Length < 3) continue;

                var gesture = parts[0];
                var text = sr ? parts[2] : parts[1];
                Lines.Add($"{gesture,-8}  {text}");
            }
        }
    }
}
