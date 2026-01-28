SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE spConsultar
	@Id INT = null,
	@Nombre VARCHAR(255) = NULL,
	@Descripcion VARCHAR(255) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	BEGIN TRY
		IF @Id IS NULL AND @Nombre IS NULL AND @Descripcion IS NULL
		BEGIN
			SELECT IdExamen, Nombre, Descripcion FROM tblExamen
		END
		IF @Id IS NULL AND @Nombre IS NOT NULL AND @Descripcion IS NOT NULL
		BEGIN
			SELECT IdExamen, Nombre, Descripcion FROM tblExamen
			WHERE (Nombre LIKE '%' + @Nombre + '%' OR @Nombre IS NULL)
			AND (Descripcion LIKE '%' + @Descripcion + '%' OR @Descripcion IS NULL)
		END
		IF @Id IS NOT NULL
		BEGIN
			SELECT IdExamen, Nombre, Descripcion FROM tblExamen WHERE IdExamen = @Id
		END
	END TRY

	BEGIN CATCH
		SELECT ERROR_NUMBER() AS Codigo_Retorno, ERROR_MESSAGE() AS Descripcion_Retorno

	END CATCH

END
GO
