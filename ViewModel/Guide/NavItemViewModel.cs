using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Localization;
using FontAwesome.WPF;

namespace BookingApp.ViewModel.Guide
{
    public class NavItemViewModel : INotifyPropertyChanged
    {
        public string Key { get; }
        public string TitleKey { get; }
        public string GroupKey { get; }
        public FontAwesomeIcon Icon { get; }

        public string Title => TranslationSource.Instance[TitleKey];
        public string Group => TranslationSource.Instance[GroupKey];

        public event PropertyChangedEventHandler PropertyChanged;

        public NavItemViewModel(string key, string titleKey, string groupKey, FontAwesomeIcon icon)
        {
            Key = key;
            TitleKey = titleKey;
            GroupKey = groupKey;
            Icon = icon;

            TranslationSource.Instance.PropertyChanged += (_, __) =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Group)));
            };
        }
    }
}
