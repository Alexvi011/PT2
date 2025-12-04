SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_cat_estatus] (
	[id] TINYINT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_sisejucp_gbl_cat_estatus_on_id] PRIMARY KEY CLUSTERED ([id])
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_cat_estatus' , N'Almacena los registros de la enumeración de: estatus';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_estatus' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_estatus' , N'nombre' , N'Nombre del estatus de un registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_cat_estatus' , N'descripcion' , N'Descripción del estatus';
