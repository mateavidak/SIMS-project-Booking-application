using System.Text.RegularExpressions;
using BookingApp.Services.Validation;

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
                nameof(TourDTO.Name) => string.IsNullOrWhiteSpace(dto.Name)
                    ? ValidationText.Warn("NameRequired")
                    : !NameRegex.IsMatch(dto.Name) ? ValidationText.Warn("NameInvalid") : null,

                nameof(TourDTO.Description) => string.IsNullOrWhiteSpace(dto.Description)
                    ? ValidationText.Warn("DescriptionRequired")
                    : !DescRegex.IsMatch(dto.Description) ? ValidationText.Warn("DescriptionTooShort") : null,

                nameof(TourDTO.Language) => string.IsNullOrWhiteSpace(dto.Language)
                    ? ValidationText.Warn("LanguageRequired")
                    : !LanguageRegex.IsMatch(dto.Language) ? ValidationText.Warn("LanguageInvalid") : null,

                nameof(TourDTO.LocationId) => dto.LocationId <= 0
                    ? ValidationText.Warn("LocationRequired")
                    : null,

                nameof(TourDTO.MaxTourists) => dto.MaxTourists <= 0
                    ? ValidationText.Warn("MaxTouristsInvalid")
                    : null,

                nameof(TourDTO.DurationHours) => dto.DurationHours <= 0
                    ? ValidationText.Warn("DurationInvalid")
                    : null,

                nameof(TourDTO.KeyPointsCount) => dto.KeyPointsCount < 2
                    ? ValidationText.Warn("KeyPointsTooFew")
                    : null,

                nameof(TourDTO.TourStartTimesCount) => dto.TourStartTimesCount < 1
                    ? ValidationText.Warn("StartTimesTooFew")
                    : null,

                nameof(TourDTO.ImagesCount) => dto.ImagesCount < 1
                    ? ValidationText.Warn("ImagesTooFew")
                    : null,

                _ => null
            };
        }

        public bool ValidateAll(TourDTO dto)
        {
            if (Validate(dto, nameof(TourDTO.Name)) is string) return false;
            if (Validate(dto, nameof(TourDTO.Description)) is string) return false;
            if (Validate(dto, nameof(TourDTO.Language)) is string) return false;
            if (Validate(dto, nameof(TourDTO.LocationId)) is string) return false;
            if (Validate(dto, nameof(TourDTO.MaxTourists)) is string) return false;
            if (Validate(dto, nameof(TourDTO.DurationHours)) is string) return false;
            if (Validate(dto, nameof(TourDTO.KeyPointsCount)) is string) return false;
            if (Validate(dto, nameof(TourDTO.TourStartTimesCount)) is string) return false;
            if (Validate(dto, nameof(TourDTO.ImagesCount)) is string) return false;
            return true;
        }
    }
}
