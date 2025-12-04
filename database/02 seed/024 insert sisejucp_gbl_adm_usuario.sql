SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_usuario] (
	[gbl_adm_persona_id],
	[gbl_adm_perfil_id],
	[username],
	[intentos_bloqueo],
	[esta_bloqueado],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	(1, 1, 'bfloresr_hd', 0, 0, 0, GETDATE(), 1),
	(2, 1, 'jajuarezv_hd', 0, 0, 0, GETDATE(), 1);
GO
