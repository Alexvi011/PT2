SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_informacion_general_por_id]
(
    @instrumento_id INT
) 
AS BEGIN
        
    SELECT 
        [id] AS 'Id',
        [nombre_instrumento] AS 'InstrumentName',
        [fecha_firma] AS 'DateSignature',
        [vigencia_inicial] AS 'InitialValidity',
        [vigencia_final] AS 'FinalValidity',
        [finalizacion_anticipada] AS 'EarlyTermination',
        [fecha_finalizacion] AS 'EndDate',
        [crp_cat_tipo_instrumento_id] AS 'InstrumentTypeId',
        [dbo].[func_get_nombre_de_tipo_de_instrumento]([crp_cat_tipo_instrumento_id]) AS 'InstrumentType'  
    FROM 
        [dbo].[sisejucp_crp_adm_informacion_general] WITH(NOLOCK)
    WHERE
        [crp_adm_instrumento_juridico_id] = @instrumento_id
        AND [gbl_cat_estatus_id] != 3;       
END