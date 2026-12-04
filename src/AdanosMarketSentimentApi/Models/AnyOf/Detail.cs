using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Validation error details
/// </summary>
[JsonConverter(typeof(DetailConverter))]
public record Detail
{
    private readonly Optional<IReadOnlyList<ValidationError>> _listOfValidationErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Detail(Optional<IReadOnlyList<ValidationError>> listOfValidationErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfValidationErrorValue = listOfValidationErrorValue;
        _unknownValue = unknownValue;
    }

    public static Detail ListOfValidationError(IReadOnlyList<ValidationError> value) =>
        new(Optional<IReadOnlyList<ValidationError>>.Some(value), default);

    internal static Detail Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfValidationError([NotNullWhen(true)] out IReadOnlyList<ValidationError>? value) =>
        _listOfValidationErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ValidationError>, TResult> onListOfValidationError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfValidationError(out var listOfValidationErrorValue) => onListOfValidationError(
                listOfValidationErrorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Detail)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ValidationError>> onListOfValidationError, Action<JsonElement> otherwise)
    {
        if (TryGetListOfValidationError(out var listOfValidationErrorValue)) onListOfValidationError(
            listOfValidationErrorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Detail)} holds no value.");
    }

    public virtual bool Equals(Detail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfValidationError(out var value) => other.TryGetListOfValidationError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetListOfValidationError(out var listOfValidationErrorValue))
        {
            hash.Add(0);
            hash.AddValue(listOfValidationErrorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DetailConverter : JsonConverter<Detail>
{
    public override Detail Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ValidationError>>(
            root,
            options,
            out var listOfValidationErrorValue))
        {
            return Detail.ListOfValidationError(listOfValidationErrorValue);
        }
        return Detail.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Detail value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfValidationError(out var listOfValidationErrorValue))
        {
            JsonSerializer.Serialize(writer, listOfValidationErrorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Detail)} contains no valid value to serialize.");
        }
    }
}
