SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_pantalla] (
	[gbl_adm_modulo_id],
	[nombre],
	[descripcion],
	[ico],
	[path],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	(1, 'Perfiles', 'Administración de perfiles de acceso al sistema.', 'bi-person-badge-fill', '/profiles', 0, GETDATE(), 1),
	(1, 'Usuarios', 'Administración de personal con acceso al sistema.', 'bi-person-fill', '/users', 0, GETDATE(), 1),
	(2, 'Contencioso', '', 'bi-file-earmark-text-fill', '/litigations', 0, GETDATE(), 1),
	(2, 'Corporativo', '', 'bi-buildings-fill', '/corporates', 0, GETDATE(), 1),
	(2, 'Consultivo', '', 'bi-person-fill-exclamation', '/advisories', 0, GETDATE(), 1);
GO
