SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_create_table_comment]
(
	@name NVARCHAR(100),
	@comment NVARCHAR(500)
)
AS BEGIN

	EXEC [sys].[sp_addextendedproperty]
		@name = 'MS_Description',
		@value = @comment,
		@level0type = 'SCHEMA',
		@level0name = 'dbo',
		@level1type = 'TABLE',
		@level1name = @name;

END