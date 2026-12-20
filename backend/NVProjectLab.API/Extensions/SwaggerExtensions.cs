using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;

namespace NVProjectLab.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerConfiguration(
        this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer(
                (document, context, cancellationToken) =>
                {
                    document.Info.Title = "NVProjectLab API";
                    document.Info.Version = "v1";

                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes["Bearer"] =
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT",
                            Description = "Enter your JWT token"
                        };

                    return Task.CompletedTask;
                });

            options.AddOperationTransformer(
                (operation, context, cancellationToken) =>
                {
                    var metadata = context.Description
                        .ActionDescriptor.EndpointMetadata;

                    var requiresAuthorization =
                        metadata.OfType<IAuthorizeData>().Any()
                        && !metadata.OfType<IAllowAnonymous>().Any();

                    var isPublicEventEndpoint =
                        context.Description.ActionDescriptor
                            is ControllerActionDescriptor action
                        && action.ControllerName == "Events"
                        && context.Description.HttpMethod == "GET"
                        && metadata.OfType<IAllowAnonymous>().Any();

                    if (requiresAuthorization || isPublicEventEndpoint)
                    {
                        operation.Security ??=
                            new List<OpenApiSecurityRequirement>();

                        operation.Security.Add(
                            new OpenApiSecurityRequirement
                            {
                                {
                                    new OpenApiSecurityScheme
                                    {
                                        Reference = new OpenApiReference
                                        {
                                            Type = ReferenceType.SecurityScheme,
                                            Id = "Bearer"
                                        }
                                    },
                                    Array.Empty<string>()
                                }
                            });

                        if (isPublicEventEndpoint)
                        {
                            operation.Security.Add(
                                new OpenApiSecurityRequirement()
                            );
                        }
                    }

                    return Task.CompletedTask;
                });
        });

        return services;
    }
}