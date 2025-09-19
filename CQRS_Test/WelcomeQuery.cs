using MediatR;
using System.Drawing;

namespace CQRS_Test;

public record WelcomeQuery(string Name, string Color) : IRequest<string>;

public class WelcomeQueryHandler : IRequestHandler<WelcomeQuery, string>
{
    public Task<string> Handle(WelcomeQuery query, CancellationToken cancellationToken)
    {
        return Task.FromResult($"Welcome {query.Name}, your choice of color is {query.Color}");
    }
}
