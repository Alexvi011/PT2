SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_resolucion] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
	('Conciliación', '', 1),
	('Sin conciliación', '', 1),
	('Convenio', '', 1),
	('Rescisión', '', 1),
	('No rescindir', '', 1),
	('Nulidad', '', 1),
	('Reposición', '', 1),
	('Requerimiento de pago', '', 1),
	('Terminación', '', 1),
	('Validez', '', 1),
	('Otro', '', 1);
GO
