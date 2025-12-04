SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_instrumentos]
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
        [nombre_completo] NVARCHAR(300),
        [persona_moral] NVARCHAR(10),
        [razon_social] NVARCHAR(80),
        [fecha] NVARCHAR(10)
    );

    INSERT INTO @tablaTemporal
    ([secuencial],[id],[nombre_completo],[persona_moral],[razon_social],[fecha])
    SELECT
        ROW_NUMBER() OVER (ORDER BY
		    CASE WHEN @ordenamiento = 'fullname_ascending' THEN ([nombre] + ' ' + [apellido_paterno] + ' ' + [apellido_materno]) END ASC,
		    CASE WHEN @ordenamiento = 'fullname_descending' THEN ([nombre] + ' ' + [apellido_paterno] + ' ' + [apellido_materno]) END DESC,
		    CASE WHEN @ordenamiento = 'moralPerson_ascending' THEN [persona_moral] END ASC,
		    CASE WHEN @ordenamiento = 'moralPerson_descending' THEN [persona_moral] END DESC,
		    CASE WHEN @ordenamiento = 'socialReason' THEN [razon_social] END ASC,
		    CASE WHEN @ordenamiento = 'socialReason' THEN [razon_social] END DESC,
		    CASE WHEN @ordenamiento = 'requestDate' THEN [fecha] END ASC,
		    CASE WHEN @ordenamiento = 'requestDate' THEN [fecha] END DESC,
            CASE WHEN @ordenamiento = '' THEN [modificado_el] END DESC
        ),
        [id],
        ([nombre] + ' ' + [apellido_paterno] + ' ' + [apellido_materno]) AS nombre_completo,
        (CASE WHEN [persona_moral] = 1 THEN 'Si' ELSE 'No' END) AS persona_moral,
        [razon_social],
        FORMAT ([fecha], 'dd/MM/yyyy') AS [fecha]
    FROM
        [dbo].[sisejucp_crp_adm_instrumento_juridico] WITH(NOLOCK)
    WHERE
        (@busqueda = '' 
            OR ([nombre] + ' ' + [apellido_paterno] + ' ' + [apellido_materno]) COLLATE Latin1_General_CI_AI LIKE @busqueda + '%'
        )
        AND [gbl_cat_estatus_id] != 3;

    SELECT @total_registros = (SELECT COUNT(temp.[id]) FROM @tablaTemporal temp);

    SELECT
        temp.[id] AS 'Id',
        temp.[nombre_completo] AS 'Fullname',
        temp.[persona_moral] AS 'MoralPerson',
        temp.[razon_social] AS 'SocialReason',
        temp.[fecha] AS 'RequestDate'
    FROM
        @tablaTemporal temp
    WHERE 
        (@paginar = 0 
            OR ([secuencial] > (@pagina_numero - 1) * @pagina_largo 
                AND [secuencial] <= @pagina_numero * @pagina_largo)
        );
        
END
