CREATE TABLE [dbo].[sisejucp_crp_adm_documentacion] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[documento_autorizado] TEXT NOT NULL,
	[fecha_autorizado] DATETIME2(0) NOT NULL,
	[documento_instrumento_juridico] TEXT NOT NULL,
	[fecha_instrumento_juridico] DATETIME2(0) NOT NULL,
	[documento_anexo] TEXT NOT NULL,
	[fecha_anexo] DATETIME2(0) NOT NULL,
	[crp_cat_estatus_instrumento_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,
	[crp_adm_solicitud_id] INT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_documentacion_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_documentacion_crp_cat_estatus_instrumento] FOREIGN KEY ([crp_cat_estatus_instrumento_id])
		REFERENCES [dbo].[sisejucp_crp_cat_estatus_instrumento] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_documentacion_crp_adm_solicitud] FOREIGN KEY ([crp_adm_solicitud_id])
		REFERENCES [dbo].[sisejucp_crp_adm_solicitud] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_documentacion_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_documentacion' , N'Administra los registros de: documentacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'documento_autorizado' , N'Documento autorizado';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'documento_instrumento_juridico' , N'Documento instrumento juridico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'fecha_instrumento_juridico' , N'Fecha instrumento juridico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'documento_anexo' , N'Documento anexo';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'fecha_anexo' , N'Fecha anexo';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'crp_cat_estatus_instrumento_id' , N'Identificador del registro de la tabla: [sisejucp_cat_estatus_instrumento]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'crp_adm_solicitud_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_solicitud]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_documentacion' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';