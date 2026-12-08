using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LabEquipment.Api.Endpoints;

/// <summary>
/// Makes the contract say what <see cref="RequiredAttribute"/> enforces on a request field: no null, and for text
/// at least one character that is not white space. Without it, a nullable value type or a length limit lets the
/// generated schema admit values the request validation rejects with a 400.
/// </summary>
public static class RequiredFields
{
    /// <summary>The pattern of a text that is not empty and not only white space.</summary>
    public const string NotBlank = @"\S";

    public static Task AlignSchema(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken ct)
    {
        if (schema.Properties is null)
        {
            return Task.CompletedTask;
        }

        foreach (var property in context.JsonTypeInfo.Properties)
        {
            var required = property.AttributeProvider?
                .GetCustomAttributes(typeof(RequiredAttribute), inherit: true)
                .OfType<RequiredAttribute>()
                .FirstOrDefault();
            if (required is null || !schema.Properties.TryGetValue(property.Name, out var field))
            {
                continue;
            }

            schema.Properties[property.Name] = WithoutNull(field, required.AllowEmptyStrings);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// A required enumeration that is nullable in code is written as <c>oneOf [null, reference]</c> only once the
    /// document is assembled, after the schema transformers: keep the reference alone.
    /// </summary>
    public static Task AlignDocument(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        foreach (var schema in document.Components?.Schemas?.Values ?? [])
        {
            if (schema.Required is not { Count: > 0 } required || schema.Properties is not { } properties)
            {
                continue;
            }

            foreach (var name in required.Where(properties.ContainsKey))
            {
                if (properties[name].OneOf is { Count: > 1 } choices
                    && choices.Where(choice => choice.Type != JsonSchemaType.Null).ToList() is [var single])
                {
                    properties[name] = single;
                }
            }
        }

        return Task.CompletedTask;
    }

    private static IOpenApiSchema WithoutNull(IOpenApiSchema field, bool allowEmptyStrings)
    {
        if (field is not OpenApiSchema schema)
        {
            return field;
        }

        if (schema.Type is { } type)
        {
            schema.Type = type & ~JsonSchemaType.Null;
        }

        if (schema.Type == JsonSchemaType.String && schema.Format is null && !allowEmptyStrings)
        {
            schema.MinLength = Math.Max(schema.MinLength ?? 0, 1);
            schema.Pattern = NotBlank;
        }

        return schema;
    }
}
