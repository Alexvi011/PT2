// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Persistence.Context.Abstractions;
using Persistence.StoredProcedures;
using Persistence.StoredProcedures.Models.Access;
using Persistence.StoredProcedures.Models.Home;
using Persistence.StoredProcedures.Models.Instrument;
using Persistence.StoredProcedures.Models.Litigation;
using Persistence.StoredProcedures.Models.Profile;
using Persistence.StoredProcedures.Models.Session;
using Persistence.StoredProcedures.Models.User;

namespace Persistence.Context.Implementations;

internal class ProcFactory
{
    public static IProcBuilder Create(int userActionId, string procedureName, params object[] values)
    {
        return procedureName switch
        {
            ProcNames.SessionLogIn => new SessionProcedures(procedureName, values),

            ProcNames.HomeGetMenu or
                ProcNames.HomeGetPermissions => new HomeProcedures(procedureName, values),

            ProcNames.ProfileGetRecords or
                ProcNames.ProfileGetRecord or
                ProcNames.ProfileCreateRecord or
                ProcNames.ProfileUpdateRecord or
                ProcNames.ProfileDeleteRecord or
                ProcNames.ProfileDropdown or
                ProcNames.ProfileIsInUse or
                ProcNames.ProfileIsNameInUse => new ProfileProcedures(userActionId, procedureName, values),

            ProcNames.AccessGetItems or
                ProcNames.AccessIsFeatureAllowed => new AccessProcedures(procedureName, values),

            ProcNames.UserGetRecords or
                ProcNames.UserGetRecord or
                ProcNames.UserCreateRecord or
                ProcNames.UserUpdateRecord or
                ProcNames.UserDeleteRecord or
                ProcNames.UserDropdown or
                ProcNames.UserIsUsernameInUse => new UserProcedures(userActionId, procedureName, values),

            ProcNames.LitigationGetRecords or
                ProcNames.LitigationCreateRecord or
                ProcNames.LitigationDeleteRecord or
                ProcNames.LitigationGetRecord or
                ProcNames.LitigationUpdateRecord or
                ProcNames.LitigationGetIdentificationRecord or
                ProcNames.LitigationCreateIdentificationRecord or
                ProcNames.LitigationUpdateIdentificationRecord or
                ProcNames.LitigationGetRemediesRecords or
                ProcNames.LitigationCreateRemedyRecord or
                ProcNames.LitigationGetTotalDashboard or
                ProcNames.LitigationGetHighRiskDashboard or
                ProcNames.LitigationGetAccountsReceivableDashboard => new LitigationProcedures(userActionId, procedureName, values),

            ProcNames.InstrumentGetRecords or
                ProcNames.InstrumentCreateRecord or
                ProcNames.InstrumentDeleteRecord or
                ProcNames.InstrumentGetRecord or
                ProcNames.InstrumentCreateGeneralInformationRecord or
                ProcNames.InstrumentGetGeneralInformationRecord => new InstrumentProcedures(userActionId, procedureName, values),

            _ => throw new NotSupportedException($"Procedure {procedureName} is not supported.")
        };
    }
}
