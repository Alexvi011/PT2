SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_adm_expediente] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[alias] NVARCHAR(100) NOT NULL,	
	[cnt_cat_clasificacion_id] TINYINT NOT NULL,
	[cnt_cat_materia_id] TINYINT NOT NULL,
	[cnt_cat_estatus_expediente_id] TINYINT NOT NULL,
	[cnt_cat_tipo_administracion_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_adm_expediente_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_expediente_cnt_cat_clasificacion] FOREIGN KEY ([cnt_cat_clasificacion_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_clasificacion] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_expediente_cnt_cat_materia] FOREIGN KEY ([cnt_cat_materia_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_materia] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_expediente_cnt_cat_estatus_expediente] FOREIGN KEY ([cnt_cat_estatus_expediente_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_estatus_expediente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_expediente_cnt_cat_tipo_administracion] FOREIGN KEY ([cnt_cat_tipo_administracion_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_administracion] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_expediente_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_adm_expediente' , N'Administra los registros del catálogo de: expedientes';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'alias' , N'Alias de identificación del expediente';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'cnt_cat_clasificacion_id' , N'Identificador del registro de la tabla: [sisejucp_key_clasificaciones]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'cnt_cat_materia_id' , N'Identificador del registro de la tabla: [sisejucp_key_materias]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'cnt_cat_estatus_expediente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_estatus_expediente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'cnt_cat_tipo_administracion_id' , N'Identificador del registro de la tabla: [sisejucp_key_tipo_administraciones]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_expediente' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
