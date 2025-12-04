SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_clasificacion] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
	('Pasivo contingente', 'Juicios en los que existe el riesgo de que ASA sea condenado al pago de prestaciones económicas', 1),
    ('Cuentas por cobrar', 'Juicios en los que existe la probabilidad de que ASA obtenga el pago de prestaciones económicas', 1);
GO
