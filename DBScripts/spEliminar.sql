SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE spEliminar
	@Id INT
AS
BEGIN

	SET NOCOUNT ON;

	BEGIN TRANSACTION

	BEGIN TRY

			DELETE FROM tblExamen WHERE IdExamen = @Id
			IF @@ERROR = 0
			BEGIN
				SELECT '0' AS Codigo_Retorno, 'Registro eliminado satisfactoriamente'
			END

	END TRY

	BEGIN CATCH
		SELECT ERROR_NUMBER() AS Codigo_Retorno, ERROR_MESSAGE() AS Descripcion_Retorno

		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION
	END CATCH
	IF @@TRANCOUNT > 0
	COMMIT TRANSACTION
END
GO
