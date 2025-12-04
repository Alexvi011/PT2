SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_ope_identificacion] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[cnt_adm_expediente_id] INT NOT NULL,
	[cnt_cat_area_requirente_id] TINYINT NOT NULL,
	[numero] NVARCHAR(50) NOT NULL,
	[monto] DECIMAL(17,2) NOT NULL,
	[monto_maximo] DECIMAL(17,2) NOT NULL,
	[cnt_cat_riesgo_id] TINYINT NOT NULL,
	[vigencia_inicial] DATETIME2(0) NOT NULL,
	[vigencia_final] DATETIME2(0) NOT NULL,
	[objeto] TEXT NOT NULL,
	[tiene_convenio] BIT NOT NULL,
	[desc_convenio] TEXT NOT NULL,
	[autoridad] NVARCHAR(350) NOT NULL,
	[cnt_adm_persona_fiscal_id] INT NOT NULL,
	[descripcion] TEXT NOT NULL,
	[cnt_cat_tipo_intervencion_id] TINYINT NOT NULL,
	[cnt_cat_tipo_contrato_id] TINYINT NOT NULL,
	[cnt_cat_tipo_persona_id] TINYINT NOT NULL,
	[nombre] NVARCHAR(100) NOT NULL,
	[apellido_paterno] NVARCHAR(80) NOT NULL,
	[apellido_materno] NVARCHAR(80) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_ope_identificacion_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_adm_expediente] FOREIGN KEY ([cnt_adm_expediente_id])
		REFERENCES [dbo].[sisejucp_cnt_adm_expediente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_cat_area_requirente] FOREIGN KEY ([cnt_cat_area_requirente_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_area_requirente] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_cat_riesgo] FOREIGN KEY ([cnt_cat_riesgo_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_riesgo] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_cat_tipo_intervencion] FOREIGN KEY ([cnt_cat_tipo_intervencion_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_intervencion] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_cat_tipo_contrato] FOREIGN KEY ([cnt_cat_tipo_contrato_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_contrato] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_cnt_cat_tipo_persona] FOREIGN KEY ([cnt_cat_tipo_persona_id])
		REFERENCES [dbo].[sisejucp_cnt_cat_tipo_persona] (id),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_ope_identificacion_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_ope_identificacion' , N'Administra los registros del catálogo de: apoderados legales';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_adm_expediente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_expediente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_cat_area_requirente_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_area_requirente]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'numero' , N'Se refiere al número de expediente ante la autoridad judicial';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'monto' , N'Se refiere al importe mínimo de las prestaciones reclamadas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'monto_maximo' , N'Se refiere al importe máximo de las prestaciones reclamadas';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_cat_riesgo_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_riesgo]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'vigencia_inicial' , N'Se refiere a la fecha inicial de prestación de los servicios objeto del contrato';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'vigencia_final' , N'Se refiere a la fecha final de prestación de los servicios objeto del contrato';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'objeto' , N'Se refieron al proposito';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'tiene_convenio' , N'Determina si tiene convenio';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'desc_convenio' , N'Describe el convenio';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'autoridad' , N'Se refiere a la Autoridad judicial que tramita el juicio';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_adm_persona_fiscal_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_adm_persona_fiscal] (quejoso, actor o presunto responsable)';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'descripcion' , N'Acto reclamado o tipo de procedimiento';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_cat_tipo_intervencion_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_intervencion]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_cat_tipo_contrato_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_contrato]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'cnt_cat_tipo_persona_id' , N'Identificador del registro de la tabla: [sisejucp_cnt_cat_tipo_persona]';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'nombre' , N'Nombre de la persona';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'apellido_paterno' , N'Apellido paterno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'apellido_materno' , N'Apellido materno';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_ope_identificacion' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
