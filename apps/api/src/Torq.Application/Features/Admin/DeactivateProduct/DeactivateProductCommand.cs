using MediatR;

namespace Torq.Application.Features.Admin.DeactivateProduct;

/// <summary>Command to soft-deactivate a product so it no longer appears in the public catalog.</summary>
public sealed record DeactivateProductCommand(
    Guid ActorUserId,
    string TraceId,
    Guid ProductId) : IRequest;
