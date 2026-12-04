using System;
using System.Collections.Generic;
using AdanosMarketSentimentApi.Core.Authentication;
using AdanosMarketSentimentApi.Core.Configuration;
using AdanosMarketSentimentApi.Core.Hooks;
using AdanosMarketSentimentApi.Servers;

namespace AdanosMarketSentimentApi;

public class AdanosMarketSentimentApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// API key for authentication.
    /// <para>
    /// Get your API key at https://adanos.org/register.
    /// </para>
    /// <para>
    /// Format: <c>sk_live_</c> followed by 32 hexadecimal characters. Example: <c>REDACTED_STRIPE_KEY</c>.
    /// </para>
    /// </summary>
    public string? ApiKeyAuth { get; set; }
    public CredentialProvider<string>? ApiKeyAuthProvider { get; set; }
}
