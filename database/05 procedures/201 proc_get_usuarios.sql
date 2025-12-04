SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_usuarios]
(
    @busqueda NVARCHAR(50),
    @ordenamiento NVARCHAR(100),
    @pagina_numero TINYINT,
    @pagina_largo TINYINT,
    @paginar BIT,
    @total_registros INT OUTPUT
) 
AS BEGIN

    SET NOCOUNT ON;

    DECLARE @tablaTemporal TABLE (
        [secuencial] INT,
        [id] INT,
        [numero_empleado] INT,
        [unidad_administrativa] NVARCHAR(50),
        [nombre_completo] NVARCHAR(262),
        [username] NVARCHAR(80),
        [perfil] NVARCHAR(50)
    );

    INSERT INTO 
        @tablaTemporal
    SELECT
        ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @ordenamiento = 'employee_ascending' THEN u.[persona_numero_empleado] END ASC,
		    CASE WHEN @ordenamiento = 'employee_descending' THEN u.[persona_numero_empleado] END DESC,
		    CASE WHEN @ordenamiento = 'dependency_ascending' THEN u.[unidad_administrativa_nombre] END ASC,
		    CASE WHEN @ordenamiento = 'dependency_descending' THEN u.[unidad_administrativa_nombre] END DESC,
		    CASE WHEN @ordenamiento = 'fullname_ascending' THEN u.[persona_nombre_completo] END ASC,
		    CASE WHEN @ordenamiento = 'fullname_descending' THEN u.[persona_nombre_completo] END DESC,
		    CASE WHEN @ordenamiento = 'username_ascending' THEN u.[username] END ASC,
		    CASE WHEN @ordenamiento = 'username_descending' THEN u.[username] END DESC,
		    CASE WHEN @ordenamiento = 'profile_ascending' THEN u.[perfil_nombre] END ASC,
		    CASE WHEN @ordenamiento = 'profile_descending' THEN u.[perfil_nombre] END DESC,
            CASE WHEN @ordenamiento = '' THEN u.[fecha_modificacion] END DESC
        ),
        u.[usuario_id],
        u.[persona_numero_empleado],
        u.[unidad_administrativa_nombre],
        u.[persona_nombre_completo],
        u.[username],
        u.[perfil_nombre]
    FROM
        [dbo].[sisejucp_gbl_vw_usuario] u WITH(NOLOCK)
    WHERE
        (@busqueda = '' 
            OR u.[persona_numero_empleado] LIKE @busqueda + '%'
            OR u.[unidad_administrativa_nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR u.[persona_nombre_completo] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR u.[username] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR u.[perfil_nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
        )
        AND u.[estatus_id] != 3;

    SELECT @total_registros = (SELECT COUNT(temp.[id]) FROM @tablaTemporal temp);;

    SELECT
        temp.[id] AS 'Id',
        temp.[numero_empleado] AS 'Employee',
        temp.[unidad_administrativa] AS 'Dependency',
        temp.[nombre_completo] AS 'Fullname',
        temp.[username] AS 'Username',
        temp.[perfil] AS 'Profile'
    FROM
        @tablaTemporal temp
    WHERE 
        (@paginar = 0 
            OR ([secuencial] > (@pagina_numero - 1) * @pagina_largo 
                AND [secuencial] <= @pagina_numero * @pagina_largo)
        );
        
END
