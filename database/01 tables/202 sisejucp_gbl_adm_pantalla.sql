SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_adm_pantalla] (
	[id] TINYINT IDENTITY(1, 1) NOT NULL,
	[gbl_adm_modulo_id] TINYINT NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,
	[ico] NVARCHAR(50) NOT NULL,
	[path] NVARCHAR(50) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_adm_pantalla_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_pantalla_gbl_adm_modulo] FOREIGN KEY ([gbl_adm_modulo_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_modulo] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_pantalla_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

-- UNIQUE INDEX
CREATE UNIQUE NONCLUSTERED INDEX [idx_gbl_adm_pantalla_unique_nombre] ON [dbo].[sisejucp_gbl_adm_pantalla] ([nombre]);


EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_adm_pantalla' , N'Administra los registros del catálogo de: pantallas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'gbl_adm_modulo_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_modulo]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'nombre' , N'Nombre de la pantalla';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'descripcion' , N'Descripción de la pantalla';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'ico' , N'Icono de la pantalla';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'path' , N'Ruta de acceso a la pantalla';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_pantalla' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';