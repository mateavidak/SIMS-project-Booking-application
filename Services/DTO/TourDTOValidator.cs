using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class TourDTOValidator
    {
        private static readonly Regex NameRegex = new(@"^[A-ZČĆŽŠĐ][a-zA-ZčćžšđČĆŽŠĐ\s]{2,49}$");
        private static readonly Regex DescRegex = new(@".{10,}");
        private static readonly Regex LanguageRegex = new(@"^[A-Za-z]{2,20}$");
        private static readonly Regex CityRegex = new(@"^[A-ZČĆŽŠĐ][a-zčćžšđA-ZČĆŽŠĐ\s-]{1,30}$");
        private static readonly Regex CountryRegex = new(@"^[A-ZČĆŽŠĐ][a-zčćžšđA-ZČĆŽŠĐ\s-]{2,30}$");

        public string? Validate(TourDTO dto, string columnName)
        {
            return columnName switch
            {
                nameof(TourDTO.TourName) => string.IsNullOrWhiteSpace(dto.TourName)
                                                ? "Name is required."
                                                : !NameRegex.IsMatch(dto.TourName)
                                                  ? "Name must start with a capital letter and be 3-50 characters."
                                                  : null,

                nameof(TourDTO.Description) => string.IsNullOrWhiteSpace(dto.Description)
                                                ? "Description is required."
                                                : !DescRegex.IsMatch(dto.Description)
                                                  ? "Description must be at least 10 characters."
                                                  : null,

                nameof(TourDTO.Language) => string.IsNullOrWhiteSpace(dto.Language)
                                                ? "Language is required."
                                                : !LanguageRegex.IsMatch(dto.Language)
                                                  ? "Language must contain only letters."
                                                  : null,

                nameof(TourDTO.City) => string.IsNullOrWhiteSpace(dto.City)
                                                ? "City is required."
                                                : !CityRegex.IsMatch(dto.City)
                                                  ? "City must start with a capital letter."
                                                  : null,

                nameof(TourDTO.Country) => string.IsNullOrWhiteSpace(dto.Country)
                                                ? "Country is required."
                                                : !CountryRegex.IsMatch(dto.Country)
                                                  ? "Country must start with a capital letter."
                                                  : null,

                nameof(TourDTO.MaxTourists) => dto.MaxTourists <= 0
                                                ? "MaxTourists must be greater than 0."
                                                : null,

                nameof(TourDTO.DurationHours) => dto.DurationHours <= 0
                                                ? "Duration must be greater than 0."
                                                : null,

                _ => null
            };
        }

        public bool ValidateAll(TourDTO dto)
        {
            if (Validate(dto, nameof(TourDTO.TourName)) is string) return false;
            if (Validate(dto, nameof(TourDTO.Description)) is string) return false;
            if (Validate(dto, nameof(TourDTO.Language)) is string) return false;
            if (Validate(dto, nameof(TourDTO.City)) is string) return false;
            if (Validate(dto, nameof(TourDTO.Country)) is string) return false;
            if (Validate(dto, nameof(TourDTO.MaxTourists)) is string) return false;
            if (Validate(dto, nameof(TourDTO.DurationHours)) is string) return false;

            return true;
        }
    }
}
