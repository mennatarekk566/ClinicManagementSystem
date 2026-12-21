namespace ClinicManagementSystem.Exceptions;

public class NotFouncException : AppException
{
    public NotFouncException(string message) : base(message, StatusCodes.Status404NotFound)
    {

    }
}
