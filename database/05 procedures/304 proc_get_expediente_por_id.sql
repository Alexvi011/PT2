SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_expediente_por_id]
(
    @expediente_id INT
) 
AS BEGIN
        
    SELECT        
        e.[expediente_id] AS 'Id',
        e.[expediente_alias] AS 'Alias',
        e.[clasificacion_id] AS 'ClasificationId',
        e.[clasificacion_nombre] AS 'Clasification',
        e.[materia_Id] AS 'SubjectId',
        e.[materia_nombre] AS 'Subject',
        e.[administracion_id] AS 'AdministrationId',
        e.[administracion_nombre] AS 'Administration',
        e.[estado_id] AS 'StatusId',
        e.[estado_nombre] AS 'Status',
        e.[expediente_fecha_modificacion] AS 'UpdatedAt'
    FROM
        [dbo].[sisejucp_cnt_vw_expediente] e WITH(NOLOCK)
    WHERE
        e.[expediente_id] = @expediente_id
        AND e.[estatus_id] != 3;
        
END
