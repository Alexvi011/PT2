SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_adm_persona] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[numero_empleado] INT NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[telefono] NVARCHAR(10) NOT NULL,
	[correo_electronico] NVARCHAR(100) NOT NULL,
	[gbl_cat_unidad_administrativa_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_adm_persona_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_persona_gbl_cat_unidad_administrativa] FOREIGN KEY ([gbl_cat_unidad_administrativa_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_unidad_administrativa] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_persona_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

-- INDEX
CREATE NONCLUSTERED INDEX [idx_gbl_adm_persona_unique_numero_empleado] ON [dbo].[sisejucp_gbl_adm_persona] ([numero_empleado]);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_adm_persona' , N'Administra los registros del catálogo de: personas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'numero_empleado' , N'Número de empleado';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'telefono' , N'Número telefónico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'correo_electronico' , N'Correo electrónico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'gbl_cat_unidad_administrativa_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_unidad_administrativa]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_persona' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';