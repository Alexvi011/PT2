CREATE TABLE [dbo].[sisejucp_crp_cat_garantia] (
	[id] TINYINT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_sisejucp_crp_cat_garantia_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_sisejucp_crp_cat_garantia_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_sisejucp_crp_cat_garantia' , N'Almacena los registros de la enumeración de: Garantias';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_sisejucp_crp_cat_garantia' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_sisejucp_crp_cat_garantia' , N'nombre' , N'Nombre de la garantia';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_sisejucp_crp_cat_garantia' , N'descripcion' , N'Descripción de la garantia';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_sisejucp_crp_cat_garantia' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
