SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_del_instrumento]
(
    @instrumento_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    UPDATE 
        [dbo].[sisejucp_crp_adm_instrumento_juridico]
    SET
        [gbl_cat_estatus_id] = 3,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [id] = @instrumento_id;

END