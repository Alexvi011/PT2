// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Presentation.Endpoints;

internal static class Routing
{
    public const string PolicyNameByIp = "Fixed_By_Ip";

    public const string PolicyNameByUser = "Fixed_By_User";

    public const string TokenJwtHeaderName = "Auth-Token";

    #region controller names

    public const string SessionControllerName = "session";

    public const string HomeControllerName = "home";

    public const string ProfileControllerName = "profiles";

    public const string UserControllerName = "users";

    public const string LitigationControllerName = "litigations";

    public const string InstrumentControllerName = "instruments";

    #endregion

    #region controller routes

    private const string BaseRoute = "api/v{version:apiVersion}";

    public const string SessionControllerRoute = $"{BaseRoute}/{SessionControllerName}";

    public const string HomeControllerRoute = $"{BaseRoute}/{HomeControllerName}";

    public const string ProfileControllerRoute = $"{BaseRoute}/{ProfileControllerName}";

    public const string UserControllerRoute = $"{BaseRoute}/{UserControllerName}";

    public const string LitigationControllerRoute = $"{BaseRoute}/{LitigationControllerName}";

    public const string InstrumentControllerRoute = $"{BaseRoute}/{InstrumentControllerName}";

    #endregion

    #region controller summary

    public const string SessionControllerDescription = "Controlador para el control de la sesión en el sistema.";

    public const string HomeControllerDescription = "Controlador para la configuración inicial dentro del sistema.";

    public const string ProfileControllerDescription = "Controlador para la administración de perfiles del sistema.";

    public const string UserControllerDescription = "Controlador para la administración de usuarios del sistema.";

    public const string LitigationControllerDescription = "Controlador para la administración de expedientes de lo Contencioso.";

    public const string InstrumentControllerDescription = "Controlador para la administración de instrumentos jurídicos.";

    #endregion
}
