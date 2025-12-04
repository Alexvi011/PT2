SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_ope_resolucion] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_adm_expediente_id] INT NOT NULL,
	[cnt_cat_resolucion_id] TINYINT NOT NULL,
	[fecha_notificacion] DATETIME2(0) NOT NULL,		
	[nombre_archivo] TEXT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_ope_resolucion_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_resolucion_adm_expedientes] FOREIGN KEY ([cnt_adm_expediente_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_expediente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_resolucion_cnt_cat_resolucion] FOREIGN KEY ([cnt_cat_resolucion_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_resolucion] (id),
		
	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_ope_resoluciones_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_ope_resolucion' , N'Administra los registros del catálogo de: Resoluciones';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'cnt_adm_expediente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_expediente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'cnt_cat_resolucion_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_resolucion]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'fecha_notificacion' , N'Se refiere a la fecha en la cual el usuario dentro del sistema señala que se realizó la notificación de la resolución';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'nombre_archivo' , N'Nombre del archivo relacionado';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_resolucion' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
