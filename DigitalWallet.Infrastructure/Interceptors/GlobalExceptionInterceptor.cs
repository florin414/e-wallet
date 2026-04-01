using DigitalWallet.Domain.Exceptions;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Marten.Exceptions;
using Microsoft.Extensions.Logging;

namespace DigitalWallet.Infrastructure.Interceptors;

public class GlobalExceptionInterceptor(ILogger<GlobalExceptionInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (RpcException)
        {
            throw;
        }
        catch (WalletDomainException ex)
        {
            logger.LogWarning(ex, "Domain validation failed: {Message}", ex.Message);

            var statusCode = ex switch
            {
                InvalidTransactionAmountException => StatusCode.InvalidArgument,
                InsufficientFundsException => StatusCode.FailedPrecondition,
                UnsupportedCurrencyException => StatusCode.InvalidArgument,
                _ => StatusCode.FailedPrecondition
            };

            throw new RpcException(new Status(statusCode, ex.Message));
        }
        catch (FormatException ex)
        {
            logger.LogWarning(ex, "Invalid input format: {Message}", ex.Message);
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid request format."));
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid argument: {Message}", ex.Message);
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (ExistingStreamIdCollisionException ex)
        {
            logger.LogWarning(ex, "Stream collision: {Message}", ex.Message);
            throw new RpcException(new Status(StatusCode.AlreadyExists, "Wallet already exists."));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning(ex, "Entity not found: {Message}", ex.Message);
            throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unhandled error occurred while processing the gRPC request.");

            throw new RpcException(new Status(
                StatusCode.Internal,
                "An unexpected internal server error occurred. Please try again later."));
        }
    }
}
