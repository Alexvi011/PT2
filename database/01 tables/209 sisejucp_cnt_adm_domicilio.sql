SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sisejucp_cnt_adm_domicilio] (
	[id] INT IDENTITY(1, 1) NOT NULL,
	[calle] NVARCHAR(80) NOT NULL,
	[num_exterior] NVARCHAR(10) NOT NULL,
	[num_interior] NVARCHAR(10) NOT NULL,
	[colonia] NVARCHAR(80) NOT NULL,
	[codigo_postal] NVARCHAR(5) NOT NULL,
	[ciudad] NVARCHAR(80) NOT NULL,
	[estado] NVARCHAR(80) NOT NULL,
	[modificado_por] INT NOT NULL,
	[modificado_el] DATETIME2(0) NOT NULL,
	[gbl_cat_estatus_id] TINYINT NOT NULL,

	-- PRIMARY KEY
	CONSTRAINT [pk_cnt_adm_domicilio_on_id] PRIMARY KEY CLUSTERED ([id]),

	-- FOREIGN KEY
	CONSTRAINT [fk_btwn_cnt_adm_domicilio_gbl_cat_estatus] FOREIGN KEY ([gbl_cat_estatus_id])
		REFERENCES [dbo].[sisejucp_gbl_cat_estatus] (id)
);

EXEC [dbo].[proc_create_table_comment] N'sisejucp_cnt_adm_domicilio' , N'Administra los registros del catálogo de: domicilios';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'id' , N'Identificador secuencial del registro';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'calle' , N'Nombre de la calle';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'num_exterior' , N'Número exterior';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'num_interior' , N'Número interior';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'colonia' , N'Nombre de la colonia';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'codigo_postal' , N'Código postal';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'ciudad' , N'Nombre de la alcaldia o municipio';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'estado' , N'Nombre del estado';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'modificado_por' , N'Usuario que realizo la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'modificado_el' , N'Fecha y hora de la ultima modificacion';
EXEC [dbo].[proc_create_column_comment] N'sisejucp_cnt_adm_domicilio' , N'gbl_cat_estatus_id' , N'Identificador del registro de la tabla: [sisejucp_gbl_cat_estatus]';
