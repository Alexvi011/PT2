SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_rel_persona_fiscal_apoderado_legal] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_adm_persona_fiscal_id] INT NOT NULL,
	[cnt_adm_apoderado_legal_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_rel_persona_fiscal_apoderado_legal_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_persona_fiscal_apoderado_legal_cnt_adm_persona_fiscal] FOREIGN KEY ([cnt_adm_persona_fiscal_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_persona_fiscal] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_persona_fiscal_apoderado_legal_cnt_adm_apoderado_legal] FOREIGN KEY ([cnt_adm_apoderado_legal_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_apoderado_legal] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_persona_fiscal_apoderado_legal_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'Administra los registros del catálogo de: pantallas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'cnt_adm_persona_fiscal_id' , N'Identificador del registro de la tabla: [sisejucp_adm_clientes]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'cnt_adm_apoderado_legal_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_apoderado_legal]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_persona_fiscal_apoderado_legal' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
