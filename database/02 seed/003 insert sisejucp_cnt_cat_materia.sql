SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_materia] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
    ('Laboral', '', 1),
	('Civil / Mercantil', '', 1),
    ('Administrativo', '', 1),
    ('Amparo', '', 1),
    ('Agrario', '', 1),
    ('Penal', '', 1);
GO
