using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CleanTemplate.Infrastructure.Converters;

/// <summary>Databases do not store whether a date is UTC, so this marks every date read back as UTC.</summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.ToUniversalTime(),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
