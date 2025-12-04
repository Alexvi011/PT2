SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_instrumento_por_id]
(
    @instrumento_id INT
) 
AS BEGIN
        
    SELECT 
        [id] AS 'Id',
        [nombre] AS 'Name',
        [apellido_paterno] AS 'PaternalSurname',
        [apellido_materno] AS 'MaternalSurname',
        [persona_moral] AS 'MoralityPerson',
        [razon_social] AS 'SocialReason',
        [fecha] AS 'RequestDate',
        [archivo_evidencia] AS 'Evidence',
        [crp_cat_medio_solicitud_id] AS 'communicationTypeId',
        dbo.fuc_get_nombre_de_medio_de_solicitud([crp_cat_medio_solicitud_id]) AS 'communicationType'
    FROM 
        [dbo].[sisejucp_crp_adm_instrumento_juridico] WITH(NOLOCK)
    WHERE
        [id] = @instrumento_id
        AND [gbl_cat_estatus_id] != 3;
        
END