namespace EshopClaude.Ordering.Api;

/// <summary>
/// Basic validation for POST /orders. Collects every error in one pass; keys are the JSON property names.
/// Max lengths match the column sizes so an over-long value is a 400, never a database error.
/// </summary>
public static class CreateOrderValidator
{
    private const int CustomerNameMax = 100;
    private const int CustomerEmailMax = 200;
    private const int ShippingAddressMax = 500;
    private const int LineNameMax = 100;

    public static Dictionary<string, string[]> Validate(CreateOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        CheckRequired(errors, "customerName", request.CustomerName, CustomerNameMax);
        CheckRequired(errors, "customerEmail", request.CustomerEmail, CustomerEmailMax);
        CheckRequired(errors, "shippingAddress", request.ShippingAddress, ShippingAddressMax);

        if (request.Lines is null || request.Lines.Count == 0)
        {
            errors["lines"] = ["At least one line is required."];
            return errors;
        }

        for (var i = 0; i < request.Lines.Count; i++)
        {
            var line = request.Lines[i];
            if (line is null)
            {
                errors[$"lines[{i}]"] = ["A line must not be null."];
                continue;
            }

            CheckRequired(errors, $"lines[{i}].name", line.Name, LineNameMax);

            if (line.Quantity < 1)
            {
                errors[$"lines[{i}].quantity"] = ["Quantity must be at least 1."];
            }
        }

        return errors;
    }

    private static void CheckRequired(Dictionary<string, string[]> errors, string key, string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[key] = [$"{key} is required."];
        }
        else if (value.Length > maxLength)
        {
            errors[key] = [$"{key} must be at most {maxLength} characters."];
        }
    }
}
