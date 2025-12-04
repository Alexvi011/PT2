SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_upd_usuario]
(
    @usuario_id INT,
    @perfil_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    UPDATE 
        [dbo].[sisejucp_gbl_adm_usuario] 
    SET 
        [gbl_adm_perfil_id] = @perfil_id,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [id] = @usuario_id;  
END
