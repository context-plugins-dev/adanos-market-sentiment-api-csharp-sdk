using System.Threading;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
