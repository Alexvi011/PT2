// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.DirectoryServices.Protocols;
using System.Net;
using Application.Abstractions.Providers;
using Domain.Models.User;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Implementations.Providers;

internal sealed class LdapProvider(IOptions<LdapSetup> options) : ILdapProvider
{
    private readonly LdapSetup _setup = options.Value;

    public bool IsUserAuthenticated(string username, string password)
    {
        using LdapConnection? connection = CanConnect(username, password);

        return connection is not null;
    }

    public ViUserDetail? GetUserInfo(int userId)
    {
        string searchFilter = $"(&(title={userId})(memberOf={_setup.MemberOf}))";

        using LdapConnection? connection = CanConnect(_setup.User, _setup.Password);

        if (connection is null)
            return null;

        string[] attributes = ["cn", "userPrincipalName", "st", "givenname", "samaccountname",
            "description", "telephonenumber", "department", "displayname", "name", "mail", "givenName", "sn",
            "memberOf"];

        SearchRequest request = new(_setup.SearchBase, searchFilter, SearchScope.Base, attributes);

        SearchResponse response = (SearchResponse)connection.SendRequest(request);

        if (response.Entries.Count == 0)
        {
            return null;
        }

        return new ViUserDetail();
    }

    private LdapConnection? CanConnect(string username, string password)
    {
        LdapDirectoryIdentifier identifier = new(_setup.Host, _setup.Port);

        LdapConnection connection = new(identifier);

        connection.AuthType = AuthType.Basic;
        connection.Timeout = TimeSpan.FromSeconds(_setup.Timeout);

        NetworkCredential credential = new($"{username}@{_setup.Domain}", password);

        try
        {
            connection.Bind(credential);

            return connection;
        }
        catch
        {
            return null;
        }
    }
}
