SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_persona] (
	[numero_empleado],
	[nombre],
	[apellido_paterno],
	[apellido_materno],
	[telefono],
	[correo_electronico],
	[gbl_cat_unidad_administrativa_id],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	(0, 'Bogar', 'Flores', '', '5512345678', 'bogar.flores@infotec.mx', 2, 0, GETDATE(), 1),
	(0, 'Antonio', 'Juárez', '', '5512345678', 'antonio.juarez@infotec.mx', 2, 0, GETDATE(), 1);
GO
