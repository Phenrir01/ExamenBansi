
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE spActualizar 
	@Id INT,
	@Nombre VARCHAR(255),
	@Descripcion VARCHAR(255)
AS
BEGIN

	SET NOCOUNT ON;

	BEGIN TRANSACTION

	BEGIN TRY

			UPDATE tblExamen SET Nombre = @Nombre, Descripcion = @Descripcion WHERE IdExamen = @Id
			IF @@ERROR = 0
			BEGIN
				SELECT '0' AS Codigo_Retorno, 'Registro actualizado satisfactoriamente' AS Descripcion_Retorno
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
