using FluentValidation.Results;
using ProjectTracker.Core.Models.Other;

namespace ProjectTracker.Api.Services;

public class ResultSetGenerator<T>
{
     public static ResultSet<T> Success(T item)
    {
        ResultSet<T> success = new ResultSet<T>
        {
            IsSuccess = true,
            Data = item,
            ErrorMessages = null
        };

        return success;
    }

    public static ResultSet<T> Failure(T item, ValidationResult modelState)
    {
        var groupedErrors = modelState.Errors
                                .GroupBy(x => x.PropertyName)
                                .Select(g => new ResultSetError
                                {
                                    Name = g.Key,
                                    Mesages = g.Select(e => e.ErrorMessage)
                                                .ToList()
                                });

        ResultSet<T> failure = new ResultSet<T>
        {
            IsSuccess = false,
            Data = item,
            ErrorMessages = groupedErrors.ToList()
        };

        return failure;
    }

    public static ResultSet<T> Failure(T item, List<ResultSetError> errors)
    {
        ResultSet<T> failure = new ResultSet<T>
        {
            IsSuccess = false,
            Data = item,
            ErrorMessages = errors
        };

        return failure;
    }

    public static ResultSet<T> Failure(T data, string errorMessage)
    {
        ResultSet<T> failure = new ResultSet<T>
        {
            IsSuccess = false,
            Data = data,
            ErrorMessages = new List<ResultSetError>
            {
                new ResultSetError
                {
                    Name = string.Empty,
                    Mesages = new List<string> { errorMessage }
                }
            }
        };

        return failure;
    }

}
