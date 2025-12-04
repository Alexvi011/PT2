SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_usuario_por_id]
(
    @usuario_id INT
) 
AS BEGIN

    SELECT
        u.[usuario_id] AS 'Id',
        u.[persona_numero_empleado] AS 'Employee',
        u.[unidad_administrativa_nombre] AS 'Dependency',
        u.[unidad_administrativa_id] AS 'DependencyId',
        u.[persona_nombre_completo] AS 'Fullname',
        u.[username] AS 'Username',
        u.[perfil_nombre] AS 'Profile',
        u.[perfil_id] AS 'ProfileId'
    FROM
        [dbo].[sisejucp_gbl_vw_usuario] u WITH(NOLOCK)
    WHERE
        u.[usuario_id] = @usuario_id
        AND u.[estatus_id] != 3;    
        
END
