SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_estatus_expediente] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
	('Activo', 'Expediente activo', 1),
    ('Concluido', 'Expediente concluido', 1),
    ('Cancelado', 'Expediente cancelado', 1);
GO
