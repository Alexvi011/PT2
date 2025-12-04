SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_del_expediente]
(
    @expediente_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    UPDATE 
        [dbo].[sisejucp_cnt_adm_expediente] 
    SET
        [gbl_cat_estatus_id] = 3,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [id] = @expediente_id;

END
