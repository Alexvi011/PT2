// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Persistence.StoredProcedures;

internal static class ProcParams
{
    /// <summary>Search for a similar translated string to: @total_registros</summary>
    internal static string TotalRecords => "@total_registros";

    /// <summary>Search for a similar translated string to: @modificado_por</summary>
    internal static string UserActionId => "@modificado_por";

    /// <summary>Search for a similar translated string to: @usuario_id</summary>
    internal static string UserId => "@usuario_id";

    /// <summary>Search for a similar translated string to: @username</summary>
    internal static string Username => "@username";

    /// <summary>Search for a similar translated string to: @perfil_id</summary>
    internal static string ProfileId => "@perfil_id";

    /// <summary>Search for a similar translated string to: @nombre</summary>
    internal static string Name => "@nombre";

    /// <summary>Search for a similar translated string to: @descripcion</summary>
    internal static string Description => "@descripcion";

    /// <summary>Search for a similar translated string to: @json_form</summary>
    internal static string JsonForm => "@json_form";

    /// <summary>Search for a similar translated string to: @busqueda</summary>
    internal static string Search => "@busqueda";

    /// <summary>Search for a similar translated string to: @pagina_numero</summary>
    internal static string PageNumber => "@pagina_numero";

    /// <summary>Search for a similar translated string to: @pagina_largo</summary>
    internal static string PageSize => "@pagina_largo";

    /// <summary>Search for a similar translated string to: @ordenamiento</summary>
    internal static string Sorting => "@ordenamiento";

    /// <summary>Search for a similar translated string to: @paginar</summary>
    internal static string Paging => "@paginar";

    /// <summary>Search for a similar translated string to: @pantalla_id</summary>
    internal static string ScreenId => "@pantalla_id";

    /// <summary>Search for a similar translated string to: @funcion_id</summary>
    internal static string FunctionId => "@funcion_id";

    /// <summary>Search for a similar translated string to: @numero_empleado</summary>
    internal static string EmployeeNumber => "@numero_empleado";

    /// <summary>Search for a similar translated string to: @dependencia_id</summary>
    internal static string DependencyId => "@dependencia_id";

    /// <summary>Search for a similar translated string to: @apellido_paterno</summary>
    internal static string Paternal => "@apellido_paterno";

    /// <summary>Search for a similar translated string to: @apellido_materno</summary>
    internal static string Maternal => "@apellido_materno";

    /// <summary>Search for a similar translated string to: @expediente_id</summary>
    internal static string LitigationId => "@expediente_id";

    /// <summary>Search for a similar translated string to: @clasificacion_id</summary>
    internal static string ClasificationId => "@clasificacion_id";

    /// <summary>Search for a similar translated string to: @materia_id</summary>
    internal static string SubjectId => "@materia_id";

    /// <summary>Search for a similar translated string to: @administracion_id</summary>
    internal static string AdministrationId => "@administracion_id";

    /// <summary>Search for a similar translated string to: @instrumento_id</summary>
    internal static string InstrumentId => "@instrumento_id";

    /// <summary>Search for a similar translated string to: @persona_moral</summary>
    internal static string MoralityPerson => "@persona_moral";

    /// <summary>Search for a similar translated string to: @razon_social</summary>
    internal static string SocialReason => "@razon_social";

    /// <summary>Search for a similar translated string to: @fecha</summary>
    internal static string Date => "@fecha";

    /// <summary>Search for a similar translated string to: @medio_solicitud_id</summary>
    internal static string CommunicationTypeId => "@medio_solicitud_id";

    /// <summary>Search for a similar translated string to: @alias</summary>
    internal static string Alias => "@alias";

    /// <summary>Search for a similar translated string to: @estatus_id</summary>
    internal static string StatusId => "@estatus_id";

    /// <summary>Search for a similar translated string to: @tipo_persona_id</summary>
    internal static string PersonTypeId => "@tipo_persona_id";

    /// <summary>Search for a similar translated string to: @area_requirente_id</summary>
    internal static string RequestingAreaId => "@area_requirente_id";

    /// <summary>Search for a similar translated string to: @numero</summary>
    internal static string Number => "@numero";

    /// <summary>Search for a similar translated string to: @monto</summary>
    internal static string Amount => "@monto";

    /// <summary>Search for a similar translated string to: @monto_maximo</summary>
    internal static string MaxAmount => "@monto_maximo";

    /// <summary>Search for a similar translated string to: @riesgo_id</summary>
    internal static string RiskId => "@riesgo_id";

    /// <summary>Search for a similar translated string to: @vigencia_inicial</summary>
    internal static string ValidFrom => "@vigencia_inicial";

    /// <summary>Search for a similar translated string to: @vigencia_final</summary>
    internal static string ValidTo => "@vigencia_final";

    /// <summary>Search for a similar translated string to: @objeto</summary>
    internal static string Purpose => "@objeto";

    /// <summary>Search for a similar translated string to: @tiene_convenio</summary>
    internal static string HasAgreement => "@tiene_convenio";

    /// <summary>Search for a similar translated string to: @desc_convenio</summary>
    internal static string Agreement => "@desc_convenio";

    /// <summary>Search for a similar translated string to: @autoridad</summary>
    internal static string Authority => "@autoridad";

    /// <summary>Search for a similar translated string to: @tipo_contrato_id</summary>
    internal static string ContractTypeId => "@tipo_contrato_id";

    /// <summary>Search for a similar translated string to: @tipo_intervencion_id</summary>
    internal static string InterventionTypeId => "@tipo_intervencion_id";

    /// <summary>Search for a similar translated string to: @persona_fiscal_id</summary>
    internal static string TaxEntityId => "@persona_fiscal_id";

    /// <summary>Search for a similar translated string to: @abogado_id</summary>
    internal static string ResponsibleId => "@abogado_id";

    /// <summary>Search for a similar translated string to: @identificacion_id</summary>
    internal static string IdentificationId => "@identificacion_id";

    /// <summary>Search for a similar translated string to: @nombre_instrumento</summary>
    internal static string InstrumentName => "@nombre_instrumento";

    /// <summary>Search for a similar translated string to: @fecha_firma</summary>
    internal static string DateSignature => "@fecha_firma";

    /// <summary>Search for a similar translated string to: @vigencia_inicial</summary>
    internal static string InitialValidity => "@vigencia_inicial";

    /// <summary>Search for a similar translated string to: @vigencia_final</summary>
    internal static string FinalValidity => "@vigencia_final";

    /// <summary>Search for a similar translated string to: @finalizacion_anticipada</summary>
    internal static string EarlyTermination => "@finalizacion_anticipada";

    /// <summary>Search for a similar translated string to: @fecha_finalizacion</summary>
    internal static string EndDate => "@fecha_finalizacion";

    /// <summary>Search for a similar translated string to: @tipo_instrumento_id</summary>
    internal static string InstrumentTypeId => "@tipo_instrumento_id";

    /// <summary>Search for a similar translated string to: @recurso</summary>
    internal static string Appeal => "@recurso";

    /// <summary>Search for a similar translated string to: @autoridad_judicial_id</summary>
    internal static string JudicialAuthorityId => "@autoridad_judicial_id";

    /// <summary>Search for a similar translated string to: @estado_procesal</summary>
    internal static string ProceduralStatus => "@estado_procesal";

    /// <summary>Search for a similar translated string to: @fecha_resolucion</summary>
    internal static string ResolutionDate => "@fecha_resolucion";
}
