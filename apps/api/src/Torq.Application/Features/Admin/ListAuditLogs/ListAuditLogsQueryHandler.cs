using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.ListAuditLogs;

public sealed class ListAuditLogsQueryHandler(IAdminService adminService)
    : IRequestHandler<ListAuditLogsQuery, PagedResultDto<AuditEventDto>>
{
    public Task<PagedResultDto<AuditEventDto>> Handle(
        ListAuditLogsQuery request,
        CancellationToken cancellationToken) =>
        adminService.ListAuditLogsAsync(request.Page, request.PageSize, cancellationToken);
}
