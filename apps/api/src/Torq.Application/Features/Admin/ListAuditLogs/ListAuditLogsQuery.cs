using MediatR;
using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.ListAuditLogs;

/// <summary>Query returning a paginated, newest-first view of immutable administrative audit events.</summary>
public sealed record ListAuditLogsQuery(
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResultDto<AuditEventDto>>;
