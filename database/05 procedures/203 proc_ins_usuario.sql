SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_usuario]
(
    @numero_empleado INT,
    @dependencia_id TINYINT,
    @nombre NVARCHAR(100),
    @apellino_paterno NVARCHAR(80),
    @apellino_materno NVARCHAR(80),
    @username NVARCHAR(80),
    @perfil_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    INSERT INTO [dbo].[sisejucp_gbl_adm_persona] (
        [numero_empleado],
        [nombre],
        [apellido_paterno],
        [apellido_materno],
        [telefono],
        [correo_electronico],
        [gbl_cat_unidad_administrativa_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) VALUES (
        @numero_empleado,
        @nombre,
        @apellino_paterno,
        @apellino_materno,
        '',
        '',
        @dependencia_id,
        @modificado_por,
        @modificado_el,
        1
    );

    DECLARE @persona_id INT = @@IDENTITY;

    INSERT INTO [dbo].[sisejucp_gbl_adm_usuario] (
        [gbl_adm_persona_id],
        [gbl_adm_perfil_id],
        [username],
        [intentos_bloqueo],
        [esta_bloqueado],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) VALUES (
        @persona_id,
        @perfil_id,
        @username,
        0,
        0,
        @modificado_por,
        @modificado_el,
        1
    );

    DECLARE @usuario_id INT = @@IDENTITY;

    SELECT @usuario_id;
        
END
