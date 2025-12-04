SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_upd_perfil]
(
    @perfil_id INT,
    @nombre NVARCHAR(50),
    @descripcion NVARCHAR(150),
    @json_form NVARCHAR(MAX),
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    UPDATE 
        [dbo].[sisejucp_gbl_adm_perfil] 
    SET
        [nombre] = @nombre,
        [descripcion] = @descripcion,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [id] = @perfil_id;

    DECLARE @accesos TABLE ([PantallaId] TINYINT, [FuncionId] TINYINT);

	INSERT INTO @accesos (
		[PantallaId]
		, [FuncionId]
	) SELECT
		[ScreenId]
		, [FunctionId]
	FROM
        OPENJSON (@json_form) WITH (
            [ScreenId] TINYINT,
            [FunctionId] TINYINT
        );

	DECLARE @registros TABLE (
		[Id] BIGINT
		, [PantallaId] SMALLINT
		, [FuncionId] SMALLINT
	);

    INSERT INTO @registros (
		[Id]
		, [PantallaId]
		, [FuncionId]
	) SELECT
		ISNULL(
			(SELECT 
				a.[id] 
			FROM 
				[dbo].[sisejucp_gbl_ope_acceso] a WITH(NOLOCK) 
			WHERE
				a.[gbl_adm_perfil_id] = @perfil_id
				AND a.[gbl_adm_pantalla_id] = ac.[PantallaId]
				AND a.[gbl_adm_funcion_id] = ac.[FuncionId])
			, 0)
		, ac.[PantallaId]
		, ac.[FuncionId]
	FROM
		@accesos ac;

	-- Eliminación de accesos
	UPDATE
		[dbo].[sisejucp_gbl_ope_acceso]
	SET
		[modificado_por] = @modificado_por
		, [modificado_el] = @modificado_el
		, [gbl_cat_estatus_id] = 3
	WHERE
		[gbl_adm_perfil_id] = @perfil_id
		AND [id] NOT IN (
			SELECT temp.[Id] FROM @registros temp WHERE temp.[Id] != 0
		);

	-- Reactivación de accesos
	UPDATE
		[dbo].[sisejucp_gbl_ope_acceso]
	SET
		[modificado_por] = @modificado_por
		, [modificado_el] = @modificado_el
		, [gbl_cat_estatus_id] = 1
	WHERE
		[gbl_adm_perfil_id] = @perfil_id
		AND [id] IN (
			SELECT temp.[Id] FROM @registros temp WHERE temp.[Id] != 0
		);

	-- Creación de nuevos accesos
	INSERT INTO [dbo].[sisejucp_gbl_ope_acceso] (
        [gbl_adm_perfil_id],
        [gbl_adm_pantalla_id],
        [gbl_adm_funcion_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) SELECT DISTINCT
        @perfil_id,
        temp.[PantallaId],
        temp.[FuncionId],
        @modificado_por,
        @modificado_el,
        1
    FROM
		@registros temp
	WHERE
		temp.[Id] = 0;   
        
END
