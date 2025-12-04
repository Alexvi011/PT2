SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_rel_expediente_seguimiento] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_adm_expediente_id] INT NOT NULL,
	[cnt_ope_seguimiento_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_rel_expediente_seguimiento_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_expediente_seguimiento_cnt_adm_expediente] FOREIGN KEY ([cnt_adm_expediente_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_expediente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_expediente_seguimiento_cnt_ope_seguimiento] FOREIGN KEY ([cnt_ope_seguimiento_id])
		REFERENCES [dbo].[sisejucp_cnt_ope_seguimiento] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_rel_expediente_seguimiento_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'Administra los registros del catálogo de: pantallas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'cnt_adm_expediente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_expediente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'cnt_ope_seguimiento_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_ope_seguimiento]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_rel_expediente_seguimiento' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
