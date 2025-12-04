CREATE TABLE [dbo].[sisejucp_crp_adm_instrumento_juridico] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[persona_moral] BIT NOT NULL,
	[razon_social] NVARCHAR(80) NOT NULL,
	[fecha] DATETIME2(0) NOT NULL,
	[archivo_evidencia] TEXT NOT NULL,
	[crp_cat_medio_solicitud_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_instrumento_juridico_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_instrumento_juridico_crp_cat_medio_solicitud] FOREIGN KEY ([crp_cat_medio_solicitud_id])
		REFERENCES [dbo].[sisejucp_crp_cat_medio_solicitud] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_instrumento_juridico_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'Administra los registros de: instrumento jurídico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'nombre' , N'Nombre';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'persona_moral' , N'Es moral';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'razon_social' , N'Razón social';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'fecha' , N'Fecha';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'archivo_evidencia' , N'Archivo evidencia';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'crp_cat_medio_solicitud_id' , N'Identificador del registro de la tabla: [sisejucp_crp_cat_medio_solicitud]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_instrumento_juridico' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';