SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_perfiles]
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
        [nombre] NVARCHAR(50),
        [descripcion] NVARCHAR(150)
    );

    INSERT INTO 
        @tablaTemporal
    SELECT
        ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @ordenamiento = 'name_ascending' THEN p.[nombre] END ASC,
		    CASE WHEN @ordenamiento = 'name_descending' THEN p.[nombre] END DESC,
		    CASE WHEN @ordenamiento = 'description_ascending' THEN p.[descripcion] END ASC,
		    CASE WHEN @ordenamiento = 'description_descending' THEN p.[descripcion] END DESC,
            CASE WHEN @ordenamiento = '' THEN p.[modificado_el] END DESC
        ),
        p.[id],
        p.[nombre],
        p.[descripcion]
    FROM
        [dbo].[sisejucp_gbl_adm_perfil] p WITH(NOLOCK)
    WHERE
        (@busqueda = '' 
            OR p.[nombre] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
            OR p.[descripcion] COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
        )
        AND p.[gbl_cat_estatus_id] != 3;

    SELECT @total_registros = (SELECT COUNT(temp.[id]) FROM @tablaTemporal temp);;

    SELECT
        temp.[id] AS 'Id',
        temp.[nombre] AS 'Name',
        temp.[descripcion] AS 'Description'
    FROM
        @tablaTemporal temp
    WHERE 
        (@paginar = 0 
            OR ([secuencial] > (@pagina_numero - 1) * @pagina_largo 
                AND [secuencial] <= @pagina_numero * @pagina_largo)
        );
        
END
