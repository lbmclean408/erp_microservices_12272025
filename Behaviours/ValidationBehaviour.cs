namespace Behaviours
{
    public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICommand<TRequest>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Validate the request
            // If validation fails, throw an exception or return a default response
            // Otherwise, call the next handler in the pipeline
            return await next();
        }
    }
}
