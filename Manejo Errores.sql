CREATE TABLE [dbo].[tError](
	[Consecutivo] [int] IDENTITY(1,1) NOT NULL,
	[Error] [varchar](max) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[Origen] [varchar](100) NOT NULL,
	[Usuario] [int] NOT NULL,
 CONSTRAINT [PK_tError] PRIMARY KEY CLUSTERED 
(
	[Consecutivo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO 


CREATE PROCEDURE [dbo].[sp_RegistrarError]
    @Error  varchar(max),
    @Fecha  datetime,
    @Origen varchar(100),
    @Usuario int
AS
BEGIN

    INSERT INTO dbo.tError(Error,Fecha,Origen,Usuario)
    VALUES(@Error,@Fecha,@Origen,@Usuario)

END
GO