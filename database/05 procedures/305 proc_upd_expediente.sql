SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_upd_expediente]
(
    @expediente_id INT,
    @estatus_id TINYINT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    UPDATE 
        [dbo].[sisejucp_cnt_adm_expediente] 
    SET
        [cnt_cat_estatus_expediente_id] = @estatus_id,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [id] = @expediente_id;

END
