SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_rel_identificacion_abogado] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_ope_identificacion_id] INT NOT NULL,
	[gbl_adm_persona_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_rel_identificacion_abogado_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_identificacion_abogado_cnt_ope_identificacion] FOREIGN KEY ([cnt_ope_identificacion_id])
		REFERENCES [dbo].[sisejucp_cnt_ope_identificacion] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_identificacion_abogado_gbl_adm_persona] FOREIGN KEY ([gbl_adm_persona_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_persona] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_identificacion_abogado_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'Administra los registros del catálogo de: pantallas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'cnt_ope_identificacion_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_ope_identificacion]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'gbl_adm_persona_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_persona]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_identificacion_abogado' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
