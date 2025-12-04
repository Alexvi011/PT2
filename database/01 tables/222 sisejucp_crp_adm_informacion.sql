CREATE TABLE [dbo].[sisejucp_crp_adm_informacion] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[objeto] NVARCHAR(100) NOT NULL,
	[obligacion_relevante] NVARCHAR(100) NOT NULL,
	[monto] DECIMAL(5,2) NOT NULL,
	[crp_cat_garantia_id] TINYINT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,
	[crp_adm_solicitud_id] INT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_crp_adm_informacion_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_crp_cat_garantia] FOREIGN KEY ([crp_cat_garantia_id])
		REFERENCES [dbo].[sisejucp_crp_cat_garantia] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_crp_adm_solicitud] FOREIGN KEY ([crp_adm_solicitud_id])
		REFERENCES [dbo].[sisejucp_crp_adm_solicitud] (id)

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_crp_adm_informacion_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_crp_adm_informacion' , N'Administra los registros de: informacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'objeto' , N'Objeto';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'obligacion_relevante' , N'Obligación relevante';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'monto' , N'Monto';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'crp_cat_garantia_id' , N'Identificador del registro de la tabla: [sisejucp_crp_cat_garantia]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'crp_adm_solicitud_id' , N'Identificador del registro de la tabla: [sisejucp_crp_adm_solicitud]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_crp_adm_informacion' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';