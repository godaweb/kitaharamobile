USE [SPEEDDB]
GO

/****** Object:  Table [dbo].[T売上検品データ]    Script Date: 2019/09/13 1:25:17 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[T売上検品データ](
	[連番] [int] NOT NULL,
	[オペレータコード] [varbinary](20) NULL,
	[受注番号] [int] NULL,
	[受注行番号] [int] NULL,
	[バーコード] [varchar](20) NULL,
	[検品数] [money] NULL,
	[処理時間] [datetime] NULL,
	[得意先コード] [varchar](8) NULL,
	[担当者] [varchar](6) NULL,
 CONSTRAINT [PK_Ｔ売上検品データ] PRIMARY KEY CLUSTERED 
(
	[連番] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


