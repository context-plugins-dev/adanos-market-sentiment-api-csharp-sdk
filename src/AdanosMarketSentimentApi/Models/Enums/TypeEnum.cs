using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Stock = new("stock");

    public static readonly TypeEnum Etf = new("etf");

    public static readonly TypeEnum All = new("all");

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
