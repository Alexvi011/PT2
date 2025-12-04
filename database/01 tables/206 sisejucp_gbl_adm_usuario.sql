SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_gbl_adm_usuario] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[gbl_adm_persona_id] INT NOT NULL,
	[gbl_adm_perfil_id] INT NOT NULL,
	[username] NVARCHAR(80) NOT NULL,
	[intentos_bloqueo] TINYINT NOT NULL,
	[esta_bloqueado] BIT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_gbl_adm_usuario_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_usuario_gbl_adm_persona] FOREIGN KEY ([gbl_adm_persona_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_persona] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_usuario_gbl_adm_perfil] FOREIGN KEY ([gbl_adm_perfil_id])
		REFERENCES [dbo].[sisejucp_gbl_adm_perfil] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_gbl_adm_usuario_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

-- INDEX
CREATE NONCLUSTERED INDEX [idx_gbl_adm_usuario_unique_username] ON [dbo].[sisejucp_gbl_adm_usuario] ([username]);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_gbl_adm_usuario' , N'Administra los registros del catálogo de: usuarios';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'gbl_adm_persona_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_persona]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'gbl_adm_perfil_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_adm_perfil]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'username' , N'Nombre de usuario';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'intentos_bloqueo' , N'Número de intentos de inicio de sesión para el control de bloqueo de acceso';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'esta_bloqueado' , N'Detemina si el usuario tiene bloquedo de acceso';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_gbl_adm_usuario' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';