SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_ope_impugnacion] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[recurso] NVARCHAR(MAX) NOT NULL,
	[cnt_cat_autoridad_judicial_id] TINYINT NOT NULL,
	[numero] NVARCHAR(50) NOT NULL,
	[estado_procesal] NVARCHAR(100) NOT NULL,
	[fecha_resolucion] DATETIME2(0) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_ope_impugnacion_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_impugnacion_cnt_cat_autoridad_judicial] FOREIGN KEY ([cnt_cat_autoridad_judicial_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_autoridad_judicial] (id),
					
	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_impugnacion_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_ope_impugnacion' , N'Administra los registros del catálogo de: Medios de impugnación';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'recurso' , N'Se refiere al tipo de medio de impugnación promovido';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'cnt_cat_autoridad_judicial_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_autoridad_judicial]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'numero' , N'Se refiere al número de juicio o medio de defensa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'estado_procesal' , N'Se refiere a la etapa de juicio en que se encuentra el asunto';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'fecha_resolucion' , N'Se refiere a la fecha en la cual el usuario captura la resolución del medio de defensa';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_impugnacion' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
