using FluentValidation;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace DigitalWallet.Grpc.Interceptors;

public sealed class RequestValidationInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
        where TRequest : class
    {
        var services = context.GetHttpContext().RequestServices;
        var validator = services.GetService<IValidator<TRequest>>();

        if (validator is not null)
        {
            var validationResult = await validator.ValidateAsync(request, context.CancellationToken);
            if (!validationResult.IsValid)
            {
                var details = string.Join(", ", validationResult.Errors.Select(error => $"{error.PropertyName}: {error.ErrorMessage}"));
                throw new RpcException(new Status(StatusCode.InvalidArgument, details));
            }
        }

        return await continuation(request, context);
    }
}

