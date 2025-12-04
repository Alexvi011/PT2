CREATE TABLE [dbo].[sisejucp_crp_rel_parte_procesal] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[crp_adm_solicitud_id] INT NOT NULL,
	[crp_adm_persona_fisica_id] INT NOT NULL,
	[crp_adm_persona_moral_id] INT NOT NULL,
	[crp_adm_representante_asa_id] INT NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_rel_parte_procesal_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_rel_parte_procesal_cnt_ope_identificacion] FOREIGN KEY ([crp_adm_solicitud_id])
		REFERENCES [dbo].[sisejucp_crp_adm_solicitud] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_rel_parte_procesal_crp_adm_persona_fisica] FOREIGN KEY ([crp_adm_persona_fisica_id])
		REFERENCES [dbo].[sisejucp_crp_adm_persona_fisica] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_rel_parte_procesal_crp_adm_persona_moral] FOREIGN KEY ([crp_adm_persona_moral_id])
		REFERENCES [dbo].[sisejucp_crp_adm_persona_moral] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_rel_parte_procesal_crp_adm_representante_asa] FOREIGN KEY ([crp_adm_representante_asa_id])
		REFERENCES [dbo].[sisejucp_crp_adm_representante_asa] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_rel_parte_procesal_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_rel_parte_procesal' , N'Administra la relación entre: la solicitud y los actores';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'crp_adm_solicitud_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_solicitud]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'crp_adm_persona_fisica_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_persona_fisica]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'crp_adm_persona_moral_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_persona_moral]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'crp_adm_representante_asa_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_representante_asa]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_rel_parte_procesal' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
