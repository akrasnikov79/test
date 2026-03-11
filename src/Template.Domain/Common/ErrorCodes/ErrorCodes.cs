namespace Template.Domain.Common.ErrorCodes;

public enum ErrorCodes
{
    InternalServerError = 10500,
    DataNotFound,
    OperationProcessError,
    OracleQueryError = 11000,
    ContextAppError,
    PublishProcessError,

    CancellationTokenError = 99999,
}
