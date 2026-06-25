namespace U202222275.Platform.Dealership.Application.Errors;

/// <summary>
/// Error codes for dealer creation operations.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public enum CreateDealerError
{
    DuplicateContact,
    DuplicateCompany,
    InvalidEmail,
    InvalidPhone,
    UnexpectedError
}