using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using BookingApp.Localization;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class ShortcutsViewModel
    {
        public ObservableCollection<ShortcutItem> Shortcuts { get; } = new();

        public ShortcutsViewModel()
        {
            Reload(TranslationSource.Instance.CurrentCulture?.Name ?? CultureInfo.CurrentUICulture.Name);
            TranslationSource.Instance.PropertyChanged += (_, __) =>
                Reload(TranslationSource.Instance.CurrentCulture?.Name ?? CultureInfo.CurrentUICulture.Name);
        }

        void Reload(string cultureName)
        {
            Shortcuts.Clear();

            var path = "Resources/Data/shortcuts.csv";
            if (!File.Exists(path))
            {
                Shortcuts.Add(new ShortcutItem { Gesture = "!", Text = "shortcuts.csv not found" });
                return;
            }

            var lines = File.ReadAllLines(path);
            var sr = cultureName.StartsWith("sr");

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var parts = lines[i].Split('|');
                if (parts.Length < 3) continue;

                var gesture = parts[0].Trim();
                var text = (sr ? parts[2] : parts[1]).Trim();

                Shortcuts.Add(new ShortcutItem { Gesture = gesture, Text = text });
            }
        }
    }
}
