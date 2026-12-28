using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

public sealed class UnprocessableEntityException(string message, string errorCode)
    : TorqApplicationException(message, errorCode);
