SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_adm_log] (
	[id] BIGINT IDENTITY(1, 1) NOT NULL,
	[gbl_adm_usuario_id] INT NOT NULL,
	[nombre_tabla] NVARCHAR(50) NOT NULL,
	[identificador] INT NOT NULL,
	[gbl_adm_pantalla_id] TINYINT NOT NULL,
	[gbl_adm_funcion_id] TINYINT NOT NULL,
	[descripcion] NVARCHAR(350) NOT NULL,
	[fecha] DATETIME2(0) NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_adm_log_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_log_gbl_adm_usuario] FOREIGN KEY ([gbl_adm_usuario_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_usuario] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_log_gbl_adm_pantalla] FOREIGN KEY ([gbl_adm_pantalla_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_pantalla] (id),
	
	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_log_gbl_adm_funcion] FOREIGN KEY ([gbl_adm_funcion_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_funcion] (id)
);


EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_adm_log' , N'Administra los registros del catálogo de: logs';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'gbl_adm_usuario_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_usuario]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'nombre_tabla' , N'Nombre de la tabla';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'identificador' , N'Identificador del registro en la tabla correspondiente [id]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'gbl_adm_pantalla_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_pantalla]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'gbl_adm_funcion_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_funcion]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'descripcion' , N'Descripción de la acción';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_log' , N'fecha' , N'Fecha en que se realizo la afectación';
