SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE spAgregar 
	-- Add the parameters for the stored procedure here
	@Nombre VARCHAR(255),
	@Descripcion VARCHAR(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	BEGIN TRANSACTION

    BEGIN TRY

			INSERT INTO tblExamen(Nombre, Descripcion) VALUES (@Nombre, @Descripcion)
			IF @@ERROR = 0
			BEGIN
				SELECT '0' AS Codigo_Retorno, 'Registro insertado satisfactoriamente' AS Descripcion_Retorno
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
