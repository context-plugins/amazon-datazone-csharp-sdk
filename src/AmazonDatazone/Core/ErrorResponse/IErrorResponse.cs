using System.Threading;
using System.Threading.Tasks;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
