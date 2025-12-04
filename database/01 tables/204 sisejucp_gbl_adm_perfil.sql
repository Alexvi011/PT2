SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_adm_perfil] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_adm_perfil_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_perfil_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

-- INDEX
CREATE NONCLUSTERED INDEX [idx_gbl_adm_perfil_unique_nombre] ON [dbo].[sisejucp_gbl_adm_perfil] ([nombre]);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_adm_perfil' , N'Administra los registros del catálogo de: perfiles';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'nombre' , N'Nombre del perfil';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'descripcion' , N'Descripción del perfil';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_perfil' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';