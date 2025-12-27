
using MediatR;

namespace CRQS
{
    /// Command thet doesn't return a response
    public interface ICommand : ICommand<Unit> 
    {
    }

    /// Command that returns a response
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
}
