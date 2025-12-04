SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_dropdown_usuarios]

AS BEGIN

    SELECT
        u.[id] AS 'Key',
        [dbo].[func_get_nombre_de_persona] (u.[gbl_adm_persona_id]) AS 'Value'
    FROM
        [dbo].[sisejucp_gbl_adm_usuario] u WITH(NOLOCK)
    WHERE
        u.[gbl_cat_estatus_id] = 1;
        
END
