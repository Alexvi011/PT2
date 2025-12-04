SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_ope_juicio] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_adm_expediente_id] INT NOT NULL,
	[cnt_cat_autoridad_judicial_id] TINYINT NOT NULL,
	[fecha_presentacion] DATETIME2(0) NOT NULL,	
	[fecha_resolucion] DATETIME2(0) NOT NULL,
	[fecha_cierre] DATETIME2(0) NOT NULL,
	[numero] NVARCHAR(50) NOT NULL,
	[cnt_cat_tipo_juicio_id] TINYINT NOT NULL,
	[estado_procesal] NVARCHAR(100) NOT NULL,
	[cnt_cat_sentido_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_ope_juicio_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_juicio_adm_expedientes] FOREIGN KEY ([cnt_adm_expediente_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_expediente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_juicio_cnt_cat_autoridad_judicial] FOREIGN KEY ([cnt_cat_autoridad_judicial_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_autoridad_judicial] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_juicio_cnt_cat_tipo_juicio] FOREIGN KEY ([cnt_cat_tipo_juicio_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_juicio] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_juicio_cnt_cat_sentido] FOREIGN KEY ([cnt_cat_sentido_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_sentido] (id),
		
	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_juicio_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_ope_juicio' , N'Administra los registros del catálogo de: Juicios';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'cnt_adm_expediente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_expediente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'cnt_cat_autoridad_judicial_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_autoridad_judicial]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'fecha_presentacion' , N'Se refiere a la fecha en la que se presentó la demanda o se realizó el emplazamiento';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'fecha_resolucion' , N'Se refiere a la fecha en la cual el usuario captura la resolución del medio de defensa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'fecha_cierre' , N'Se refiere a la fecha en que se captura la conclusión definitiva del procedimiento mediante resolución firme';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'numero' , N'Se refiere al número de juicio o medio de defensa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'cnt_cat_tipo_juicio_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_juicio]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'estado_procesal' , N'Se refiere a la etapa de juicio en que se encuentra el asunto';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'cnt_cat_sentido_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_sentido]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_juicio' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
