SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_tipo_administracion] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
	('Contrataciones públicas', '', 1),
	('Procedimientos administrativos', '', 1);
GO
