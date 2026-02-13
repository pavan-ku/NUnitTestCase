

using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class FileOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Check if the method parameter is of type File
        if (context.ApiDescription.ParameterDescriptions.Any(paramDesc =>
            paramDesc.Type == typeof(File)))
        {
            // Add the necessary information to the Swagger operation
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "file",
                In = ParameterLocation.Query, // or use "in: formData" for form data
                Description = "File Upload",
                Required = true,
                Schema = new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        {
                            "formFile", new OpenApiSchema
                            {
                                Type = "string",
                                Format = "binary"
                            }
                        },
                        {
                            "type", new OpenApiSchema
                            {
                                Type = "string"
                            }
                        }
                    }
                }
            });
        }
    }
}

