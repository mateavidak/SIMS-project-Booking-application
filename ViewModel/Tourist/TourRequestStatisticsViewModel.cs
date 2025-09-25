using BookingApp.ViewModel;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourRequestStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        // Properties for time period selection
        private bool _showForOneYear = true;
        public bool ShowForOneYear
        {
            get => _showForOneYear;
            set
            {
                _showForOneYear = value;
                OnPropertyChanged();
                if (value) ShowForAllYears = false;
                LoadStatistics();
            }
        }

        private bool _showForAllYears = false;
        public bool ShowForAllYears
        {
            get => _showForAllYears;
            set
            {
                _showForAllYears = value;
                OnPropertyChanged();
                if (value) ShowForOneYear = false;
                LoadStatistics();
            }
        }

        private int _selectedYear = DateTime.Now.Year;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear != value)
                {
                    _selectedYear = value;
                    OnPropertyChanged();
                    Console.WriteLine($"Year changed to: {_selectedYear}");

                    // Only reload statistics if showing for one year
                    if (ShowForOneYear)
                    {
                        LoadStatistics();
                    }
                }
            }
        }

        // Statistics Properties
        private double _acceptedPercentage;
        public double AcceptedPercentage
        {
            get => _acceptedPercentage;
            set { _acceptedPercentage = value; OnPropertyChanged(); }
        }

        private double _rejectedPercentage;
        public double RejectedPercentage
        {
            get => _rejectedPercentage;
            set { _rejectedPercentage = value; OnPropertyChanged(); }
        }

        private double _averagePeoplePerAcceptedTour;
        public double AveragePeoplePerAcceptedTour
        {
            get => _averagePeoplePerAcceptedTour;
            set { _averagePeoplePerAcceptedTour = value; OnPropertyChanged(); }
        }

        private string _totalRequestsText;
        public string TotalRequestsText
        {
            get => _totalRequestsText;
            set { _totalRequestsText = value; OnPropertyChanged(); }
        }

        private string _acceptedToursText;
        public string AcceptedToursText
        {
            get => _acceptedToursText;
            set { _acceptedToursText = value; OnPropertyChanged(); }
        }

        // Filter Properties
        private string _selectedLanguageFilter = "All Languages";
        public string SelectedLanguageFilter
        {
            get => _selectedLanguageFilter;
            set
            {
                _selectedLanguageFilter = value;
                OnPropertyChanged();
                LoadLanguageStatistics();
            }
        }

        private string _selectedLocationFilter = "All Locations";
        public string SelectedLocationFilter
        {
            get => _selectedLocationFilter;
            set
            {
                _selectedLocationFilter = value;
                OnPropertyChanged();
                LoadLocationStatistics();
            }
        }

        // Collections
        public ObservableCollection<string> AvailableLanguages { get; } = new();
        public ObservableCollection<string> AvailableLocations { get; } = new();
        public ObservableCollection<ChartDataItem> LanguageStatistics { get; } = new();
        public ObservableCollection<ChartDataItem> LocationStatistics { get; } = new();

        // Sample data - replace with real data from repositories
        private readonly ObservableCollection<TourRequestModel> _sampleRequests = new();

        // Commands
        public ICommand BackCommand { get; }

        public TourRequestStatisticsViewModel(NavigationWindowTouristViewModel navigationViewModel)
        {
            _navigationViewModel = navigationViewModel;
            BackCommand = new RelayCommand(_ => GoBack());

            InitializeSampleData();
            LoadAvailableFilters();
            LoadStatistics();
        }

        private void InitializeSampleData()
        {
            // Sample data - replace with actual data from repositories
            _sampleRequests.Add(new TourRequestModel
            {
                Language = "English",
                City = "Belgrade",
                Country = "Serbia",
                NumberOfTourists = 4,
                StartDate = new DateTime(2025, 3, 15),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "Serbian",
                City = "Novi Sad",
                Country = "Serbia",
                NumberOfTourists = 2,
                StartDate = new DateTime(2025, 5, 20),
                Status = "Pending"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "English",
                City = "Paris",
                Country = "France",
                NumberOfTourists = 6,
                StartDate = new DateTime(2024, 8, 10),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "French",
                City = "Paris",
                Country = "France",
                NumberOfTourists = 3,
                StartDate = new DateTime(2024, 12, 1),
                Status = "Rejected"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "German",
                City = "Berlin",
                Country = "Germany",
                NumberOfTourists = 5,
                StartDate = new DateTime(2025, 1, 15),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "English",
                City = "London",
                Country = "UK",
                NumberOfTourists = 8,
                StartDate = new DateTime(2024, 6, 30),
                Status = "Rejected"
            });

            // Additional test data
            _sampleRequests.Add(new TourRequestModel
            {
                Language = "English",
                City = "Belgrade",
                Country = "Serbia",
                NumberOfTourists = 3,
                StartDate = new DateTime(2025, 7, 22),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "English",
                City = "Paris",
                Country = "France",
                NumberOfTourists = 4,
                StartDate = new DateTime(2025, 9, 5),
                Status = "Rejected"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "Spanish",
                City = "Barcelona",
                Country = "Spain",
                NumberOfTourists = 7,
                StartDate = new DateTime(2025, 2, 14),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "German",
                City = "Munich",
                Country = "Germany",
                NumberOfTourists = 2,
                StartDate = new DateTime(2024, 11, 8),
                Status = "Rejected"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "French",
                City = "Lyon",
                Country = "France",
                NumberOfTourists = 5,
                StartDate = new DateTime(2025, 4, 18),
                Status = "Approved"
            });

            _sampleRequests.Add(new TourRequestModel
            {
                Language = "Serbian",
                City = "Belgrade",
                Country = "Serbia",
                NumberOfTourists = 6,
                StartDate = new DateTime(2024, 10, 3),
                Status = "Approved"
            });
        }

        private void LoadAvailableFilters()
        {
            AvailableLanguages.Clear();
            AvailableLocations.Clear();

            AvailableLanguages.Add("All Languages");
            AvailableLocations.Add("All Locations");

            var languages = _sampleRequests.Select(r => r.Language).Distinct().OrderBy(l => l);
            var locations = _sampleRequests.Select(r => $"{r.City}, {r.Country}").Distinct().OrderBy(l => l);

            foreach (var language in languages)
                AvailableLanguages.Add(language);

            foreach (var location in locations)
                AvailableLocations.Add(location);
        }

        private void LoadStatistics()
        {
            try
            {
                var filteredRequests = GetFilteredRequests();

                // Calculate acceptance/rejection percentages
                var totalRequests = filteredRequests.Count;
                if (totalRequests > 0)
                {
                    var acceptedCount = filteredRequests.Count(r => r.Status == "Approved");
                    var rejectedCount = filteredRequests.Count(r => r.Status == "Rejected");

                    AcceptedPercentage = (acceptedCount * 100.0) / totalRequests;
                    RejectedPercentage = (rejectedCount * 100.0) / totalRequests;

                    TotalRequestsText = $"Total requests: {totalRequests}";

                    // Calculate average people per accepted tour
                    var acceptedRequests = filteredRequests.Where(r => r.Status == "Approved").ToList();
                    if (acceptedRequests.Any())
                    {
                        AveragePeoplePerAcceptedTour = acceptedRequests.Average(r => r.NumberOfTourists);
                        AcceptedToursText = $"Based on {acceptedRequests.Count} accepted requests";
                    }
                    else
                    {
                        AveragePeoplePerAcceptedTour = 0;
                        AcceptedToursText = "No accepted requests found";
                    }
                }
                else
                {
                    AcceptedPercentage = 0;
                    RejectedPercentage = 0;
                    AveragePeoplePerAcceptedTour = 0;
                    TotalRequestsText = "No requests found";
                    AcceptedToursText = "No data available";
                }

                LoadLanguageStatistics();
                LoadLocationStatistics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading statistics: {ex.Message}");
            }
        }

        private void LoadLanguageStatistics()
        {
            try
            {
                var filteredRequests = GetFilteredRequests();

                // Language filter works differently - if specific language is selected, show ONLY that language
                var languageGroups = filteredRequests
                    .GroupBy(r => r.Language)
                    .Select(g => new { Language = g.Key, Count = g.Count() })
                    .ToList(); // Materialize the query first

                // Apply language filter
                if (SelectedLanguageFilter != "All Languages")
                {
                    languageGroups = languageGroups.Where(g => g.Language == SelectedLanguageFilter).ToList();
                }

                // Order after filtering
                var orderedGroups = languageGroups.OrderByDescending(x => x.Count).ToList();
                LanguageStatistics.Clear();

                if (orderedGroups.Any())
                {
                    var maxCount = orderedGroups.Max(x => x.Count);

                    foreach (var group in orderedGroups)
                    {
                        LanguageStatistics.Add(new ChartDataItem
                        {
                            Language = group.Language,
                            Count = group.Count,
                            BarWidth = maxCount > 0 ? Math.Max(20, (group.Count * 200.0) / maxCount) : 20
                        });
                    }
                }
                else
                {
                    LanguageStatistics.Add(new ChartDataItem
                    {
                        Language = "No requests found",
                        Count = 0,
                        BarWidth = 10
                    });
                }

                Console.WriteLine($"Language statistics loaded: {LanguageStatistics.Count} items, filter: '{SelectedLanguageFilter}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading language statistics: {ex.Message}");
            }
        }

        private void LoadLocationStatistics()
        {
            try
            {
                var filteredRequests = GetFilteredRequests();

                // Location filter works similarly
                var locationGroups = filteredRequests
                    .GroupBy(r => $"{r.City}, {r.Country}")
                    .Select(g => new { Location = g.Key, Count = g.Count() })
                    .ToList(); // Materialize the query first

                // Apply location filter
                if (SelectedLocationFilter != "All Locations")
                {
                    locationGroups = locationGroups.Where(g => g.Location == SelectedLocationFilter).ToList();
                }

                // Order after filtering
                var orderedGroups = locationGroups.OrderByDescending(x => x.Count).ToList();
                LocationStatistics.Clear();

                if (orderedGroups.Any())
                {
                    var maxCount = orderedGroups.Max(x => x.Count);

                    foreach (var group in orderedGroups)
                    {
                        LocationStatistics.Add(new ChartDataItem
                        {
                            Location = group.Location,
                            Count = group.Count,
                            BarWidth = maxCount > 0 ? Math.Max(20, (group.Count * 200.0) / maxCount) : 20
                        });
                    }
                }
                else
                {
                    LocationStatistics.Add(new ChartDataItem
                    {
                        Location = "No requests found",
                        Count = 0,
                        BarWidth = 10
                    });
                }

                Console.WriteLine($"Location statistics loaded: {LocationStatistics.Count} items, filter: '{SelectedLocationFilter}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading location statistics: {ex.Message}");
            }
        }

        private System.Collections.Generic.List<TourRequestModel> GetFilteredRequests()
        {
            var requests = _sampleRequests.AsEnumerable();

            // Filter by time period
            if (ShowForOneYear)
            {
                Console.WriteLine($"Filtering by year: {SelectedYear}");
                var filteredByYear = requests.Where(r => r.StartDate.Year == SelectedYear).ToList();
                Console.WriteLine($"Found {filteredByYear.Count} requests for year {SelectedYear}");

                // Debug: show which requests were found
                foreach (var req in filteredByYear)
                {
                    Console.WriteLine($"  - {req.Language}, {req.City}, {req.StartDate:yyyy-MM-dd}, {req.Status}");
                }

                return filteredByYear;
            }
            else
            {
                Console.WriteLine("Showing all years");
                var allRequests = requests.ToList();
                Console.WriteLine($"Total requests: {allRequests.Count}");
                return allRequests;
            }
        }

        private void GoBack()
        {
            try
            {
                _navigationViewModel?.RequestsCommand.Execute(null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating back: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Helper class for chart data
    public class ChartDataItem
    {
        public string Language { get; set; }
        public string Location { get; set; }
        public int Count { get; set; }
        public double BarWidth { get; set; }
    }
}