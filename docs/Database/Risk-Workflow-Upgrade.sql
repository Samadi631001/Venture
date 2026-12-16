-- EF Core 10.0.16 | RiskManagementCommandContext
-- dotnet ef migrations script AlignAggregateAuditing FlowVersion --idempotent --no-transactions
-- فقط روی بانک وب ریسک پس از تهیه نسخه پشتیبان، در پنجره جدید SSMS، یکجا اجرا شود.
-- دستورات ساختار و تاریخچه خروجی EF هستند. هر بخش در همان تراکنش و بعد از بخش قبلی کامپایل می‌شود.
IF @@TRANCOUNT <> 0
BEGIN
    RAISERROR(N'از پنجره جدید و بدون تراکنش باز استفاده کنید.',16,1);
    RETURN;
END;
SET XACT_ABORT ON;
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET QUOTED_IDENTIFIER ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

SELECT DB_NAME() AS SelectedDatabase;
IF DB_NAME() IN (N'UserManagement',N'master',N'model',N'tempdb',N'msdb')
   OR OBJECT_ID(N'dbo.__EFMigrationsHistory',N'U') IS NULL
   OR OBJECT_ID(N'dbo.Workflows',N'U') IS NULL
   OR OBJECT_ID(N'dbo.VentureControls',N'U') IS NULL
   OR OBJECT_ID(N'dbo.JobHazards',N'U') IS NULL
   OR OBJECT_ID(N'dbo.EnvironmentalAssessmentDetails',N'U') IS NULL
    THROW 51000,N'بانک وب ریسک یا پیش‌نیازهای ارتقا پیدا نشد. نام بانک و نسخه را بررسی کنید.',1;

BEGIN TRY
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WITH (TABLOCKX,HOLDLOCK)
        WHERE MigrationId=N'20261214061754_AlignAggregateAuditing')
        THROW 51001,N'نسخه پایه AlignAggregateAuditing در تاریخچه نیست. ابتدا نسخه و اتصال بانک را بررسی کنید.',1;

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [Decision] nvarchar(24) NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [DocumentGuid] uniqueidentifier NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [DocumentKind] nvarchar(40) NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [Sequence] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [Stage] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [TargetPeriodId] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    EXEC(N''CREATE UNIQUE INDEX [IX_Workflows_DocumentKind_DocumentGuid_Sequence] ON [dbo].[Workflows] ([DocumentKind], [DocumentGuid], [Sequence]) WHERE [DocumentKind] IS NOT NULL AND [DocumentGuid] IS NOT NULL AND [Sequence] IS NOT NULL'');
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082003_DocumentWorkflow''
)
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N''20261214082003_DocumentWorkflow'', N''10.0.16'');
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    ALTER TABLE [dbo].[VentureControls] ADD [EnvironmentalAssessmentDetailId] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    ALTER TABLE [dbo].[VentureControls] ADD [JobHazardId] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    CREATE INDEX [IX_VentureControls_PositionGuid_EnvironmentalAssessmentDetailId] ON [dbo].[VentureControls] ([PositionGuid], [EnvironmentalAssessmentDetailId]);
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    CREATE INDEX [IX_VentureControls_PositionGuid_JobHazardId] ON [dbo].[VentureControls] ([PositionGuid], [JobHazardId]);
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    ALTER TABLE [dbo].[VentureControls] ADD CONSTRAINT [FK_VentureControls_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId] FOREIGN KEY ([PositionGuid], [EnvironmentalAssessmentDetailId]) REFERENCES [dbo].[EnvironmentalAssessmentDetails] ([PositionGuid], [Id]);
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    ALTER TABLE [dbo].[VentureControls] ADD CONSTRAINT [FK_VentureControls_JobHazards_PositionGuid_JobHazardId] FOREIGN KEY ([PositionGuid], [JobHazardId]) REFERENCES [dbo].[JobHazards] ([PositionGuid], [Id]);
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082216_ControlTargets''
)
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N''20261214082216_ControlTargets'', N''10.0.16'');
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082415_FlowVersion''
)
BEGIN
    ALTER TABLE [dbo].[Workflows] ADD [ProcessVersion] int NULL;
END;');

    EXEC(N'IF NOT EXISTS (
    SELECT * FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = N''20261214082415_FlowVersion''
)
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N''20261214082415_FlowVersion'', N''10.0.16'');
END;');

    IF COL_LENGTH(N'dbo.Workflows',N'Decision') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'DocumentGuid') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'DocumentKind') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'Sequence') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'Stage') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'TargetPeriodId') IS NULL
       OR COL_LENGTH(N'dbo.VentureControls',N'EnvironmentalAssessmentDetailId') IS NULL
       OR COL_LENGTH(N'dbo.VentureControls',N'JobHazardId') IS NULL
       OR COL_LENGTH(N'dbo.Workflows',N'ProcessVersion') IS NULL
        THROW 51002,N'ستون‌های بانک با تاریخچه EF سازگار نیستند. تغییرات بازگردانده شد.',1;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT DB_NAME() AS DatabaseName, MigrationId, ProductVersion
FROM dbo.__EFMigrationsHistory
WHERE MigrationId IN (N'20261214082003_DocumentWorkflow',N'20261214082216_ControlTargets',N'20261214082415_FlowVersion')
ORDER BY MigrationId;
