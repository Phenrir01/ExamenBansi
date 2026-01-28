USE [BdiExamen]
GO

/****** Object:  Database [BdiExamen]    Script Date: 27/01/2026 09:12:26 p. m. ******/
CREATE TABLE dbo.tblExamen
(
	IdExamen int IDENTITY(1,1) NOT NULL
	,Nombre varchar(255)
	,Descripcion varchar(255),
	CONSTRAINT PK_Examen PRIMARY KEY CLUSTERED
	(
		IdExamen ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]