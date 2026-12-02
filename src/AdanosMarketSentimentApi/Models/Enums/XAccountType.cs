using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAccountType>))]
public sealed record XAccountType : OpenStringEnum<XAccountType>
{
    private XAccountType(string value) : base(value)
    {
    }

    public static readonly XAccountType Free = new("free");

    public static readonly XAccountType Hobby = new("hobby");

    public static readonly XAccountType Professional = new("professional");

    public static readonly XAccountType Premium = new("premium");

    public TResult Match<TResult>(Func<TResult> onFree,
        Func<TResult> onHobby,
        Func<TResult> onProfessional,
        Func<TResult> onPremium,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Free => onFree(),
            _ when this == Hobby => onHobby(),
            _ when this == Professional => onProfessional(),
            _ when this == Premium => onPremium(),
            _ => otherwise(Value)
        };

    public void Match(Action onFree, Action onHobby, Action onProfessional, Action onPremium, Action<string> otherwise)
    {
        if (this == Free) onFree();
        else if (this == Hobby) onHobby();
        else if (this == Professional) onProfessional();
        else if (this == Premium) onPremium();
        else otherwise(Value);
    }
}
