WITH
t AS ( -- TOTAL
	SELECT
		ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS 'row_number',
		[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'total_materia',
		COUNT(e.[cnt_cat_materia_id]) AS 'total_cantidad',
		ISNULL(SUM(i.[monto]), 0.0) AS 'total_monto'
	FROM
		[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
		LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
	WHERE
		e.[cnt_cat_estatus_expediente_id] = 1
	GROUP BY
		e.[cnt_cat_materia_id]
), p AS ( -- PASIVO CONTINGENTE
	SELECT 
		ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS 'row_number',
		[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'pasivo_materia',
		COUNT(e.[cnt_cat_materia_id]) AS 'pasivo_cantidad',
		ISNULL(SUM(i.[monto]), 0.0) AS 'pasivo_monto'
	FROM
		[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
		LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
	WHERE
		e.[cnt_cat_clasificacion_id] = 2
		AND e.[cnt_cat_estatus_expediente_id] = 1
	GROUP BY
		e.[cnt_cat_materia_id]
), c AS ( -- CUENTAS POR COBRAR
	SELECT 
		ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS 'row_number',
		[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'cuentas_materia',
		COUNT(e.[cnt_cat_materia_id]) AS 'cuentas_cantidad',
		ISNULL(SUM(i.[monto]), 0.0) AS 'cuentas_monto'
	FROM
		[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK)
		LEFT JOIN [dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK) ON (e.[id] = i.[cnt_adm_expediente_id])
	WHERE
		e.[cnt_cat_clasificacion_id] = 3
		AND e.[cnt_cat_estatus_expediente_id] = 1
	GROUP BY
		e.[cnt_cat_materia_id]
)
SELECT
	t.[total_materia] AS 'Subject',
	t.[total_cantidad] AS 'SubtotalQuantity',
	t.[total_monto] AS 'SubtotalAmount',
	p.[pasivo_cantidad] AS 'ContingentQuantity',
	p.[pasivo_monto] AS 'ContingentAmount',
	c.[cuentas_cantidad] AS 'AccountsQuantity',
	c.[cuentas_monto] AS 'AccountsAmount'
FROM
	t
	JOIN p ON (t.[row_number] = p.[row_number])
	JOIN c ON (t.[row_number] = c.[row_number]);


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


-- CUENTAS POR COBRAR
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

		