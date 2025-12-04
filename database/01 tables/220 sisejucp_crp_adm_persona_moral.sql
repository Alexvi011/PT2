CREATE TABLE [dbo].[sisejucp_crp_adm_persona_moral] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[rfc] NVARCHAR(80) NOT NULL,
	[denominacion] NVARCHAR(10) NOT NULL,
	[documento_acreditacion] TEXT NOT NULL,
	[crp_adm_domicilio_id] INT NOT NULL,
	[crp_adm_enlace_id] INT NOT NULL,
	[crp_adm_representante_legal_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_persona_moral_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_moral_crp_adm_domicilio] FOREIGN KEY ([crp_adm_domicilio_id])
		REFERENCES [dbo].[sisejucp_crp_adm_domicilio] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_moral_crp_adm_enlace_id] FOREIGN KEY ([crp_adm_enlace_id])
		REFERENCES [dbo].[sisejucp_crp_adm_enlace] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_moral_crp_adm_representante_legal_id] FOREIGN KEY ([crp_adm_representante_legal_id])
		REFERENCES [dbo].[sisejucp_crp_adm_representante_legal] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_moral_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_persona_moral' , N'Administra los registros de: personas morales';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'rfc' , N'RFC';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'denominacion' , N'Denominacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'documento_acreditacion' , N'Documento de Acreditación';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'crp_adm_domicilio_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_domicilio]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'crp_adm_enlace_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_enlace_id]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'crp_adm_representante_legal_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_representante_legal_id]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_moral' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';