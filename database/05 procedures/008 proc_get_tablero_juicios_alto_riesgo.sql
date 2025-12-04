SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_tablero_juicios_alto_riesgo]

AS BEGIN

    WITH 
		p AS ( -- TOTAL PASIVO CONTINGENTE
			SELECT
				ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS 'row_number',
				[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'total_materia',
				COUNT(e.[cnt_cat_materia_id]) AS 'total_cantidad',
				ISNULL(SUM(i.[monto]), 0.0) AS 'total_monto'
			FROM
				[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
				LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
			WHERE
				e.[cnt_cat_clasificacion_id] = 2
				AND e.[cnt_cat_estatus_expediente_id] = 1
			GROUP BY
				e.[cnt_cat_materia_id]
		), r AS ( -- ALTO RIESGO
			SELECT 
				ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS 'row_number',
				[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'riesgo_materia',
				COUNT(e.[cnt_cat_materia_id]) AS 'riesgo_cantidad',
				ISNULL(SUM(i.[monto]), 0.0) AS 'riesgo_monto'
			FROM
				[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
				LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
			WHERE
				e.[cnt_cat_clasificacion_id] = 2
				AND e.[cnt_cat_estatus_expediente_id] = 1
				AND ISNULL(i.[cnt_cat_riesgo_id], 1) = 2
			GROUP BY
				e.[cnt_cat_materia_id]
		)
		SELECT
			p.[total_materia] AS 'Subject',	
			p.[total_cantidad] AS 'SubtotalQuantity',
			p.[total_monto] AS 'SubtotalAmount',
			ISNULL(r.[riesgo_cantidad], 0) AS 'HighRiskQuantity',
			ISNULL(r.[riesgo_monto], 0.0) AS 'HighRiskAmount',
			CASE 
				WHEN p.[total_cantidad] = 0 THEN 0
				ELSE CAST(ISNULL(r.[riesgo_cantidad], 0) * 1.0 / p.[total_cantidad] AS DECIMAL(7,4))
			END AS 'HighRiskPercentage'
		FROM
			p
			LEFT JOIN r ON (p.[row_number] = r.[row_number]);
        
END
