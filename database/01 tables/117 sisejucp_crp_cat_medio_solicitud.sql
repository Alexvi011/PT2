CREATE TABLE [dbo].[sisejucp_crp_cat_medio_solicitud] (
	[id] TINYINT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(50) NOT NULL,
	[descripcion] NVARCHAR(150) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_cat_medio_solicitud_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_cat_medio_solicitud_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_cat_medio_solicitud' , N'Almacena los registros de la enumeración de: Medios de solicitud';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_cat_medio_solicitud' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_cat_medio_solicitud' , N'nombre' , N'Nombre del medio de solicitud';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_cat_medio_solicitud' , N'descripcion' , N'Descripción del medio de solicitud';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_cat_medio_solicitud' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
