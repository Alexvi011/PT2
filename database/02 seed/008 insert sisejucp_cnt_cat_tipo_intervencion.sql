SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_tipo_intervencion] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
	('Conciliación', '', 1),
	('Incoformidad', '', 1),
	('Penas o deductivas', '', 1),
	('Rescisión', '', 1),
	('Saldo a favor', '', 1),
	('Terminación', '', 1),
	('Otro', '', 1);
GO
