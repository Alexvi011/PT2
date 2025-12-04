// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Settings.Docs;

internal sealed class SwaggerVersionDeprecatedFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        MethodInfo? action = context.MethodInfo;

        ObsoleteAttribute? obsolete = action.GetCustomAttribute<ObsoleteAttribute>();

        if (obsolete is null)
            return;

        operation.Deprecated = true;
        operation.Description = obsolete.Message;
    }
}
