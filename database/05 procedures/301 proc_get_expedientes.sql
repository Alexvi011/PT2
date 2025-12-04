SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_expedientes]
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
        [alias] NVARCHAR(100),
        [clasificacion] NVARCHAR(50),
        [materia] NVARCHAR(50),
        [estado] NVARCHAR(50),
        [fecha] DATETIME2(0)
    );

    INSERT INTO 
        @tablaTemporal
    SELECT
        ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @ordenamiento = 'alias_ascending' THEN e.[expediente_alias] END ASC,
		    CASE WHEN @ordenamiento = 'alias_descending' THEN e.[expediente_alias] END DESC,
		    CASE WHEN @ordenamiento = 'clasification_ascending' THEN e.[clasificacion_nombre] END ASC,
		    CASE WHEN @ordenamiento = 'clasification_descending' THEN e.[clasificacion_nombre] END DESC,
		    CASE WHEN @ordenamiento = 'subject_ascending' THEN e.[materia_nombre] END ASC,
		    CASE WHEN @ordenamiento = 'subject_descending' THEN e.[materia_nombre] END DESC,
		    CASE WHEN @ordenamiento = 'status_ascending' THEN e.[estado_nombre] END ASC,
		    CASE WHEN @ordenamiento = 'status_descending' THEN e.[estado_nombre] END DESC,
		    CASE WHEN @ordenamiento = 'updatedat_ascending' THEN e.[expediente_fecha_modificacion] END ASC,
		    CASE WHEN @ordenamiento = 'updatedat_descending' OR @ordenamiento = '' THEN e.[expediente_fecha_modificacion] END DESC
        ),
        e.[expediente_id],
        e.[expediente_alias],
        e.[clasificacion_nombre],
        e.[materia_nombre],
        e.[estado_nombre],
        e.[expediente_fecha_modificacion]
    FROM
        [dbo].[sisejucp_cnt_vw_expediente] e WITH(NOLOCK)
    WHERE
        (@busqueda = '' 
            OR e.[expediente_alias] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR e.[clasificacion_nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR e.[materia_nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR e.[estado_nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
        )
        AND e.[estatus_id] != 3;

    SELECT @total_registros = (SELECT COUNT(temp.[id]) FROM @tablaTemporal temp);;

    SELECT
        temp.[id] AS 'Id',
        temp.[alias] AS 'Alias',
        temp.[clasificacion] AS 'Clasification',
        temp.[materia] AS 'Subject',
        temp.[estado] AS 'Status',
        temp.[fecha] AS 'UpdatedAt'
    FROM
        @tablaTemporal temp
    WHERE 
        (@paginar = 0 
            OR ([secuencial] > (@pagina_numero - 1) * @pagina_largo 
                AND [secuencial] <= @pagina_numero * @pagina_largo)
        );
        
END
