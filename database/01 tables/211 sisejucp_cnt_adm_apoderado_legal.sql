SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_adm_apoderado_legal] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[clave] NVARCHAR(100) NOT NULL,
	[nombre] NVARCHAR(262) NOT NULL,	
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_adm_apoderado_legal_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_apoderado_legal_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'Administra los registros del catálogo de: apoderados legales';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'clave' , N'Clave del documento de identifiación';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_apoderado_legal' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
