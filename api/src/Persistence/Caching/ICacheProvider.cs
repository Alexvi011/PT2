// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Persistence.Caching;

internal interface ICacheProvider
{
    T? GetData<T>(string key);

    void SetData<T>(string key, T data, int expiration);

    string GetKey(string entity, string action, params object[] filters);
}
