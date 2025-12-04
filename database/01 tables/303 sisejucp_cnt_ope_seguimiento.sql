SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_ope_seguimiento] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_cat_tipo_seguimiento_id] TINYINT NOT NULL,
	[fecha_seguimiento] DATETIME2(0) NOT NULL,
	[fecha_resolucion] DATETIME2(0) NOT NULL,	
	[fecha_notificacion] DATETIME2(0) NOT NULL,
	[acciones_emprender] TEXT NOT NULL,	
	[nombres_archivos] TEXT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_ope_seguimiento_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_seguimiento_cnt_cat_tipo_seguimiento] FOREIGN KEY ([cnt_cat_tipo_seguimiento_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_seguimiento] (id),
		
	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_seguimiento_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_ope_seguimiento' , N'Administra los registros del catálogo de: apoderados legales';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'cnt_cat_tipo_seguimiento_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_seguimiento]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'fecha_seguimiento' , N'Se refiere a la fecha de entrada de información referente al seguimiento que llevará a cabo el usuario';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'fecha_resolucion' , N'Se refiere a la fecha en la cual el usuario captura la resolución del procedimiento';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'fecha_notificacion' , N'Se refiere a la fecha en la cual el usuario dentro del sistema señala que se realizó la notificación de la resolución';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'acciones_emprender' , N'Se refiere a las acciones pendientes o posteriores';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'nombres_archivos' , N'Lista en formato json de los nombres de los archivos relacionados';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_seguimiento' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
