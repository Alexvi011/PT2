// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Security.Claims;

namespace Domain.Models.Session;

public class ViSession
{
    private readonly IDictionary<object, object?>? _claims;

    public int UserId { get; }

    public string UserName { get; } = string.Empty;

    public int ProfileId { get; }

    public string ProfileName { get; } = string.Empty;

    public ViSession() { }

    public ViSession(IDictionary<object, object?> claims)
    {
        _claims = claims;

        UserId = GetValue(nameof(UserId), 0);
        UserName = GetValue(nameof(UserName), string.Empty);
        ProfileId = GetValue(nameof(ProfileId), 0);
        ProfileName = GetValue(nameof(ProfileName), string.Empty);
    }

    public Claim[] ToClaim()
    {
        return
        [
            new Claim(nameof(UserId), UserId.ToString(), ClaimValueTypes.Integer64),
            new Claim(nameof(UserName), UserName),
            new Claim(nameof(ProfileId), ProfileId.ToString(), ClaimValueTypes.Integer64),
            new Claim(nameof(ProfileName), ProfileName),
        ];
    }

    private T GetValue<T>(string key, T defaultValue = default!)
    {
        if (_claims is null || !_claims.TryGetValue(key, out object? value) || value is null)
            return defaultValue;

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }
}
