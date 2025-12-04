SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_create_column_comment]
(
	@tableName NVARCHAR(100),
	@columnName NVARCHAR(100),
	@comment NVARCHAR(500)
)
AS BEGIN

	EXEC [sys].[sp_addextendedproperty]
		@name = 'MS_Description',
		@value = @comment,
		@level0type = 'SCHEMA',
		@level0name = 'dbo',
		@level1type = 'TABLE',
		@level1name = @tableName,
		@level2type = 'COLUMN',
		@level2name = @columnName;

END