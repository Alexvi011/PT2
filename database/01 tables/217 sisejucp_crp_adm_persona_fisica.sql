CREATE TABLE [dbo].[sisejucp_crp_adm_persona_fisica] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[rfc] NVARCHAR(80) NOT NULL,
	[telefono] NVARCHAR(10) NOT NULL,
	[correo_electronico] NVARCHAR(100) NOT NULL,
	[crp_adm_domicilio_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_persona_fisica_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_fisica_crp_adm_domicilio] FOREIGN KEY ([crp_adm_domicilio_id])
		REFERENCES [dbo].[sisejucp_crp_adm_domicilio] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_persona_fisica_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_persona_fisica' , N'Administra los registros del catálogo de: representantes legales de ASA';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'rfc' , N'RFC';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'telefono' , N'Número telefónico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'correo_electronico' , N'Correo electrónico';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'crp_adm_domicilio_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_domicilio]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_persona_fisica' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';