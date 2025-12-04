SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_dropdown_perfiles]

AS BEGIN

    SELECT
        p.[id] AS 'Key',
        p.[nombre] AS 'Value'
    FROM
        [dbo].[sisejucp_gbl_adm_perfil] p WITH(NOLOCK)
    WHERE
        p.[gbl_cat_estatus_id] = 1;    
        
END
