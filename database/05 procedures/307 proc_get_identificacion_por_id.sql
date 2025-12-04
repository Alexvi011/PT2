SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_identificacion_por_id]
(
    @expediente_id INT
) 
AS BEGIN

    DECLARE @identificacion_id INT;

    SELECT
        @identificacion_id = i.[identificacion_id]
    FROM
        [dbo].[sisejucp_cnt_vw_identificacion] i WITH(NOLOCK)
    WHERE
        i.[expediente_id] = @expediente_id
        AND i.[estatus_id] != 3;

    DECLARE @abogado_id INT;
    DECLARE @abogado_nombre NVARCHAR(262);
    
    SELECT TOP 1
        @abogado_id = ia.[gbl_adm_persona_id],
        @abogado_nombre = [dbo].[func_get_nombre_de_persona] (ia.[gbl_adm_persona_id])
    FROM
        [dbo].[sisejucp_cnt_rel_identificacion_abogado] ia WITH(NOLOCK)
    WHERE
        ia.[cnt_ope_identificacion_id] = @identificacion_id
        AND ia.[gbl_cat_estatus_id] = 1
    ORDER BY
        ia.[modificado_el] DESC;

    SELECT
        i.[identificacion_id] AS 'Id',
        i.[numero] AS 'Number',
        i.[monto] AS 'Amount',
        i.[monto_maximo] AS 'MaxAmount',
        i.[vigencia_inicial] AS 'ValidFrom',
        i.[vigencia_final] AS 'ValidTo',
        i.[objeto] AS 'Purpose',
        i.[tiene_convenio] AS 'HasAgreement',
        i.[desc_convenio] AS 'Agreement',
        i.[autoridad] AS 'Authority',
        i.[descripcion] AS 'Description',
        i.[nombre] AS 'Name',
        i.[apellido_paterno] AS 'Paternal',
        i.[apellido_materno] AS 'Maternal',
        i.[area_requirente_id] AS 'RequestingAreaId',
        i.[area_requirente_nombre] AS 'RequestingArea',
        i.[riesgo_id] AS 'RiskId',
        i.[riesgo_nombre] AS 'Risk',
        i.[tipo_intervencion_id] AS 'InterventionTypeId',
        i.[tipo_intervencion_nombre] AS 'InterventionType',
        i.[tipo_contrato_id] AS 'ContractTypeId',
        i.[tipo_contrato_nombre] AS 'ContractType',
        i.[tipo_persona_id] AS 'PersonTypeId',
        i.[tipo_persona_nombre] AS 'PersonType',
        i.[persona_fiscal_id] AS 'TaxEntityId',
        i.[persona_fiscal_nombre] AS 'TaxEntity',
        @abogado_id AS 'ResponsibleId',
        @abogado_nombre AS 'Responsible'
    FROM
        [dbo].[sisejucp_cnt_vw_identificacion] i WITH(NOLOCK)
    WHERE
        i.[expediente_id] = @expediente_id
        AND i.[estatus_id] != 3;
        
END
