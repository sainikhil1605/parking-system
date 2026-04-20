using System.Collections;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SmartParking.Application.Common.Validation;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        ValidateObject(request, errors, string.Empty, new HashSet<object>(ReferenceEqualityComparer.Instance));

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors.ToDictionary(x => x.Key, x => x.Value.Distinct().ToArray()));
        }

        return await next();
    }

    private static void ValidateObject(
        object? instance,
        Dictionary<string, List<string>> errors,
        string path,
        HashSet<object> visited)
    {
        if (instance is null)
        {
            return;
        }

        var type = instance.GetType();
        if (IsSimple(type))
        {
            return;
        }

        if (!type.IsValueType && !visited.Add(instance))
        {
            return;
        }

        var context = new ValidationContext(instance);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, context, results, validateAllProperties: true);

        foreach (var result in results)
        {
            var members = result.MemberNames.Any() ? result.MemberNames : [string.Empty];
            foreach (var member in members)
            {
                var key = string.IsNullOrWhiteSpace(path)
                    ? member
                    : string.IsNullOrWhiteSpace(member) ? path : $"{path}.{member}";

                if (!errors.TryGetValue(key, out var messages))
                {
                    messages = [];
                    errors[key] = messages;
                }

                messages.Add(result.ErrorMessage ?? "Validation failed.");
            }
        }

        foreach (var property in type.GetProperties().Where(x => x.CanRead && x.GetIndexParameters().Length == 0))
        {
            var value = property.GetValue(instance);
            if (value is null)
            {
                continue;
            }

            var propertyPath = string.IsNullOrWhiteSpace(path) ? property.Name : $"{path}.{property.Name}";

            if (value is string)
            {
                continue;
            }

            if (value is IEnumerable collection)
            {
                var index = 0;
                foreach (var item in collection)
                {
                    ValidateObject(item, errors, $"{propertyPath}[{index}]", visited);
                    index++;
                }

                continue;
            }

            ValidateObject(value, errors, propertyPath, visited);
        }
    }

    private static bool IsSimple(Type type)
    {
        var actualType = Nullable.GetUnderlyingType(type) ?? type;
        return actualType.IsPrimitive
            || actualType.IsEnum
            || actualType == typeof(string)
            || actualType == typeof(decimal)
            || actualType == typeof(DateTime)
            || actualType == typeof(DateOnly)
            || actualType == typeof(TimeOnly)
            || actualType == typeof(Guid)
            || actualType == typeof(TimeSpan);
    }

    private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceEqualityComparer Instance = new();

        public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);

        public int GetHashCode(object obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
    }
}
