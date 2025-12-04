SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_adm_persona_fiscal] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_cat_tipo_persona_fiscal_id] TINYINT NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[razon_social] NVARCHAR(5) NOT NULL,
	[rfc] NVARCHAR(15) NOT NULL,
	[cnt_adm_domicilio_id] INT NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_adm_persona_fiscal_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_persona_fiscal_cnt_cat_tipo_persona_fiscal] FOREIGN KEY ([cnt_cat_tipo_persona_fiscal_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_persona_fiscal] (id),

		-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_persona_fiscal_cnt_adm_domicilio] FOREIGN KEY ([cnt_adm_domicilio_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_domicilio] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_persona_fiscal_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'Administra los registros del catálogo de: clientes';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'cnt_cat_tipo_persona_fiscal_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_persona_fiscal]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'razon_social' , N'Nombre de la razón social';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'rfc' , N'Registro federal de contribuyentes';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'cnt_adm_domicilio_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_domicilio]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_persona_fiscal' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
