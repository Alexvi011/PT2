// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Persistence.StoredProcedures;

internal static class ProcNames
{
    /// <summary>Sets the stored procedure: [dbo].[proc_login_sesion]</summary>
    internal const string SessionLogIn = "[dbo].[proc_login_sesion]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_home_menu]</summary>
    internal const string HomeGetMenu = "[dbo].[proc_get_home_menu]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_home_permisos]</summary>
    internal const string HomeGetPermissions = "[dbo].[proc_get_home_permisos]";

    /// <summary>Sets the stored procedure: [dbo].[proc_val_acceso_a_funcionalidad]</summary>
    internal const string AccessIsFeatureAllowed = "[dbo].[proc_val_acceso_a_funcionalidad]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_accesos_del_sistema]</summary>
    internal const string AccessGetItems = "[dbo].[proc_get_accesos_del_sistema]";

    #region profiles

    /// <summary>Sets the stored procedure: [dbo].[proc_get_perfiles]</summary>
    internal const string ProfileGetRecords = "[dbo].[proc_get_perfiles]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_perfil_por_id]</summary>
    internal const string ProfileGetRecord = "[dbo].[proc_get_perfil_por_id]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_perfil]</summary>
    internal const string ProfileCreateRecord = "[dbo].[proc_ins_perfil]";

    /// <summary>Sets the stored procedure: [dbo].[proc_upd_perfil]</summary>
    internal const string ProfileUpdateRecord = "[dbo].[proc_upd_perfil]";

    /// <summary>Sets the stored procedure: [dbo].[proc_del_perfil]</summary>
    internal const string ProfileDeleteRecord = "[dbo].[proc_del_perfil]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_dropdown_perfiles]</summary>
    internal const string ProfileDropdown = "[dbo].[proc_get_dropdown_perfiles]";

    /// <summary>Sets the stored procedure: [dbo].[proc_val_perfil_en_uso]</summary>
    internal const string ProfileIsInUse = "[dbo].[proc_val_perfil_en_uso]";

    /// <summary>Sets the stored procedure: [dbo].[proc_val_perfil_nombre_en_uso]</summary>
    internal const string ProfileIsNameInUse = "[dbo].[proc_val_perfil_nombre_en_uso]";

    #endregion

    #region users

    /// <summary>Sets the stored procedure: [dbo].[proc_get_usuarios]</summary>
    internal const string UserGetRecords = "[dbo].[proc_get_usuarios]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_usuario_por_id]</summary>
    internal const string UserGetRecord = "[dbo].[proc_get_usuario_por_id]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_usuario]</summary>
    internal const string UserCreateRecord = "[dbo].[proc_ins_usuario]";

    /// <summary>Sets the stored procedure: [dbo].[proc_upd_usuario]</summary>
    internal const string UserUpdateRecord = "[dbo].[proc_upd_usuario]";

    /// <summary>Sets the stored procedure: [dbo].[proc_del_usuario]</summary>
    internal const string UserDeleteRecord = "[dbo].[proc_del_usuario]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_dropdown_usuarios]</summary>
    internal const string UserDropdown = "[dbo].[proc_get_dropdown_usuarios]";

    /// <summary>Sets the stored procedure: [dbo].[proc_val_usuario_username_en_uso]</summary>
    internal const string UserIsUsernameInUse = "[dbo].[proc_val_usuario_username_en_uso]";

    #endregion

    #region litigation

    /// <summary>Sets the stored procedure: [dbo].[proc_get_expedientes]</summary>
    internal const string LitigationGetRecords = "[dbo].[proc_get_expedientes]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_expediente]</summary>
    internal const string LitigationCreateRecord = "[dbo].[proc_ins_expediente]";

    /// <summary>Sets the stored procedure: [dbo].[proc_del_expediente]</summary>
    internal const string LitigationDeleteRecord = "[dbo].[proc_del_expediente]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_expediente_por_id]</summary>
    internal const string LitigationGetRecord = "[dbo].[proc_get_expediente_por_id]";

    /// <summary>Sets the stored procedure: [dbo].[proc_upd_expediente]</summary>
    internal const string LitigationUpdateRecord = "[dbo].[proc_upd_expediente]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_identificacion_por_id]</summary>
    internal const string LitigationGetIdentificationRecord = "[dbo].[proc_get_identificacion_por_id]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_identificacion]</summary>
    internal const string LitigationCreateIdentificationRecord = "[dbo].[proc_ins_identificacion]";

    /// <summary>Sets the stored procedure: [dbo].[proc_upd_identificacion]</summary>
    internal const string LitigationUpdateIdentificationRecord = "[dbo].[proc_upd_identificacion]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_medios_de_impugnacion]</summary>
    internal const string LitigationGetRemediesRecords = "[dbo].[proc_get_medios_de_impugnacion]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_medio_de_impugnacion]</summary>
    internal const string LitigationCreateRemedyRecord = "[dbo].[proc_ins_medio_de_impugnacion]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_tablero_juicios_totales]</summary>
    internal const string LitigationGetTotalDashboard = "[dbo].[proc_get_tablero_juicios_totales]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_tablero_juicios_alto_riesgo]</summary>
    internal const string LitigationGetHighRiskDashboard = "[dbo].[proc_get_tablero_juicios_alto_riesgo]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_tablero_juicios_cuentas_por_cobrar]</summary>
    internal const string LitigationGetAccountsReceivableDashboard = "[dbo].[proc_get_tablero_juicios_cuentas_por_cobrar]";

    #endregion

    #region instrument

    /// <summary>Sets the stored procedure: [dbo].[proc_get_instrumentos]</summary>
    internal const string InstrumentGetRecords = "[dbo].[proc_get_instrumentos]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_instrumentos]</summary>
    internal const string InstrumentCreateRecord = "[dbo].[proc_ins_instrumento]";

    /// <summary>Sets the stored procedure: [dbo].[proc_del_instrumentos]</summary>
    internal const string InstrumentDeleteRecord = "[dbo].[proc_del_instrumento]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_instrumento_por_id]</summary>
    internal const string InstrumentGetRecord = "[dbo].[proc_get_instrumento_por_id]";

    /// <summary>Sets the stored procedure: [dbo].[proc_ins_informacion_general]</summary>
    internal const string InstrumentCreateGeneralInformationRecord = "[dbo].[proc_ins_informacion_general]";

    /// <summary>Sets the stored procedure: [dbo].[proc_get_informacion_general_por_id]</summary>
    internal const string InstrumentGetGeneralInformationRecord = "[dbo].[proc_get_informacion_general_por_id]";
    #endregion
}
