CREATE TABLE [dbo].[sisejucp_crp_adm_informacion_general] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre_instrumento] NVARCHAR(80) NOT NULL,
	[fecha_firma] DATETIME2(0) NOT NULL,
	[vigencia_inicial] DATETIME2(0) NOT NULL,
	[vigencia_final] DATETIME2(0) NOT NULL,
	[finalizacion_anticipada] BIT NOT NULL,
	[fecha_finalizacion] DATETIME2(0) NOT NULL,
	[crp_cat_tipo_instrumento_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,
	[crp_adm_instrumento_juridico_id] INT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_informacion_general_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_general_crp_cat_tipo_instrumento] FOREIGN KEY ([crp_cat_tipo_instrumento_id])
		REFERENCES [dbo].[sisejucp_crp_cat_tipo_instrumento] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_general_crp_instrumento_juridico] FOREIGN KEY ([crp_adm_instrumento_juridico_id])
		REFERENCES [dbo].[sisejucp_crp_adm_instrumento_juridico] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_general_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_informacion_general' , N'Administra los registros de: informacion general';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'nombre_instrumento' , N'Nombre del instrumento';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'fecha_firma' , N'Fecha de firma';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'vigencia_inicial' , N'Vigencia inicial';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'vigencia_final' , N'Vigencia final';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'finalizacion_anticipada' , N'Finalización anticipada';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'fecha_finalizacion' , N'Fecha finalizada';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'crp_cat_tipo_instrumento_id' , N'Identificador del registro de la tabla: [sisejucp_crp_cat_tipo_instrumento]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'crp_adm_instrumento_juridico_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_instrumento_juridico]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion_general' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';