SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_ope_acceso] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[gbl_adm_perfil_id] INT NOT NULL,
	[gbl_adm_pantalla_id] TINYINT NOT NULL,
	[gbl_adm_funcion_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_ope_acceso_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_ope_acceso_gbl_adm_perfil] FOREIGN KEY ([gbl_adm_perfil_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_perfil] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_ope_acceso_gbl_adm_pantalla] FOREIGN KEY ([gbl_adm_pantalla_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_pantalla] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_ope_acceso_gbl_adm_funcion] FOREIGN KEY ([gbl_adm_funcion_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_funcion] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_ope_acceso_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_ope_acceso' , N'Administra los registros del catálogo de: Accesos';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'gbl_adm_perfil_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_perfil]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'gbl_adm_pantalla_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_pantalla]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'gbl_adm_funcion_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_funcion]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_ope_acceso' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
