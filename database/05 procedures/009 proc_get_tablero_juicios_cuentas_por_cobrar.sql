SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_tablero_juicios_cuentas_por_cobrar]

AS BEGIN

    SELECT
		[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'Subject',
		COUNT(e.[cnt_cat_materia_id]) AS 'SubtotalQuantity',
		ISNULL(SUM(i.[monto]), 0.0) AS 'SubtotalAmount'
	FROM 
		[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
		LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
	WHERE 
		e.[cnt_cat_clasificacion_id] = 3
		AND e.[cnt_cat_estatus_expediente_id] = 1
	GROUP BY 
		e.[cnt_cat_materia_id];
        
END
