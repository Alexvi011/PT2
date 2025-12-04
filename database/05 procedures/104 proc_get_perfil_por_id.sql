SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_perfil_por_id]
(
    @perfil_id INT
) 
AS BEGIN

    SELECT
        p.[id] AS 'Id',
        p.[nombre] AS 'Name',
        p.[descripcion] AS 'Description'
    FROM
        [dbo].[sisejucp_gbl_adm_perfil] p WITH(NOLOCK)
    WHERE
        p.[id] = @perfil_id
        AND p.[gbl_cat_estatus_id] != 3;    
        
END
