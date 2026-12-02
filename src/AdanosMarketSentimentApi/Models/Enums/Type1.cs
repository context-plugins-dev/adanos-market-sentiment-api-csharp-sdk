using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Filter by asset type. Omit or use 'all' for all assets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : OpenStringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 Stock = new("stock");

    public static readonly Type1 Etf = new("etf");

    public static readonly Type1 All = new("all");

    public TResult Match<TResult>(Func<TResult> onStock,
        Func<TResult> onEtf,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stock => onStock(),
            _ when this == Etf => onEtf(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onStock, Action onEtf, Action onAll, Action<string> otherwise)
    {
        if (this == Stock) onStock();
        else if (this == Etf) onEtf();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
