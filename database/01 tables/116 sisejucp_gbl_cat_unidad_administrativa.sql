SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_cat_unidad_administrativa] (
	[id] TINYINT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_cat_unidad_administrativa_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_cat_unidad_administrativa_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_cat_unidad_administrativa' , N'Almacena los registros de la enumeración de: Sentidos de resolución';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_unidad_administrativa' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_unidad_administrativa' , N'nombre' , N'Nombre de la unidad administrativa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_unidad_administrativa' , N'descripcion' , N'Descripción de la unidad administrativa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_unidad_administrativa' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
