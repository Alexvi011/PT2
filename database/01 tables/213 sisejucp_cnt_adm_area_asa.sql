SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_adm_area_asa] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_adm_area_asa_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_area_asa_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_adm_area_asa' , N'Administra los registros del catálogo de: Áreas de ASA';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_area_asa' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_area_asa' , N'nombre' , N'Nombre del área';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_area_asa' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_area_asa' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_area_asa' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
