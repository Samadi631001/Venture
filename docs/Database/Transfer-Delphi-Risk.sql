-- انتقال اولیه اطلاعات دلفی به ریسک وب | SQL Server 2016+ | SSMS
-- پنجره جدید باز کنید و از نوار ابزار بانک مقصد وب را انتخاب کنید. هر سه بانک روی یک instance باشند.
-- نام دو بانک را اینجا تنظیم کنید. نام بانک کاربران در کل فایل [UserManagement] است.
-- بار اول با Apply=0 اجرا کنید. پس از رفع موارد گزارش و پشتیبان‌گیری، کل فایل را با Apply=1 اجرا کنید.
-- هنگام انتقال، بانک دلفی ثابت و API متوقف باشد. مقصد باید Migrationهای کامل و جدول‌های ریسک خالی داشته باشد.
DECLARE @LegacyDb sysname=N'Risk', @TargetDb sysname=N'RiskWeb';
DECLARE @SystemId int=23, @Apply bit=0;
DECLARE @AllowPartial bit=0; -- پس از بررسی و ذخیره گزارش، برای پذیرش انتقال ناقص به ۱ تغییر دهید
DECLARE @ImportUserId int=NULL;        -- Users.Id برای ثبت سوابق فاقد ثبت‌کننده
DECLARE @DefaultPositionId int=NULL;   -- Positions.Id برای جداول فاقد مالک، از جمله داده‌های پایه
DECLARE @CopyLookups bit=1;           -- تکثیر فقط داده‌های پایهٔ لازم برای کلید خارجی یک سمت دیگر
DECLARE @CopyRiskTypes bit=0;         -- فقط با تأیید اشتراک انواع ریسک بین واحدها به ۱ تغییر دهید
DECLARE @ZeroIsNull bit=0;            -- فقط اگر در بانک دلفی عدد صفر به معنی عدم انتخاب است به ۱ تغییر دهید
IF @@TRANCOUNT<>0
BEGIN
    RAISERROR(N'پنجره جدید بدون تراکنش باز لازم است.',16,1);
    RETURN;
END;
IF DB_NAME()<>@TargetDb OR DB_ID(@TargetDb) IS NULL OR DB_ID(@LegacyDb) IS NULL
   OR DB_ID(@LegacyDb)=DB_ID() OR DB_ID(N'UserManagement') IS NULL
   OR DB_ID(N'UserManagement') IN (DB_ID(),DB_ID(@LegacyDb)) OR DB_ID()<=4
    THROW 52000,N'اتصال یا نام بانک اشتباه است. بانک مقصد وب را در SSMS انتخاب کنید و نام بانک‌ها را کنترل کنید.',1;
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_WARNINGS ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET QUOTED_IDENTIFIER ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
DECLARE @Now datetime2=SYSUTCDATETIME(), @Sql nvarchar(max), @IdentityTable sysname=NULL;
DECLARE @Old nvarchar(270)=QUOTENAME(@LegacyDb)+N'.[dbo].';
DECLARE @Zero uniqueidentifier='00000000-0000-0000-0000-000000000000';
SELECT @LegacyDb AS LegacyDatabase,DB_NAME() AS Destination,@SystemId AS SystemId,@Apply AS ApplyChanges;
-- فهرست سمت‌های قابل استفاده. هیچ دسترسی یا حساب کاربری ایجاد نمی‌شود.
SELECT DISTINCT p.Id AS PositionId,p.Title,p.UnitId,un.Title AS UnitTitle,u.Id AS UserId,u.PersonnelCode
FROM [UserManagement].dbo.Positions p
JOIN [UserManagement].dbo.PositionSystems ps ON ps.PositionId=p.Id AND ps.SystemId=@SystemId
LEFT JOIN [UserManagement].dbo.Units un ON un.Id=p.UnitId
LEFT JOIN [UserManagement].dbo.UserPositions up ON up.PositionId=p.Id
LEFT JOIN [UserManagement].dbo.Users u ON u.Id=up.UserId AND u.IsRemoved=0
WHERE p.IsActive=1 AND p.IsRemoved=0 AND p.IsLocked IN (0,3)
ORDER BY p.Id,u.Id;
IF @ImportUserId IS NULL OR @DefaultPositionId IS NULL
    THROW 52001,N'از خروجی بالا UserId و PositionId مناسب را در ابتدای فایل وارد کنید. هیچ داده‌ای درج نشد.',1;

-- تنظیمات دستی برای رفع ابهام‌ها. اعداد مثال هستند. در صورت نیاز ابتدای خط مربوطه را از حالت توضیح خارج کنید.
DECLARE @PersonFix TABLE(OldPersonId int PRIMARY KEY,UserId int NOT NULL,PositionId int NULL);
DECLARE @UnitFix TABLE(OldOfficeId int PRIMARY KEY,UnitId bigint NOT NULL);
DECLARE @GroupFix TABLE(OldGroupId int PRIMARY KEY,PositionId int NOT NULL);
DECLARE @OwnerFix TABLE(Src sysname,OldId int,PositionId int NOT NULL,PRIMARY KEY(Src,OldId));
DECLARE @ReferenceFix TABLE(Src sysname,OldId int,FieldName sysname,OldKey int NOT NULL,CorrectKey int NOT NULL,PRIMARY KEY(Src,OldId,FieldName));
-- INSERT @ReferenceFix VALUES (N'RiskDtl',42,N'RiskHeaderId',999,17); -- اصلاح کلید قدیمی ۹۹۹ به ۱۷ برای ردیف ۴۲ در حافظه
DECLARE @FormFix TABLE(ControlId int PRIMARY KEY,FormId int NOT NULL CHECK(FormId IN (3,4,5)));
-- INSERT @PersonFix VALUES (101,501,301);     -- Tbl_Personel.PK_ID, Users.Id, Positions.Id
-- INSERT @UnitFix VALUES (12,87);             -- Tbl_Office.PK_OfficeID, Units.Id
-- INSERT @GroupFix VALUES (7,301);            -- Venture.UserGroup_Fkey, Positions.Id
-- INSERT @OwnerFix VALUES (N'RiskHdr',62,301); -- نام جدول قدیم، کلید قدیم، سمت مالک
-- INSERT @FormFix VALUES (34,3);             -- کلید اقدام، نوع فرم نامشخص در مبدأ

SET ANSI_NULL_DFLT_OFF OFF;
SET ANSI_NULL_DFLT_ON ON;
DROP TABLE IF EXISTS #R23Pos,#R23Membership,#R23Office,#R23Personnel,#R23People,#R23Units,#R23Item,#R23Edge,#R23Issue,#R23Stats,#R23Keys,#R23Gap;
DROP TABLE IF EXISTS #R23L00,#R23L01,#R23L02,#R23L03,#R23L04,#R23L05,#R23L06,#R23L07,#R23L08,#R23L09,#R23L10,#R23L11,#R23L12,#R23L13,#R23L14,#R23L15,#R23L16,#R23L17,#R23L18,#R23L19,#R23L20,#R23L21,#R23L22,#R23L23,#R23L24,#R23L25,#R23L26,#R23L27,#R23L28,#R23L29,#R23L30,#R23L31,#R23L32,#R23L33,#R23L34,#R23L35,#R23L36,#R23L37,#R23L38,#R23L39,#R23L40,#R23L41,#R23L42,#R23L43,#R23L44,#R23L45,#R23L46,#R23L47,#R23L48,#R23L49,#R23L50,#R23L51,#R23L52,#R23L53,#R23L54,#R23L55,#R23L56,#R23L57,#R23L58,#R23L59,#R23L60,#R23L61,#R23L62,#R23L63,#R23L64,#R23L65,#R23L66,#R23L67,#R23L68,#R23L69,#R23L70;
DROP TABLE IF EXISTS #R23T00,#R23T01,#R23T02,#R23T03,#R23T04,#R23T05,#R23T06,#R23T07,#R23T08,#R23T09,#R23T10,#R23T11,#R23T12,#R23T13,#R23T14,#R23T15,#R23T16,#R23T17,#R23T18,#R23T19,#R23T20,#R23T21,#R23T22,#R23T23,#R23T24,#R23T25,#R23T26,#R23T27,#R23T28,#R23T29,#R23T30,#R23T31,#R23T32,#R23T33,#R23T34,#R23T35,#R23T36,#R23T37,#R23T38,#R23T39,#R23T40,#R23T41,#R23T42,#R23T43,#R23T44,#R23T45,#R23T46,#R23T47,#R23T48,#R23T49,#R23T50,#R23T51,#R23T52,#R23T53,#R23T54,#R23T55,#R23T56,#R23T57,#R23T58,#R23T59,#R23T60,#R23T61,#R23T62,#R23T63,#R23T64,#R23T65,#R23T66,#R23T67,#R23T68,#R23T69,#R23T70;
BEGIN TRY
    BEGIN TRANSACTION;
    IF NOT EXISTS(SELECT 1 FROM [UserManagement].dbo.Systems WHERE Id=@SystemId AND IsActive=1)
        THROW 52002,N'سیستم ۲۳ در مدیریت کاربران فعال نیست.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261214082415_FlowVersion')
        THROW 52003,N'ابتدا Migrationهای ریسک وب تا FlowVersion را اعمال کنید.',1;

    SELECT p.Id,p.[Guid],p.UnitId INTO #R23Pos
    FROM [UserManagement].dbo.Positions p
    WHERE p.IsActive=1 AND p.IsRemoved=0 AND p.IsLocked IN (0,3) AND p.[Guid]<>@Zero
      AND EXISTS(SELECT 1 FROM [UserManagement].dbo.PositionSystems ps WHERE ps.PositionId=p.Id AND ps.SystemId=@SystemId);
    CREATE UNIQUE CLUSTERED INDEX IX_Pos ON #R23Pos(Id);
    CREATE UNIQUE INDEX IX_PosGuid ON #R23Pos([Guid]);
    SELECT DISTINCT up.UserId,p.Id AS PositionId,p.UnitId INTO #R23Membership
    FROM [UserManagement].dbo.UserPositions up JOIN #R23Pos p ON p.Id=up.PositionId;
    CREATE UNIQUE CLUSTERED INDEX IX_Membership ON #R23Membership(UserId,PositionId);
    DECLARE @ImportGuid uniqueidentifier=(SELECT [Guid] FROM [UserManagement].dbo.Users
        WHERE Id=@ImportUserId AND IsActive=1 AND IsRemoved=0 AND [Guid]<>@Zero);
    IF @ImportGuid IS NULL OR NOT EXISTS(SELECT 1 FROM #R23Membership WHERE UserId=@ImportUserId AND PositionId=@DefaultPositionId)
        THROW 52004,N'کاربر ثبت‌کننده یا عضویت او در سمت پیش‌فرض معتبر نیست.',1;
    CREATE TABLE #R23Personnel(OldId int PRIMARY KEY, PersonnelNo int);
    CREATE TABLE #R23Office(OldId int PRIMARY KEY, Title nvarchar(255) COLLATE DATABASE_DEFAULT);
    SET @Sql=N'INSERT #R23Personnel SELECT PK_ID,PersonelNo FROM '+@Old+N'[Tbl_Personel];
               INSERT #R23Office SELECT PK_OfficeID,OfficeName FROM '+@Old+N'[Tbl_Office];';
    EXEC(@Sql);

    ;WITH People AS (
        SELECT OldId,PersonnelNo,COUNT(*) OVER(PARTITION BY PersonnelNo) AS Matches FROM #R23Personnel
    ), Accounts AS (
        SELECT LTRIM(RTRIM(PersonnelCode)) COLLATE DATABASE_DEFAULT AS Code,MIN(Id) AS UserId
        FROM [UserManagement].dbo.Users WHERE IsRemoved=0
        GROUP BY LTRIM(RTRIM(PersonnelCode)) COLLATE DATABASE_DEFAULT HAVING COUNT(*)=1
    )
    SELECT a.OldId,a.PersonnelNo,u.Id AS UserId,u.[Guid] AS UserGuid,
           COALESCE(f.PositionId,onlyPos.PositionId) AS PositionId
    INTO #R23People FROM People a
    LEFT JOIN @PersonFix f ON f.OldPersonId=a.OldId
    LEFT JOIN Accounts ac ON ac.Code=CONVERT(nvarchar(40),a.PersonnelNo) AND a.Matches=1 AND a.PersonnelNo>0
    LEFT JOIN [UserManagement].dbo.Users u ON u.Id=COALESCE(f.UserId,ac.UserId) AND u.IsRemoved=0 AND u.[Guid]<>@Zero
    OUTER APPLY (SELECT MIN(m.PositionId) AS PositionId FROM #R23Membership m
                 WHERE m.UserId=u.Id HAVING COUNT(*)=1) onlyPos;
    CREATE UNIQUE CLUSTERED INDEX IX_People ON #R23People(OldId);
    IF EXISTS(SELECT 1 FROM @PersonFix f LEFT JOIN #R23People p ON p.OldId=f.OldPersonId
        WHERE p.UserGuid IS NULL OR (f.PositionId IS NOT NULL AND NOT EXISTS
            (SELECT 1 FROM #R23Membership m WHERE m.UserId=f.UserId AND m.PositionId=f.PositionId)))
        THROW 52005,N'نگاشت دستی کاربر یا عضویت کاربر در سمت معتبر نیست.',1;

    ;WITH Offices AS (
        SELECT OldId,LTRIM(RTRIM(Title)) AS Title,COUNT(*) OVER(PARTITION BY LTRIM(RTRIM(Title))) AS Matches
        FROM #R23Office
    ), UnitsByTitle AS (
        SELECT LTRIM(RTRIM(Title)) COLLATE DATABASE_DEFAULT AS Title,MIN(Id) AS UnitId
        FROM [UserManagement].dbo.Units WHERE IsRemoved=0
        GROUP BY LTRIM(RTRIM(Title)) COLLATE DATABASE_DEFAULT HAVING COUNT(*)=1
    )
    SELECT o.OldId,o.Title,u.Id AS UnitId,u.[Guid] AS UnitGuid INTO #R23Units
    FROM Offices o LEFT JOIN @UnitFix f ON f.OldOfficeId=o.OldId
    LEFT JOIN UnitsByTitle a ON a.Title=o.Title AND o.Matches=1 AND o.Title<>N''
    LEFT JOIN [UserManagement].dbo.Units u ON u.Id=COALESCE(f.UnitId,a.UnitId) AND u.IsRemoved=0 AND u.[Guid]<>@Zero;
    CREATE UNIQUE CLUSTERED INDEX IX_Units ON #R23Units(OldId);
    IF EXISTS(SELECT 1 FROM @UnitFix f LEFT JOIN #R23Units u ON u.OldId=f.OldOfficeId WHERE u.UnitGuid IS NULL)
        THROW 52006,N'نگاشت دستی واحد معتبر نیست.',1;

    CREATE TABLE #R23Item(
        Src sysname COLLATE DATABASE_DEFAULT,OldId int,PersonKey int,OfficeKey int,GroupKey int,PositionPerson int,
        ReceiverKey int,ExecutorKey int,ParentSrc sysname COLLATE DATABASE_DEFAULT NULL,ParentKey int,
        OwnerId int,CreatorGuid uniqueidentifier,UnitGuid uniqueidentifier,ReceiverGuid uniqueidentifier,
        ExecutorGuid uniqueidentifier,Shareable bit,PRIMARY KEY(Src,OldId));
    CREATE TABLE #R23Edge(Src sysname COLLATE DATABASE_DEFAULT,OldId int,FieldName sysname COLLATE DATABASE_DEFAULT,
        ParentSrc sysname COLLATE DATABASE_DEFAULT,ParentKey int,PRIMARY KEY(Src,OldId,FieldName));
    CREATE TABLE #R23Issue(Src sysname COLLATE DATABASE_DEFAULT, OldId int, Reason nvarchar(250),
        LegacyKey int, RelatedTable sysname COLLATE DATABASE_DEFAULT NULL);
    CREATE TABLE #R23Stats(Src sysname COLLATE DATABASE_DEFAULT PRIMARY KEY,Destination sysname COLLATE DATABASE_DEFAULT,
        SourceRows bigint,PlannedRows bigint,WrittenRows bigint);


    -- TblForms -> FormDefinitions
    IF EXISTS(SELECT 1 FROM dbo.[FormDefinitions] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: FormDefinitions',1;
    INSERT #R23Stats VALUES(N'TblForms',N'FormDefinitions',0,0,0);
    CREATE TABLE #R23L00(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L00 SELECT [TblForms_Pkey],[TblForms_Desc] FROM '+@Old+N'[TblForms];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'TblForms',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L00 s;

    -- ProcessDorehHdr -> ProcessPeriods
    IF EXISTS(SELECT 1 FROM dbo.[ProcessPeriods] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ProcessPeriods',1;
    INSERT #R23Stats VALUES(N'ProcessDorehHdr',N'ProcessPeriods',0,0,0);
    CREATE TABLE #R23L01(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [FormDefinitionId] int NULL);
    SET @Sql=N'INSERT #R23L01 SELECT [ProcessDorehHdr_Pkey],[ProcessDorehHdr_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblForms_Fkey]=0 THEN NULL ELSE [TblForms_Fkey] END FROM '+@Old+N'[ProcessDorehHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'ProcessDorehHdr',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L01 s;
    UPDATE s SET [FormDefinitionId]=x.CorrectKey FROM #R23L01 s JOIN @ReferenceFix x
        ON x.Src=N'ProcessDorehHdr' AND x.OldId=s.Id AND x.FieldName=N'FormDefinitionId' AND x.OldKey=s.[FormDefinitionId];
    INSERT #R23Edge SELECT N'ProcessDorehHdr',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L01 s CROSS APPLY (VALUES
            (N'FormDefinitionId',N'TblForms',s.[FormDefinitionId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- FlwProcessBox -> ProcessSteps
    IF EXISTS(SELECT 1 FROM dbo.[ProcessSteps] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ProcessSteps',1;
    INSERT #R23Stats VALUES(N'FlwProcessBox',N'ProcessSteps',0,0,0);
    CREATE TABLE #R23L02(
        [Id] int PRIMARY KEY,
        [FirstDescription] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [SecondDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L02 SELECT [FlwProcessBox_Pkey],[FlwProcessBox_Desc1],[FlwProcessBox_Desc2] FROM '+@Old+N'[FlwProcessBox];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'FlwProcessBox',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L02 s;

    -- EnvFeatureAndEffectsDtl -> EnvironmentalAssessmentDetails
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalAssessmentDetails] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalAssessmentDetails',1;
    INSERT #R23Stats VALUES(N'EnvFeatureAndEffectsDtl',N'EnvironmentalAssessmentDetails',0,0,0);
    CREATE TABLE #R23L03(
        [Id] int PRIMARY KEY,
        [EnvironmentalAssessmentId] int NULL,
        [EnvironmentalActivityId] int NULL,
        [PhysicalScore] float NULL,
        [PhysicalId] int NULL,
        [DischargeScore] float NULL,
        [DischargeId] int NULL,
        [ToxicityScore] float NULL,
        [ToxicityId] int NULL,
        [ControlScore] float NULL,
        [ControlId] int NULL,
        [DegreeScore] float NULL,
        [DegreeId] int NULL,
        [SensitivityScore] float NULL,
        [SensitivityId] int NULL,
        [LifeCycleScore] float NULL,
        [LifeCycleId] int NULL,
        [LegalRequirementScore] float NULL,
        [LegalRequirementId] int NULL,
        [ResourceWasteScore] float NULL,
        [ResourceWasteId] int NULL,
        [Quantity] int NULL,
        [ProbabilityScore] int NULL,
        [ProbabilityId] int NULL,
        [DetectionScore] float NULL,
        [DetectabilityId] int NULL,
        [ControlCoefficient] float NULL,
        [CoefficientId] int NULL,
        [Actions] nvarchar(max) COLLATE DATABASE_DEFAULT NULL,
        [IsNormal] bit NULL,
        [IsAbnormal] bit NULL,
        [IsEmergency] bit NULL,
        [DangerType] nvarchar(50) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L03 SELECT [EnvFeatureAndEffectsDtl_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvFeatureAndEffectsHdr_Fkey]=0 THEN NULL ELSE [EnvFeatureAndEffectsHdr_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvActivity_Fkey]=0 THEN NULL ELSE [EnvActivity_Fkey] END,[S_Fiziki],[PhsicalId],[S_Enteshar],[DischargeId],[S_Sami],[TaxicId],[S_Control],[ControlId],[S_Degree],[DegreeId],[S_Hasasiat],[SensitivityId],[S_Arzyabi],[LifeCycleId],[S_Elzamat],[LegalreqId],[S_Tahlil],[WastOfReqId],[Q_Qty],[P_EhtemalVo],[ProbabiliddadId],[D_Ashkar],[DetectabilityId],[CF_ZaribControl],[CoefficientId],[Actions],[IsNormal],[IsnotNormal],[IsEmergency],[DangerType] FROM '+@Old+N'[EnvFeatureAndEffectsDtl];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvFeatureAndEffectsDtl',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L03 s;
    UPDATE s SET [EnvironmentalAssessmentId]=x.CorrectKey FROM #R23L03 s JOIN @ReferenceFix x
        ON x.Src=N'EnvFeatureAndEffectsDtl' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalAssessmentId' AND x.OldKey=s.[EnvironmentalAssessmentId];
    UPDATE s SET [EnvironmentalActivityId]=x.CorrectKey FROM #R23L03 s JOIN @ReferenceFix x
        ON x.Src=N'EnvFeatureAndEffectsDtl' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalActivityId' AND x.OldKey=s.[EnvironmentalActivityId];
    INSERT #R23Edge SELECT N'EnvFeatureAndEffectsDtl',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L03 s CROSS APPLY (VALUES
            (N'EnvironmentalAssessmentId',N'EnvFeatureAndEffectsHdr',s.[EnvironmentalAssessmentId]),
            (N'EnvironmentalActivityId',N'EnvActivity',s.[EnvironmentalActivityId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'EnvFeatureAndEffectsDtl' AND e.FieldName=N'EnvironmentalAssessmentId' AND i.ParentKey IS NULL;

    -- ParameterFeatureEffects -> EnvironmentalParameters
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalParameters] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalParameters',1;
    INSERT #R23Stats VALUES(N'ParameterFeatureEffects',N'EnvironmentalParameters',0,0,0);
    CREATE TABLE #R23L04(
        [Id] int PRIMARY KEY,
        [Parent] int NULL,
        [LevelNo] int NULL,
        [Code] int NULL,
        [IsLastLevel] bit NULL,
        [Title] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [Score] float NULL,
        [TotalCode] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [PollutantTitle] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [MeasuringUnit] nvarchar(25) COLLATE DATABASE_DEFAULT NULL,
        [AcceptableLimit] nvarchar(10) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L04 SELECT [Id],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit] FROM '+@Old+N'[ParameterFeatureEffects];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'ParameterFeatureEffects',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L04 s;

    -- EnvActivity -> EnvironmentalActivities
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalActivities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalActivities',1;
    INSERT #R23Stats VALUES(N'EnvActivity',N'EnvironmentalActivities',0,0,0);
    CREATE TABLE #R23L05(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(150) COLLATE DATABASE_DEFAULT NULL,
        [Exception] bit NULL,
        [ProcessType] smallint NULL);
    SET @Sql=N'INSERT #R23L05 SELECT [EnvActivity_Pkey],[EnvActivity_Desc],[EnvActivity_Exception],[EnvActivity_Ptype] FROM '+@Old+N'[EnvActivity];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvActivity',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L05 s;

    -- QFeatureEffects -> EnvironmentalMeasurements
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalMeasurements] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalMeasurements',1;
    INSERT #R23Stats VALUES(N'QFeatureEffects',N'EnvironmentalMeasurements',0,0,0);
    CREATE TABLE #R23L06(
        [Id] int PRIMARY KEY,
        [EnvironmentalParameterId] int NULL,
        [ParameterQtyFeatureEffectsId] int NULL,
        [EnvironmentalAssessmentDetailId] int NULL,
        [Amount] float NULL,
        [EnvironmentalParameterGuid] nvarchar(50) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L06 SELECT [Id],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ParameterFeatureEffectsId]=0 THEN NULL ELSE [ParameterFeatureEffectsId] END,[ParameterQtyFeatureEffectsId],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvFeatureAndEffectsDtlId]=0 THEN NULL ELSE [EnvFeatureAndEffectsDtlId] END,[Amount],[ParameterFeatureEffectsGuid] FROM '+@Old+N'[QFeatureEffects];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'QFeatureEffects',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L06 s;
    UPDATE s SET [EnvironmentalParameterId]=x.CorrectKey FROM #R23L06 s JOIN @ReferenceFix x
        ON x.Src=N'QFeatureEffects' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalParameterId' AND x.OldKey=s.[EnvironmentalParameterId];
    UPDATE s SET [EnvironmentalAssessmentDetailId]=x.CorrectKey FROM #R23L06 s JOIN @ReferenceFix x
        ON x.Src=N'QFeatureEffects' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalAssessmentDetailId' AND x.OldKey=s.[EnvironmentalAssessmentDetailId];
    INSERT #R23Edge SELECT N'QFeatureEffects',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L06 s CROSS APPLY (VALUES
            (N'EnvironmentalParameterId',N'ParameterFeatureEffects',s.[EnvironmentalParameterId]),
            (N'EnvironmentalAssessmentDetailId',N'EnvFeatureAndEffectsDtl',s.[EnvironmentalAssessmentDetailId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'QFeatureEffects' AND e.FieldName=N'EnvironmentalAssessmentDetailId' AND i.ParentKey IS NULL;

    -- Impact -> Impacts
    IF EXISTS(SELECT 1 FROM dbo.[Impacts] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Impacts',1;
    INSERT #R23Stats VALUES(N'Impact',N'Impacts',0,0,0);
    CREATE TABLE #R23L07(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L07 SELECT [Impact_Pkey],[Impact_Desc] FROM '+@Old+N'[Impact];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Impact',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L07 s;

    -- VentureAnalize -> VentureAnalyses
    IF EXISTS(SELECT 1 FROM dbo.[VentureAnalyses] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureAnalyses',1;
    INSERT #R23Stats VALUES(N'VentureAnalize',N'VentureAnalyses',0,0,0);
    CREATE TABLE #R23L08(
        [Id] int PRIMARY KEY,
        [VentureId] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [VentureProbabilityId] int NULL,
        [IntensityId] int NULL,
        [CompatibilityId] int NULL,
        [ComplexityId] int NULL,
        [UrgencyId] int NULL,
        [DurationId] int NULL,
        [CreatedBy] int NULL,
        [ImpactId] int NULL,
        [VenturePeriodId] int NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL,
        [SendType] smallint NULL,
        [ImpactScopeId] int NULL,
        [DominoEffectId] int NULL);
    SET @Sql=N'INSERT #R23L08 SELECT [VentureAnalize_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Venture_Fkey]=0 THEN NULL ELSE [Venture_Fkey] END,[CreationDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblProbability_Fkey]=0 THEN NULL ELSE [TblProbability_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Intensity_Fkey]=0 THEN NULL ELSE [Intensity_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Compatibility_Fkey]=0 THEN NULL ELSE [Compatibility_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Complexity_Fkey]=0 THEN NULL ELSE [Complexity_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Imediacy_Fkey]=0 THEN NULL ELSE [Imediacy_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Durance_Fkey]=0 THEN NULL ELSE [Durance_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Impact_Fkey]=0 THEN NULL ELSE [Impact_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VenturePeriod_Fkey]=0 THEN NULL ELSE [VenturePeriod_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END,[TypeSend],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [AffectDomainId]=0 THEN NULL ELSE [AffectDomainId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [DominoAffectId]=0 THEN NULL ELSE [DominoAffectId] END FROM '+@Old+N'[VentureAnalize];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureAnalize',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L08 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId];
    UPDATE s SET [VentureProbabilityId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'VentureProbabilityId' AND x.OldKey=s.[VentureProbabilityId];
    UPDATE s SET [IntensityId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'IntensityId' AND x.OldKey=s.[IntensityId];
    UPDATE s SET [CompatibilityId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'CompatibilityId' AND x.OldKey=s.[CompatibilityId];
    UPDATE s SET [ComplexityId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'ComplexityId' AND x.OldKey=s.[ComplexityId];
    UPDATE s SET [UrgencyId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'UrgencyId' AND x.OldKey=s.[UrgencyId];
    UPDATE s SET [DurationId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'DurationId' AND x.OldKey=s.[DurationId];
    UPDATE s SET [ImpactId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'ImpactId' AND x.OldKey=s.[ImpactId];
    UPDATE s SET [VenturePeriodId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'VenturePeriodId' AND x.OldKey=s.[VenturePeriodId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [ImpactScopeId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'ImpactScopeId' AND x.OldKey=s.[ImpactScopeId];
    UPDATE s SET [DominoEffectId]=x.CorrectKey FROM #R23L08 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAnalize' AND x.OldId=s.Id AND x.FieldName=N'DominoEffectId' AND x.OldKey=s.[DominoEffectId];
    INSERT #R23Edge SELECT N'VentureAnalize',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L08 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',s.[VentureId]),
            (N'VentureProbabilityId',N'Tbl_Probability',s.[VentureProbabilityId]),
            (N'IntensityId',N'Intensity',s.[IntensityId]),
            (N'CompatibilityId',N'Compatibility',s.[CompatibilityId]),
            (N'ComplexityId',N'Complexity',s.[ComplexityId]),
            (N'UrgencyId',N'Imediacy',s.[UrgencyId]),
            (N'DurationId',N'Durance',s.[DurationId]),
            (N'ImpactId',N'Impact',s.[ImpactId]),
            (N'VenturePeriodId',N'VenturePeriod',s.[VenturePeriodId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'ImpactScopeId',N'AffectDomain',s.[ImpactScopeId]),
            (N'DominoEffectId',N'DominoAffect',s.[DominoEffectId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureAnalize' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;

    -- Tbl_Probability -> VentureProbabilities
    IF EXISTS(SELECT 1 FROM dbo.[VentureProbabilities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureProbabilities',1;
    INSERT #R23Stats VALUES(N'Tbl_Probability',N'VentureProbabilities',0,0,0);
    CREATE TABLE #R23L09(
        [Id] int PRIMARY KEY,
        [ProbabilityDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [ProbabilityNumber] int NULL,
        [VentureColumnId] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L09 SELECT [Probability_Pkey],[ProbabilityDesc],[ProbabilityNo],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureColumnNameId]=0 THEN NULL ELSE [VentureColumnNameId] END,[VentureType] FROM '+@Old+N'[Tbl_Probability];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Tbl_Probability',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L09 s;
    UPDATE s SET [VentureColumnId]=x.CorrectKey FROM #R23L09 s JOIN @ReferenceFix x
        ON x.Src=N'Tbl_Probability' AND x.OldId=s.Id AND x.FieldName=N'VentureColumnId' AND x.OldKey=s.[VentureColumnId];
    INSERT #R23Edge SELECT N'Tbl_Probability',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L09 s CROSS APPLY (VALUES
            (N'VentureColumnId',N'VentureColumnName',s.[VentureColumnId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- Imediacy -> Urgencies
    IF EXISTS(SELECT 1 FROM dbo.[Urgencies] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Urgencies',1;
    INSERT #R23Stats VALUES(N'Imediacy',N'Urgencies',0,0,0);
    CREATE TABLE #R23L10(
        [Id] int PRIMARY KEY,
        [UrgencyDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [UrgencyNumber] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L10 SELECT [Imediacy_Pkey],[ImediacyDesc],[ImediacyNo],[VentureType] FROM '+@Old+N'[Imediacy];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Imediacy',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L10 s;

    -- Durance -> Durations
    IF EXISTS(SELECT 1 FROM dbo.[Durations] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Durations',1;
    INSERT #R23Stats VALUES(N'Durance',N'Durations',0,0,0);
    CREATE TABLE #R23L11(
        [Id] int PRIMARY KEY,
        [DurationDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [DurationNumber] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L11 SELECT [Durance_Pkey],[DuranceDesc],[DuranceNo],[VentureType] FROM '+@Old+N'[Durance];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Durance',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L11 s;

    -- Intensity -> Intensities
    IF EXISTS(SELECT 1 FROM dbo.[Intensities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Intensities',1;
    INSERT #R23Stats VALUES(N'Intensity',N'Intensities',0,0,0);
    CREATE TABLE #R23L12(
        [Id] int PRIMARY KEY,
        [IntensityFactor] int NULL,
        [IntensityTitle] nvarchar(20) COLLATE DATABASE_DEFAULT NULL,
        [IntensityRange] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [VentureColumnId] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L12 SELECT [Intensity_Pkey],[IntensityFactor],[IntensityTitle],[IntensityRange],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureColumnNameId]=0 THEN NULL ELSE [VentureColumnNameId] END,[VentureType] FROM '+@Old+N'[Intensity];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Intensity',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L12 s;
    UPDATE s SET [VentureColumnId]=x.CorrectKey FROM #R23L12 s JOIN @ReferenceFix x
        ON x.Src=N'Intensity' AND x.OldId=s.Id AND x.FieldName=N'VentureColumnId' AND x.OldKey=s.[VentureColumnId];
    INSERT #R23Edge SELECT N'Intensity',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L12 s CROSS APPLY (VALUES
            (N'VentureColumnId',N'VentureColumnName',s.[VentureColumnId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- Compatibility -> Compatibilities
    IF EXISTS(SELECT 1 FROM dbo.[Compatibilities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Compatibilities',1;
    INSERT #R23Stats VALUES(N'Compatibility',N'Compatibilities',0,0,0);
    CREATE TABLE #R23L13(
        [Id] int PRIMARY KEY,
        [CompatibilityDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [CompatibilityNumber] int NULL,
        [VentureColumnId] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L13 SELECT [Compatibility_Pkey],[CompatibilityDesc],[CompatibilityNo],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureColumnNameId]=0 THEN NULL ELSE [VentureColumnNameId] END,[VentureType] FROM '+@Old+N'[Compatibility];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Compatibility',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L13 s;
    UPDATE s SET [VentureColumnId]=x.CorrectKey FROM #R23L13 s JOIN @ReferenceFix x
        ON x.Src=N'Compatibility' AND x.OldId=s.Id AND x.FieldName=N'VentureColumnId' AND x.OldKey=s.[VentureColumnId];
    INSERT #R23Edge SELECT N'Compatibility',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L13 s CROSS APPLY (VALUES
            (N'VentureColumnId',N'VentureColumnName',s.[VentureColumnId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- Complexity -> Complexities
    IF EXISTS(SELECT 1 FROM dbo.[Complexities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Complexities',1;
    INSERT #R23Stats VALUES(N'Complexity',N'Complexities',0,0,0);
    CREATE TABLE #R23L14(
        [Id] int PRIMARY KEY,
        [ComplexityDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [ComplexityNumber] int NULL);
    SET @Sql=N'INSERT #R23L14 SELECT [Complexity_Pkey],[ComplexityDesc],[ComplexityNo] FROM '+@Old+N'[Complexity];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Complexity',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L14 s;

    -- DominoAffect -> DominoEffects
    IF EXISTS(SELECT 1 FROM dbo.[DominoEffects] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: DominoEffects',1;
    INSERT #R23Stats VALUES(N'DominoAffect',N'DominoEffects',0,0,0);
    CREATE TABLE #R23L15(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [Score] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L15 SELECT [DominoAffectId],[Title],[Score],[VentureType] FROM '+@Old+N'[DominoAffect];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'DominoAffect',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L15 s;

    -- VenturePeriod -> VenturePeriods
    IF EXISTS(SELECT 1 FROM dbo.[VenturePeriods] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VenturePeriods',1;
    INSERT #R23Stats VALUES(N'VenturePeriod',N'VenturePeriods',0,0,0);
    CREATE TABLE #R23L16(
        [Id] int PRIMARY KEY,
        [StartDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [EndDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ClosePeriod] bit NULL,
        [PeriodDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [IsVisible] bit NULL,
        [RelatedId] int NULL);
    SET @Sql=N'INSERT #R23L16 SELECT [VenturePeriod_Pkey],[StartDate],[EndDate],[ClosePeriod],[PeriodDesc],[IsDisplay],[VenturePeriod_Fkey] FROM '+@Old+N'[VenturePeriod];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VenturePeriod',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L16 s;

    -- VentureColumnName -> VentureColumns
    IF EXISTS(SELECT 1 FROM dbo.[VentureColumns] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureColumns',1;
    INSERT #R23Stats VALUES(N'VentureColumnName',N'VentureColumns',0,0,0);
    CREATE TABLE #R23L17(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [FormDefinitionId] int NULL);
    SET @Sql=N'INSERT #R23L17 SELECT [Id],[Title],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblFormsId]=0 THEN NULL ELSE [TblFormsId] END FROM '+@Old+N'[VentureColumnName];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureColumnName',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L17 s;
    UPDATE s SET [FormDefinitionId]=x.CorrectKey FROM #R23L17 s JOIN @ReferenceFix x
        ON x.Src=N'VentureColumnName' AND x.OldId=s.Id AND x.FieldName=N'FormDefinitionId' AND x.OldKey=s.[FormDefinitionId];
    INSERT #R23Edge SELECT N'VentureColumnName',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L17 s CROSS APPLY (VALUES
            (N'FormDefinitionId',N'TblForms',s.[FormDefinitionId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- AffectDomain -> ImpactScopes
    IF EXISTS(SELECT 1 FROM dbo.[ImpactScopes] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ImpactScopes',1;
    INSERT #R23Stats VALUES(N'AffectDomain',N'ImpactScopes',0,0,0);
    CREATE TABLE #R23L18(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Score] int NULL,
        [VentureType] smallint NULL);
    SET @Sql=N'INSERT #R23L18 SELECT [AffectDomainId],[Title],[Score],[VentureType] FROM '+@Old+N'[AffectDomain];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'AffectDomain',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L18 s;

    -- Venture -> Ventures
    IF EXISTS(SELECT 1 FROM dbo.[Ventures] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Ventures',1;
    INSERT #R23Stats VALUES(N'Venture',N'Ventures',0,0,0);
    CREATE TABLE #R23L19(
        [Id] int PRIMARY KEY,
        [CreatedBy] int NULL,
        [PositionGuid] int NULL,
        [InternalRiskTypeId] int NULL,
        [UnitGuid] int NULL,
        [FormNumber] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [VentureType] smallint NULL,
        [Description] nvarchar(2000) COLLATE DATABASE_DEFAULT NULL,
        [VentureIdentity] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [DateWrite] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL,
        [ImpactId] smallint NULL,
        [SendType] smallint NULL,
        [PeriodId] int NULL,
        [VentureResponseId] int NULL,
        [TopReport] int NULL,
        [ManageChangeNo] nvarchar(11) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L19 SELECT [Venture_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [UserGroup_Fkey]=0 THEN NULL ELSE [UserGroup_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskTypeInside_Fkey]=0 THEN NULL ELSE [RiskTypeInside_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END,[FormNumber],[Vtype],[Descript],[VentureIdentity],[CreationDate],[DateWrite],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Impact_Fkey]=0 THEN NULL ELSE [Impact_Fkey] END,[TypeSend],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Period_Fkey]=0 THEN NULL ELSE [Period_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureResponse_Fkey]=0 THEN NULL ELSE [VentureResponse_Fkey] END,[TopReport],[ManageChangeNo] FROM '+@Old+N'[Venture];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Venture',s.Id,s.[CreatedBy],s.[UnitGuid],s.[PositionGuid],NULL,NULL,NULL,0 FROM #R23L19 s;
    UPDATE s SET [InternalRiskTypeId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'InternalRiskTypeId' AND x.OldKey=s.[InternalRiskTypeId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [ImpactId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'ImpactId' AND x.OldKey=s.[ImpactId];
    UPDATE s SET [PeriodId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'PeriodId' AND x.OldKey=s.[PeriodId];
    UPDATE s SET [VentureResponseId]=x.CorrectKey FROM #R23L19 s JOIN @ReferenceFix x
        ON x.Src=N'Venture' AND x.OldId=s.Id AND x.FieldName=N'VentureResponseId' AND x.OldKey=s.[VentureResponseId];
    INSERT #R23Edge SELECT N'Venture',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L19 s CROSS APPLY (VALUES
            (N'InternalRiskTypeId',N'RiskTypeInside',s.[InternalRiskTypeId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'ImpactId',N'Impact',s.[ImpactId]),
            (N'PeriodId',N'VenturePeriod',s.[PeriodId]),
            (N'VentureResponseId',N'VentureResponse',s.[VentureResponseId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- VentureRelation -> VentureRelations
    IF EXISTS(SELECT 1 FROM dbo.[VentureRelations] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureRelations',1;
    INSERT #R23Stats VALUES(N'VentureRelation',N'VentureRelations',0,0,0);
    CREATE TABLE #R23L20(
        [Id] int PRIMARY KEY,
        [RelationName] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [UnitGuid] int NULL);
    SET @Sql=N'INSERT #R23L20 SELECT [VentureRelation_Pkey],[VRName],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END FROM '+@Old+N'[VentureRelation];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureRelation',s.Id,NULL,s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L20 s;

    -- VentureControli -> VentureControls
    IF EXISTS(SELECT 1 FROM dbo.[VentureControls] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureControls',1;
    INSERT #R23Stats VALUES(N'VentureControli',N'VentureControls',0,0,0);
    CREATE TABLE #R23L21(
        [Id] int PRIMARY KEY,
        [VentureId] int NULL,
        [Description] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [Comment] nvarchar(2000) COLLATE DATABASE_DEFAULT NULL,
        [VentureControlStatusId] int NULL,
        [Number] nvarchar(20) COLLATE DATABASE_DEFAULT NULL,
        [ControlStatusDescription] nvarchar(300) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [VentureControlTypeId] int NULL,
        [LeadUnitGuid] int NULL,
        [VentureRelationList] nvarchar(300) COLLATE DATABASE_DEFAULT NULL,
        [DuplicatedId] int NULL,
        [ActionDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [FormDefinitionId] int NULL);
    SET @Sql=N'INSERT #R23L21 SELECT [VentureControli_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Venture_Fkey]=0 THEN NULL ELSE [Venture_Fkey] END,[VentureControli_Desc],[Comment],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureControliState_Fkey]=0 THEN NULL ELSE [VentureControliState_Fkey] END,[Number],[VentureControliStateDesc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[CreationDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureControliType_Fkey]=0 THEN NULL ELSE [VentureControliType_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [MainPursuer]=0 THEN NULL ELSE [MainPursuer] END,[VentureRelationList],[Duplicated_Fkey],[DateAction],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblFormsId]=0 THEN NULL ELSE [TblFormsId] END FROM '+@Old+N'[VentureControli];';
    EXEC(@Sql);
    UPDATE s SET FormDefinitionId=x.FormId FROM #R23L21 s JOIN @FormFix x ON x.ControlId=s.Id
        WHERE s.FormDefinitionId IS NULL OR s.FormDefinitionId NOT IN(3,4,5);
    INSERT #R23Issue SELECT N'VentureControli',Id,N'Invalid form or missing document',FormDefinitionId,N'TblForms'
        FROM #R23L21 WHERE FormDefinitionId IS NULL OR FormDefinitionId NOT IN(3,4,5) OR VentureId IS NULL;
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureControli',s.Id,s.[CreatedBy],s.[LeadUnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L21 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L21 s JOIN @ReferenceFix x
        ON x.Src=N'VentureControli' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId] AND s.FormDefinitionId=3;
    UPDATE s SET [VentureControlStatusId]=x.CorrectKey FROM #R23L21 s JOIN @ReferenceFix x
        ON x.Src=N'VentureControli' AND x.OldId=s.Id AND x.FieldName=N'VentureControlStatusId' AND x.OldKey=s.[VentureControlStatusId];
    UPDATE s SET [VentureControlTypeId]=x.CorrectKey FROM #R23L21 s JOIN @ReferenceFix x
        ON x.Src=N'VentureControli' AND x.OldId=s.Id AND x.FieldName=N'VentureControlTypeId' AND x.OldKey=s.[VentureControlTypeId];
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L21 s JOIN @ReferenceFix x
        ON x.Src=N'VentureControli' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalAssessmentDetailId' AND x.OldKey=s.[VentureId] AND s.FormDefinitionId=4;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L21 s JOIN @ReferenceFix x
        ON x.Src=N'VentureControli' AND x.OldId=s.Id AND x.FieldName=N'JobHazardId' AND x.OldKey=s.[VentureId] AND s.FormDefinitionId=5;
    INSERT #R23Edge SELECT N'VentureControli',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L21 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',CASE WHEN s.FormDefinitionId=3 THEN s.VentureId END),
            (N'VentureControlStatusId',N'VentureControliState',s.[VentureControlStatusId]),
            (N'VentureControlTypeId',N'VentureControliType',s.[VentureControlTypeId]),
            (N'FormDefinitionId',N'TblForms',s.[FormDefinitionId]),
            (N'EnvironmentalAssessmentDetailId',N'EnvFeatureAndEffectsDtl',CASE WHEN s.FormDefinitionId=4 THEN s.VentureId END),
            (N'JobHazardId',N'JobHazardsHdr',CASE WHEN s.FormDefinitionId=5 THEN s.VentureId END)) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureControli' AND e.FieldName=N'EnvironmentalAssessmentDetailId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureControli' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureControli' AND e.FieldName=N'JobHazardId' AND i.ParentKey IS NULL;

    -- VentureControliState -> VentureControlStatuses
    IF EXISTS(SELECT 1 FROM dbo.[VentureControlStatuses] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureControlStatuses',1;
    INSERT #R23Stats VALUES(N'VentureControliState',N'VentureControlStatuses',0,0,0);
    CREATE TABLE #R23L22(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L22 SELECT [VentureControliState_Pkey],[Description] FROM '+@Old+N'[VentureControliState];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureControliState',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L22 s;

    -- VentureControliType -> VentureControlTypes
    IF EXISTS(SELECT 1 FROM dbo.[VentureControlTypes] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureControlTypes',1;
    INSERT #R23Stats VALUES(N'VentureControliType',N'VentureControlTypes',0,0,0);
    CREATE TABLE #R23L23(
        [Id] int PRIMARY KEY,
        [ControlDescription] nvarchar(20) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L23 SELECT [VentureControliType_Pkey],[VentureControli_Desc] FROM '+@Old+N'[VentureControliType];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureControliType',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L23 s;

    -- RelationPersVenture -> VentureResponsibilities
    IF EXISTS(SELECT 1 FROM dbo.[VentureResponsibilities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureResponsibilities',1;
    INSERT #R23Stats VALUES(N'RelationPersVenture',N'VentureResponsibilities',0,0,0);
    CREATE TABLE #R23L24(
        [Id] int PRIMARY KEY,
        [PositionGuid] int NULL);
    SET @Sql=N'INSERT #R23L24 SELECT [RelationPersVenture_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END FROM '+@Old+N'[RelationPersVenture];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RelationPersVenture',s.Id,NULL,NULL,NULL,s.[PositionGuid],NULL,NULL,0 FROM #R23L24 s;

    -- RelationOfficeVenture -> VentureResponsibleUnits
    IF EXISTS(SELECT 1 FROM dbo.[VentureResponsibleUnits] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureResponsibleUnits',1;
    INSERT #R23Stats VALUES(N'RelationOfficeVenture',N'VentureResponsibleUnits',0,0,0);
    CREATE TABLE #R23L25(
        [Id] int PRIMARY KEY,
        [UnitGuid] int NULL,
        [VentureResponsibilityId] int NULL);
    SET @Sql=N'INSERT #R23L25 SELECT [RelationOfficeVenture_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RelationPersVenture_Fkey]=0 THEN NULL ELSE [RelationPersVenture_Fkey] END FROM '+@Old+N'[RelationOfficeVenture];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RelationOfficeVenture',s.Id,NULL,s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L25 s;
    UPDATE s SET [VentureResponsibilityId]=x.CorrectKey FROM #R23L25 s JOIN @ReferenceFix x
        ON x.Src=N'RelationOfficeVenture' AND x.OldId=s.Id AND x.FieldName=N'VentureResponsibilityId' AND x.OldKey=s.[VentureResponsibilityId];
    INSERT #R23Edge SELECT N'RelationOfficeVenture',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L25 s CROSS APPLY (VALUES
            (N'VentureResponsibilityId',N'RelationPersVenture',s.[VentureResponsibilityId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RelationOfficeVenture' AND e.FieldName=N'VentureResponsibilityId' AND i.ParentKey IS NULL;

    -- RiskTypeInside -> InternalRiskTypes
    IF EXISTS(SELECT 1 FROM dbo.[InternalRiskTypes] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: InternalRiskTypes',1;
    INSERT #R23Stats VALUES(N'RiskTypeInside',N'InternalRiskTypes',0,0,0);
    CREATE TABLE #R23L26(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Type] smallint NULL,
        [RiskGroupName] nvarchar(40) COLLATE DATABASE_DEFAULT NULL,
        [Comment1] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [Comment2] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L26 SELECT [RiskTypeInside_Pkey],[RiskTypeInside_Desc],[RiskTypeInside_Type],[RiskGroupName],[RiskTypeInside_Comment1],[RiskTypeInside_Comment2] FROM '+@Old+N'[RiskTypeInside];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskTypeInside',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L26 s;

    -- VentureResponse -> VentureResponses
    IF EXISTS(SELECT 1 FROM dbo.[VentureResponses] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureResponses',1;
    INSERT #R23Stats VALUES(N'VentureResponse',N'VentureResponses',0,0,0);
    CREATE TABLE #R23L27(
        [Id] int PRIMARY KEY,
        [ResponseDescription] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [ResponseType] smallint NULL);
    SET @Sql=N'INSERT #R23L27 SELECT [VentureResponse_Pkey],[ResponseDesc],[Response_Type] FROM '+@Old+N'[VentureResponse];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureResponse',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L27 s;

    -- VentureMerge -> VentureMerges
    IF EXISTS(SELECT 1 FROM dbo.[VentureMerges] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureMerges',1;
    INSERT #R23Stats VALUES(N'VentureMerge',N'VentureMerges',0,0,0);
    CREATE TABLE #R23L28(
        [Id] int PRIMARY KEY,
        [VentureId] int NULL,
        [RelatedId] int NULL,
        [CreatedBy] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [LastProcessStepId] int NULL);
    SET @Sql=N'INSERT #R23L28 SELECT [ID],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Venture_Fkey]=0 THEN NULL ELSE [Venture_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureMerge_Fkey]=0 THEN NULL ELSE [VentureMerge_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[CreationDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [lastFlwProcBox_Fkey]=0 THEN NULL ELSE [lastFlwProcBox_Fkey] END FROM '+@Old+N'[VentureMerge];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureMerge',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L28 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L28 s JOIN @ReferenceFix x
        ON x.Src=N'VentureMerge' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId];
    UPDATE s SET [RelatedId]=x.CorrectKey FROM #R23L28 s JOIN @ReferenceFix x
        ON x.Src=N'VentureMerge' AND x.OldId=s.Id AND x.FieldName=N'RelatedId' AND x.OldKey=s.[RelatedId];
    UPDATE s SET [LastProcessStepId]=x.CorrectKey FROM #R23L28 s JOIN @ReferenceFix x
        ON x.Src=N'VentureMerge' AND x.OldId=s.Id AND x.FieldName=N'LastProcessStepId' AND x.OldKey=s.[LastProcessStepId];
    INSERT #R23Edge SELECT N'VentureMerge',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L28 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',s.[VentureId]),
            (N'RelatedId',N'Venture',s.[RelatedId]),
            (N'LastProcessStepId',N'FlwProcessBox',s.[LastProcessStepId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureMerge' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;

    -- Strategies -> RiskStrategies
    IF EXISTS(SELECT 1 FROM dbo.[RiskStrategies] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskStrategies',1;
    INSERT #R23Stats VALUES(N'Strategies',N'RiskStrategies',0,0,0);
    CREATE TABLE #R23L29(
        [Id] int PRIMARY KEY,
        [LatinName] nvarchar(4) COLLATE DATABASE_DEFAULT NULL,
        [Title] nvarchar(70) COLLATE DATABASE_DEFAULT NULL,
        [QSPMScore] int NULL);
    SET @Sql=N'INSERT #R23L29 SELECT [Id],[LatinName],[Title],[QSPM_Score] FROM '+@Old+N'[Strategies];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Strategies',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L29 s;

    -- StraImpactItem -> StrategyImpactItems
    IF EXISTS(SELECT 1 FROM dbo.[StrategyImpactItems] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: StrategyImpactItems',1;
    INSERT #R23Stats VALUES(N'StraImpactItem',N'StrategyImpactItems',0,0,0);
    CREATE TABLE #R23L30(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Score] int NULL);
    SET @Sql=N'INSERT #R23L30 SELECT [Id],[Title],[Score] FROM '+@Old+N'[StraImpactItem];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'StraImpactItem',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L30 s;

    -- VentureStrategyImpact -> VentureStrategyImpacts
    IF EXISTS(SELECT 1 FROM dbo.[VentureStrategyImpacts] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureStrategyImpacts',1;
    INSERT #R23Stats VALUES(N'VentureStrategyImpact',N'VentureStrategyImpacts',0,0,0);
    CREATE TABLE #R23L31(
        [Id] int PRIMARY KEY,
        [VentureId] int NULL,
        [RiskStrategyId] int NULL,
        [StrategyImpactItemId] int NULL);
    SET @Sql=N'INSERT #R23L31 SELECT [Id],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [VentureId]=0 THEN NULL ELSE [VentureId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [StrategyId]=0 THEN NULL ELSE [StrategyId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ImpactItemId]=0 THEN NULL ELSE [ImpactItemId] END FROM '+@Old+N'[VentureStrategyImpact];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureStrategyImpact',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L31 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L31 s JOIN @ReferenceFix x
        ON x.Src=N'VentureStrategyImpact' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId];
    UPDATE s SET [RiskStrategyId]=x.CorrectKey FROM #R23L31 s JOIN @ReferenceFix x
        ON x.Src=N'VentureStrategyImpact' AND x.OldId=s.Id AND x.FieldName=N'RiskStrategyId' AND x.OldKey=s.[RiskStrategyId];
    UPDATE s SET [StrategyImpactItemId]=x.CorrectKey FROM #R23L31 s JOIN @ReferenceFix x
        ON x.Src=N'VentureStrategyImpact' AND x.OldId=s.Id AND x.FieldName=N'StrategyImpactItemId' AND x.OldKey=s.[StrategyImpactItemId];
    INSERT #R23Edge SELECT N'VentureStrategyImpact',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L31 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',s.[VentureId]),
            (N'RiskStrategyId',N'Strategies',s.[RiskStrategyId]),
            (N'StrategyImpactItemId',N'StraImpactItem',s.[StrategyImpactItemId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureStrategyImpact' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;

    -- RiskType -> RiskTypes
    IF EXISTS(SELECT 1 FROM dbo.[RiskTypes] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskTypes',1;
    INSERT #R23Stats VALUES(N'RiskType',N'RiskTypes',0,0,0);
    CREATE TABLE #R23L32(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(300) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [UnitGuid] int NULL);
    SET @Sql=N'INSERT #R23L32 SELECT [RiskType_Pkey],[RiskType_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblOffice_Fkey]=0 THEN NULL ELSE [TblOffice_Fkey] END FROM '+@Old+N'[RiskType];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskType',s.Id,s.[CreatedBy],s.[UnitGuid],NULL,NULL,NULL,NULL,@CopyRiskTypes FROM #R23L32 s;

    -- RiskMain -> RiskRecords
    IF EXISTS(SELECT 1 FROM dbo.[RiskRecords] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskRecords',1;
    INSERT #R23Stats VALUES(N'RiskMain',N'RiskRecords',0,0,0);
    CREATE TABLE #R23L33(
        [Id] int PRIMARY KEY,
        [RiskAssessmentFormId] int NULL,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [ProcessType] smallint NULL,
        [GroupDescription] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [Description] nvarchar(500) COLLATE DATABASE_DEFAULT NULL,
        [FirstConsequence] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [SecondConsequence] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [ThirdConsequence] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [Comment] nvarchar(max) COLLATE DATABASE_DEFAULT NULL,
        [TimeRisk] smallint NULL,
        [LocationType] smallint NULL,
        [Identity] smallint NULL,
        [InternalRiskTypeId] int NULL,
        [UnitGuid] int NULL,
        [RiskTypeId] int NULL);
    SET @Sql=N'INSERT #R23L33 SELECT [RiskMain_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskForms_Fkey]=0 THEN NULL ELSE [RiskForms_Fkey] END,[RiskMain_Date],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[RiskMain_pType],[RiskMain_GroupDesc],[RiskMain_Desc],[RiskMain_Payamad1],[RiskMain_Payamad2],[RiskMain_Payamad3],[RiskMain_Comment],[RiskMain_TimeRisk],[RiskMain_LocationType],[RiskMain_Identity],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskTypeInside_Fkey]=0 THEN NULL ELSE [RiskTypeInside_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskType_Fkey]=0 THEN NULL ELSE [RiskType_Fkey] END FROM '+@Old+N'[RiskMain];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskMain',s.Id,s.[CreatedBy],s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L33 s;
    UPDATE s SET [RiskAssessmentFormId]=x.CorrectKey FROM #R23L33 s JOIN @ReferenceFix x
        ON x.Src=N'RiskMain' AND x.OldId=s.Id AND x.FieldName=N'RiskAssessmentFormId' AND x.OldKey=s.[RiskAssessmentFormId];
    UPDATE s SET [InternalRiskTypeId]=x.CorrectKey FROM #R23L33 s JOIN @ReferenceFix x
        ON x.Src=N'RiskMain' AND x.OldId=s.Id AND x.FieldName=N'InternalRiskTypeId' AND x.OldKey=s.[InternalRiskTypeId];
    UPDATE s SET [RiskTypeId]=x.CorrectKey FROM #R23L33 s JOIN @ReferenceFix x
        ON x.Src=N'RiskMain' AND x.OldId=s.Id AND x.FieldName=N'RiskTypeId' AND x.OldKey=s.[RiskTypeId];
    INSERT #R23Edge SELECT N'RiskMain',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L33 s CROSS APPLY (VALUES
            (N'RiskAssessmentFormId',N'RiskForms',s.[RiskAssessmentFormId]),
            (N'InternalRiskTypeId',N'RiskTypeInside',s.[InternalRiskTypeId]),
            (N'RiskTypeId',N'RiskType',s.[RiskTypeId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- EnvFeatureAndEffectsHdr -> EnvironmentalAssessments
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalAssessments] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalAssessments',1;
    INSERT #R23Stats VALUES(N'EnvFeatureAndEffectsHdr',N'EnvironmentalAssessments',0,0,0);
    CREATE TABLE #R23L34(
        [Id] int PRIMARY KEY,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [Year] int NULL,
        [CreatedBy] int NULL,
        [ProcessLevelId] int NULL,
        [UnitGuid] int NULL,
        [ProcessType] smallint NULL,
        [SendType] smallint NULL,
        [FormNumber] nvarchar(10) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L34 SELECT [EnvFeatureAndEffectsHdr_Pkey],[EnvFeatureAndEffectsHdr_Date],[EnvFeatureAndEffectsHdr_Year],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [User_Fkey]=0 THEN NULL ELSE [User_Fkey] END,[ProcessLevel_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END,[EnvFeatureAndEffectsHdr_Ptype],[TypeSend],[FormNumber] FROM '+@Old+N'[EnvFeatureAndEffectsHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvFeatureAndEffectsHdr',s.Id,s.[CreatedBy],s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L34 s;

    -- Probability -> Probabilities
    IF EXISTS(SELECT 1 FROM dbo.[Probabilities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Probabilities',1;
    INSERT #R23Stats VALUES(N'Probability',N'Probabilities',0,0,0);
    CREATE TABLE #R23L35(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Abbreviation] nvarchar(1) COLLATE DATABASE_DEFAULT NULL,
        [LatinDesc] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Comment] nvarchar(200) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L35 SELECT [Probability_Pkey],[Probability_FarsiDesc],[Probability_Abbreviation],[Probability_LatinDesc],[Probability_Comment] FROM '+@Old+N'[Probability];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Probability',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L35 s;

    -- Consequence -> Consequences
    IF EXISTS(SELECT 1 FROM dbo.[Consequences] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Consequences',1;
    INSERT #R23Stats VALUES(N'Consequence',N'Consequences',0,0,0);
    CREATE TABLE #R23L36(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Number] int NULL,
        [LatinDesc] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Comment] nvarchar(200) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L36 SELECT [Consequence_Pkey],[Consequence_FarsiDesc],[Consequence_Number],[Consequence_LatinDesc],[Consequence_Comment] FROM '+@Old+N'[Consequence];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Consequence',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L36 s;

    -- IdentityHdr -> RiskIdentifications
    IF EXISTS(SELECT 1 FROM dbo.[RiskIdentifications] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskIdentifications',1;
    INSERT #R23Stats VALUES(N'IdentityHdr',N'RiskIdentifications',0,0,0);
    CREATE TABLE #R23L37(
        [Id] int PRIMARY KEY,
        [RiskDetailId] int NULL,
        [RiskHeaderId] int NULL,
        [LocationType] smallint NULL,
        [Comment] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [TimeRisk] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Identity] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [InternalRiskTypeIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [InternalRiskApproachIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [InternalRiskTypeId] int NULL);
    SET @Sql=N'INSERT #R23L37 SELECT [IdentityHdr_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskDtl_Fkey]=0 THEN NULL ELSE [RiskDtl_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskHdr_Fkey]=0 THEN NULL ELSE [RiskHdr_Fkey] END,[IdentityHdr_LocationType],[IdentityHdr_Comment],[IdentityHdr_TimeRisk],[IdentityHdr_Identity],[IdentityHdr_Date],[RiskTypeInside_ListFkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[RiskTypeInside_ListRoykardFkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskTypeInside_Fkey]=0 THEN NULL ELSE [RiskTypeInside_Fkey] END FROM '+@Old+N'[IdentityHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'IdentityHdr',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L37 s;
    UPDATE s SET [RiskDetailId]=x.CorrectKey FROM #R23L37 s JOIN @ReferenceFix x
        ON x.Src=N'IdentityHdr' AND x.OldId=s.Id AND x.FieldName=N'RiskDetailId' AND x.OldKey=s.[RiskDetailId];
    UPDATE s SET [RiskHeaderId]=x.CorrectKey FROM #R23L37 s JOIN @ReferenceFix x
        ON x.Src=N'IdentityHdr' AND x.OldId=s.Id AND x.FieldName=N'RiskHeaderId' AND x.OldKey=s.[RiskHeaderId];
    UPDATE s SET [InternalRiskTypeId]=x.CorrectKey FROM #R23L37 s JOIN @ReferenceFix x
        ON x.Src=N'IdentityHdr' AND x.OldId=s.Id AND x.FieldName=N'InternalRiskTypeId' AND x.OldKey=s.[InternalRiskTypeId];
    INSERT #R23Edge SELECT N'IdentityHdr',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L37 s CROSS APPLY (VALUES
            (N'RiskDetailId',N'RiskDtl',s.[RiskDetailId]),
            (N'RiskHeaderId',N'RiskHdr',s.[RiskHeaderId]),
            (N'InternalRiskTypeId',N'RiskTypeInside',s.[InternalRiskTypeId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'IdentityHdr' AND e.FieldName=N'RiskDetailId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'IdentityHdr' AND e.FieldName=N'RiskHeaderId' AND i.ParentKey IS NULL;

    -- Approach -> Approaches
    IF EXISTS(SELECT 1 FROM dbo.[Approaches] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Approaches',1;
    INSERT #R23Stats VALUES(N'Approach',N'Approaches',0,0,0);
    CREATE TABLE #R23L38(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [ProcessType] smallint NULL);
    SET @Sql=N'INSERT #R23L38 SELECT [Approach_Pkey],[Approach_Desc],[Approach_pType] FROM '+@Old+N'[Approach];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'Approach',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L38 s;

    -- ForceRisk -> RiskSeverities
    IF EXISTS(SELECT 1 FROM dbo.[RiskSeverities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskSeverities',1;
    INSERT #R23Stats VALUES(N'ForceRisk',N'RiskSeverities',0,0,0);
    CREATE TABLE #R23L39(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Abbreviation] nvarchar(2) COLLATE DATABASE_DEFAULT NULL,
        [ApproachId] int NULL,
        [IsFormIdentity] bit NULL);
    SET @Sql=N'INSERT #R23L39 SELECT [ForceRisk_Pkey],[ForceRisk_Desc],[ForceRisk_Abbreviation],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Approach_Fkey]=0 THEN NULL ELSE [Approach_Fkey] END,[ForceRisk_IsFormIdentity] FROM '+@Old+N'[ForceRisk];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'ForceRisk',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L39 s;
    UPDATE s SET [ApproachId]=x.CorrectKey FROM #R23L39 s JOIN @ReferenceFix x
        ON x.Src=N'ForceRisk' AND x.OldId=s.Id AND x.FieldName=N'ApproachId' AND x.OldKey=s.[ApproachId];
    INSERT #R23Edge SELECT N'ForceRisk',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L39 s CROSS APPLY (VALUES
            (N'ApproachId',N'Approach',s.[ApproachId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- GradeRisk -> RiskGrades
    IF EXISTS(SELECT 1 FROM dbo.[RiskGrades] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskGrades',1;
    INSERT #R23Stats VALUES(N'GradeRisk',N'RiskGrades',0,0,0);
    CREATE TABLE #R23L40(
        [Id] int PRIMARY KEY,
        [ProbabilityId] int NULL,
        [RiskSeverityId] int NULL,
        [ConsequenceId] int NULL);
    SET @Sql=N'INSERT #R23L40 SELECT [GradeRisk_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Probability_Fkey]=0 THEN NULL ELSE [Probability_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ForceRisk_Fkey]=0 THEN NULL ELSE [ForceRisk_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Consequence_Fkey]=0 THEN NULL ELSE [Consequence_Fkey] END FROM '+@Old+N'[GradeRisk];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'GradeRisk',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L40 s;
    UPDATE s SET [ProbabilityId]=x.CorrectKey FROM #R23L40 s JOIN @ReferenceFix x
        ON x.Src=N'GradeRisk' AND x.OldId=s.Id AND x.FieldName=N'ProbabilityId' AND x.OldKey=s.[ProbabilityId];
    UPDATE s SET [RiskSeverityId]=x.CorrectKey FROM #R23L40 s JOIN @ReferenceFix x
        ON x.Src=N'GradeRisk' AND x.OldId=s.Id AND x.FieldName=N'RiskSeverityId' AND x.OldKey=s.[RiskSeverityId];
    UPDATE s SET [ConsequenceId]=x.CorrectKey FROM #R23L40 s JOIN @ReferenceFix x
        ON x.Src=N'GradeRisk' AND x.OldId=s.Id AND x.FieldName=N'ConsequenceId' AND x.OldKey=s.[ConsequenceId];
    INSERT #R23Edge SELECT N'GradeRisk',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L40 s CROSS APPLY (VALUES
            (N'ProbabilityId',N'Probability',s.[ProbabilityId]),
            (N'RiskSeverityId',N'ForceRisk',s.[RiskSeverityId]),
            (N'ConsequenceId',N'Consequence',s.[ConsequenceId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- RiskDtl -> RiskDetails
    IF EXISTS(SELECT 1 FROM dbo.[RiskDetails] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskDetails',1;
    INSERT #R23Stats VALUES(N'RiskDtl',N'RiskDetails',0,0,0);
    CREATE TABLE #R23L41(
        [Id] int PRIMARY KEY,
        [RiskHeaderId] int NULL,
        [Description] nvarchar(200) COLLATE DATABASE_DEFAULT NULL,
        [RiskTypeId] int NULL,
        [ConsequenceId] int NULL,
        [ProbabilityId] int NULL,
        [ExternalFormId] int NULL,
        [AmelType] smallint NULL,
        [ApproachIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L41 SELECT [RiskDtl_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskHdr_Fkey]=0 THEN NULL ELSE [RiskHdr_Fkey] END,[RiskDtl_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskType_Fkey]=0 THEN NULL ELSE [RiskType_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Consequence_Fkey]=0 THEN NULL ELSE [Consequence_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Probability_Fkey]=0 THEN NULL ELSE [Probability_Fkey] END,[FormOuter_Fkey],[RiskDtl_AmelType],[Approach_ListFkey] FROM '+@Old+N'[RiskDtl];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskDtl',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L41 s;
    UPDATE s SET [RiskHeaderId]=x.CorrectKey FROM #R23L41 s JOIN @ReferenceFix x
        ON x.Src=N'RiskDtl' AND x.OldId=s.Id AND x.FieldName=N'RiskHeaderId' AND x.OldKey=s.[RiskHeaderId];
    UPDATE s SET [RiskTypeId]=x.CorrectKey FROM #R23L41 s JOIN @ReferenceFix x
        ON x.Src=N'RiskDtl' AND x.OldId=s.Id AND x.FieldName=N'RiskTypeId' AND x.OldKey=s.[RiskTypeId];
    UPDATE s SET [ConsequenceId]=x.CorrectKey FROM #R23L41 s JOIN @ReferenceFix x
        ON x.Src=N'RiskDtl' AND x.OldId=s.Id AND x.FieldName=N'ConsequenceId' AND x.OldKey=s.[ConsequenceId];
    UPDATE s SET [ProbabilityId]=x.CorrectKey FROM #R23L41 s JOIN @ReferenceFix x
        ON x.Src=N'RiskDtl' AND x.OldId=s.Id AND x.FieldName=N'ProbabilityId' AND x.OldKey=s.[ProbabilityId];
    INSERT #R23Edge SELECT N'RiskDtl',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L41 s CROSS APPLY (VALUES
            (N'RiskHeaderId',N'RiskHdr',s.[RiskHeaderId]),
            (N'RiskTypeId',N'RiskType',s.[RiskTypeId]),
            (N'ConsequenceId',N'Consequence',s.[ConsequenceId]),
            (N'ProbabilityId',N'Probability',s.[ProbabilityId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskDtl' AND e.FieldName=N'RiskHeaderId' AND i.ParentKey IS NULL;

    -- RiskAnalize -> RiskAnalyses
    IF EXISTS(SELECT 1 FROM dbo.[RiskAnalyses] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskAnalyses',1;
    INSERT #R23Stats VALUES(N'RiskAnalize',N'RiskAnalyses',0,0,0);
    CREATE TABLE #R23L42(
        [Id] int PRIMARY KEY,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [Number] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [RiskRecordId] int NULL,
        [ConsequenceId] int NULL,
        [ProbabilityId] int NULL,
        [ApproachIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL);
    SET @Sql=N'INSERT #R23L42 SELECT [RiskAnalize_Pkey],[RiskAnalize_Date],[RiskAnalize_No],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskMain_Fkey]=0 THEN NULL ELSE [RiskMain_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Consequence_Fkey]=0 THEN NULL ELSE [Consequence_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Probability_Fkey]=0 THEN NULL ELSE [Probability_Fkey] END,[Approach_ListFkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END FROM '+@Old+N'[RiskAnalize];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskAnalize',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L42 s;
    UPDATE s SET [RiskRecordId]=x.CorrectKey FROM #R23L42 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalize' AND x.OldId=s.Id AND x.FieldName=N'RiskRecordId' AND x.OldKey=s.[RiskRecordId];
    UPDATE s SET [ConsequenceId]=x.CorrectKey FROM #R23L42 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalize' AND x.OldId=s.Id AND x.FieldName=N'ConsequenceId' AND x.OldKey=s.[ConsequenceId];
    UPDATE s SET [ProbabilityId]=x.CorrectKey FROM #R23L42 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalize' AND x.OldId=s.Id AND x.FieldName=N'ProbabilityId' AND x.OldKey=s.[ProbabilityId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L42 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalize' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L42 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalize' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    INSERT #R23Edge SELECT N'RiskAnalize',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L42 s CROSS APPLY (VALUES
            (N'RiskRecordId',N'RiskMain',s.[RiskRecordId]),
            (N'ConsequenceId',N'Consequence',s.[ConsequenceId]),
            (N'ProbabilityId',N'Probability',s.[ProbabilityId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskAnalize' AND e.FieldName=N'RiskRecordId' AND i.ParentKey IS NULL;

    -- WorkFlow -> Workflows
    IF EXISTS(SELECT 1 FROM dbo.[Workflows] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: Workflows',1;
    INSERT #R23Stats VALUES(N'WorkFlow',N'Workflows',0,0,0);
    CREATE TABLE #R23L43(
        [Id] int PRIMARY KEY,
        [FormDefinitionId] int NULL,
        [MasterId] int NULL,
        [DetailId] int NULL,
        [ProcessStepId] int NULL,
        [ReceiverPositionGuid] int NULL,
        [SenderPositionGuid] int NULL,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [Time] nvarchar(8) COLLATE DATABASE_DEFAULT NULL,
        [Comment] nvarchar(500) COLLATE DATABASE_DEFAULT NULL,
        [IsRead] bit NULL,
        [SendType] smallint NULL,
        [ReceivedDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ReceivedTime] nvarchar(8) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L43 SELECT [WorkFlow_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblForms_Fkey]=0 THEN NULL ELSE [TblForms_Fkey] END,[TblMaster_Fkey],[TblDetail_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_GetId]=0 THEN NULL ELSE [Personeli_GetId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_GiveId]=0 THEN NULL ELSE [Personeli_GiveId] END,[WorkFlow_Date],[WorkFlow_Time],[Comment],[WorkFlow_IsRead],[WorkFlow_TypeSend],[WorkFlow_GetDate],[WorkFlow_GetTime] FROM '+@Old+N'[WorkFlow];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'WorkFlow',s.Id,NULL,NULL,NULL,s.[SenderPositionGuid],s.[ReceiverPositionGuid],NULL,0 FROM #R23L43 s;
    UPDATE s SET [FormDefinitionId]=x.CorrectKey FROM #R23L43 s JOIN @ReferenceFix x
        ON x.Src=N'WorkFlow' AND x.OldId=s.Id AND x.FieldName=N'FormDefinitionId' AND x.OldKey=s.[FormDefinitionId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L43 s JOIN @ReferenceFix x
        ON x.Src=N'WorkFlow' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    INSERT #R23Edge SELECT N'WorkFlow',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L43 s CROSS APPLY (VALUES
            (N'FormDefinitionId',N'TblForms',s.[FormDefinitionId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- HazarsType -> HazardTypes
    IF EXISTS(SELECT 1 FROM dbo.[HazardTypes] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: HazardTypes',1;
    INSERT #R23Stats VALUES(N'HazarsType',N'HazardTypes',0,0,0);
    CREATE TABLE #R23L44(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(50) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L44 SELECT [Id],[Title] FROM '+@Old+N'[HazarsType];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'HazarsType',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L44 s;

    -- JobHazardsHdr -> JobHazards
    IF EXISTS(SELECT 1 FROM dbo.[JobHazards] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: JobHazards',1;
    INSERT #R23Stats VALUES(N'JobHazardsHdr',N'JobHazards',0,0,0);
    CREATE TABLE #R23L45(
        [Id] int PRIMARY KEY,
        [CreatedBy] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [Title] nvarchar(500) COLLATE DATABASE_DEFAULT NULL,
        [HazardTypeId] int NULL,
        [UnitGuid] int NULL,
        [FormNumber] int NULL,
        [FormDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ProcessPeriodId] int NULL,
        [ProcessStepId] int NULL,
        [NormalType] smallint NULL,
        [SendType] smallint NULL,
        [JobHazardPeriodId] int NULL);
    SET @Sql=N'INSERT #R23L45 SELECT [Id],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Creator]=0 THEN NULL ELSE [Creator] END,[CreationDate],[Title],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [HazarsTypeId]=0 THEN NULL ELSE [HazarsTypeId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [OfficeId]=0 THEN NULL ELSE [OfficeId] END,[FormNumber],[FormDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdrId]=0 THEN NULL ELSE [ProcessDorehHdrId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcBoxId]=0 THEN NULL ELSE [FlwProcBoxId] END,[NormalType],[TypeSend],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [JobHazardsPeriodId]=0 THEN NULL ELSE [JobHazardsPeriodId] END FROM '+@Old+N'[JobHazardsHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'JobHazardsHdr',s.Id,s.[CreatedBy],s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L45 s;
    UPDATE s SET [HazardTypeId]=x.CorrectKey FROM #R23L45 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsHdr' AND x.OldId=s.Id AND x.FieldName=N'HazardTypeId' AND x.OldKey=s.[HazardTypeId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L45 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L45 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [JobHazardPeriodId]=x.CorrectKey FROM #R23L45 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsHdr' AND x.OldId=s.Id AND x.FieldName=N'JobHazardPeriodId' AND x.OldKey=s.[JobHazardPeriodId];
    INSERT #R23Edge SELECT N'JobHazardsHdr',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L45 s CROSS APPLY (VALUES
            (N'HazardTypeId',N'HazarsType',s.[HazardTypeId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'JobHazardPeriodId',N'JobHazardsPeriod',s.[JobHazardPeriodId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- RiskHdr -> RiskHeaders
    IF EXISTS(SELECT 1 FROM dbo.[RiskHeaders] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskHeaders',1;
    INSERT #R23Stats VALUES(N'RiskHdr',N'RiskHeaders',0,0,0);
    CREATE TABLE #R23L46(
        [Id] int PRIMARY KEY,
        [CreatedBy] int NULL,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [Number] int NULL,
        [UnitGuid] int NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL,
        [RiskAssessmentFormId] int NULL,
        [ExternalFormHeaderId] int NULL);
    SET @Sql=N'INSERT #R23L46 SELECT [RiskHdr_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[RiskHdr_Date],[RiskHdr_No],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblOffice_Fkey]=0 THEN NULL ELSE [TblOffice_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskForms_Fkey]=0 THEN NULL ELSE [RiskForms_Fkey] END,[FormHdrOuter_Fkey] FROM '+@Old+N'[RiskHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskHdr',s.Id,s.[CreatedBy],s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L46 s;
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L46 s JOIN @ReferenceFix x
        ON x.Src=N'RiskHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L46 s JOIN @ReferenceFix x
        ON x.Src=N'RiskHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [RiskAssessmentFormId]=x.CorrectKey FROM #R23L46 s JOIN @ReferenceFix x
        ON x.Src=N'RiskHdr' AND x.OldId=s.Id AND x.FieldName=N'RiskAssessmentFormId' AND x.OldKey=s.[RiskAssessmentFormId];
    INSERT #R23Edge SELECT N'RiskHdr',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L46 s CROSS APPLY (VALUES
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'RiskAssessmentFormId',N'RiskForms',s.[RiskAssessmentFormId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- TblConvertRisk -> RiskConversions
    IF EXISTS(SELECT 1 FROM dbo.[RiskConversions] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskConversions',1;
    INSERT #R23Stats VALUES(N'TblConvertRisk',N'RiskConversions',0,0,0);
    CREATE TABLE #R23L47(
        [Id] int PRIMARY KEY,
        [Type] nvarchar(300) COLLATE DATABASE_DEFAULT NULL,
        [Description] nvarchar(max) COLLATE DATABASE_DEFAULT NULL,
        [Probability] nvarchar(2) COLLATE DATABASE_DEFAULT NULL,
        [Consequence] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [MitigationActions] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [RiskHeaderId] int NULL,
        [CreatedBy] int NULL,
        [Comment] nvarchar(max) COLLATE DATABASE_DEFAULT NULL,
        [PriorMitigationActions] nvarchar(max) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L47 SELECT [TblConvertRisk_Pkey],[Type],[Description],[Probability],[Consequence],[RiskActions],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskHdr_Fkey]=0 THEN NULL ELSE [RiskHdr_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[Comment],[RiskActionsPerior] FROM '+@Old+N'[TblConvertRisk];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'TblConvertRisk',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L47 s;
    UPDATE s SET [RiskHeaderId]=x.CorrectKey FROM #R23L47 s JOIN @ReferenceFix x
        ON x.Src=N'TblConvertRisk' AND x.OldId=s.Id AND x.FieldName=N'RiskHeaderId' AND x.OldKey=s.[RiskHeaderId];
    INSERT #R23Edge SELECT N'TblConvertRisk',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L47 s CROSS APPLY (VALUES
            (N'RiskHeaderId',N'RiskHdr',s.[RiskHeaderId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'TblConvertRisk' AND e.FieldName=N'RiskHeaderId' AND i.ParentKey IS NULL;

    -- JobHazardsAnalize -> JobHazardAnalyses
    IF EXISTS(SELECT 1 FROM dbo.[JobHazardAnalyses] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: JobHazardAnalyses',1;
    INSERT #R23Stats VALUES(N'JobHazardsAnalize',N'JobHazardAnalyses',0,0,0);
    CREATE TABLE #R23L48(
        [Id] int PRIMARY KEY,
        [JobHazardId] int NULL,
        [VentureProbabilityId] int NULL,
        [IntensityId] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [JobHazardPeriodId] int NULL,
        [SendType] smallint NULL);
    SET @Sql=N'INSERT #R23L48 SELECT [Id],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [JobHazardsHdrId]=0 THEN NULL ELSE [JobHazardsHdrId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [TblProbabilityId]=0 THEN NULL ELSE [TblProbabilityId] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [IntensityId]=0 THEN NULL ELSE [IntensityId] END,[CreationDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Creator]=0 THEN NULL ELSE [Creator] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [JobHazardsPeriodId]=0 THEN NULL ELSE [JobHazardsPeriodId] END,[TypeSend] FROM '+@Old+N'[JobHazardsAnalize];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'JobHazardsAnalize',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L48 s;
    UPDATE s SET [JobHazardId]=x.CorrectKey FROM #R23L48 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsAnalize' AND x.OldId=s.Id AND x.FieldName=N'JobHazardId' AND x.OldKey=s.[JobHazardId];
    UPDATE s SET [VentureProbabilityId]=x.CorrectKey FROM #R23L48 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsAnalize' AND x.OldId=s.Id AND x.FieldName=N'VentureProbabilityId' AND x.OldKey=s.[VentureProbabilityId];
    UPDATE s SET [IntensityId]=x.CorrectKey FROM #R23L48 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsAnalize' AND x.OldId=s.Id AND x.FieldName=N'IntensityId' AND x.OldKey=s.[IntensityId];
    UPDATE s SET [JobHazardPeriodId]=x.CorrectKey FROM #R23L48 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsAnalize' AND x.OldId=s.Id AND x.FieldName=N'JobHazardPeriodId' AND x.OldKey=s.[JobHazardPeriodId];
    INSERT #R23Edge SELECT N'JobHazardsAnalize',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L48 s CROSS APPLY (VALUES
            (N'JobHazardId',N'JobHazardsHdr',s.[JobHazardId]),
            (N'VentureProbabilityId',N'Tbl_Probability',s.[VentureProbabilityId]),
            (N'IntensityId',N'Intensity',s.[IntensityId]),
            (N'JobHazardPeriodId',N'JobHazardsPeriod',s.[JobHazardPeriodId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'JobHazardsAnalize' AND e.FieldName=N'JobHazardId' AND i.ParentKey IS NULL;

    -- JobHazardsPeriod -> JobHazardPeriods
    IF EXISTS(SELECT 1 FROM dbo.[JobHazardPeriods] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: JobHazardPeriods',1;
    INSERT #R23Stats VALUES(N'JobHazardsPeriod',N'JobHazardPeriods',0,0,0);
    CREATE TABLE #R23L49(
        [Id] int PRIMARY KEY,
        [StartDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [EndDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ClosePeriod] bit NULL,
        [PeriodDescription] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [IsVisible] bit NULL,
        [JobHazardPeriodId] int NULL);
    SET @Sql=N'INSERT #R23L49 SELECT [Id],[StartDate],[EndDate],[ClosePeriod],[PeriodDesc],[IsDisplay],[JobHazardsPeriodId] FROM '+@Old+N'[JobHazardsPeriod];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'JobHazardsPeriod',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L49 s;

    -- AccessRiskForms -> RiskFormPermissions
    IF EXISTS(SELECT 1 FROM dbo.[RiskFormPermissions] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskFormPermissions',1;
    INSERT #R23Stats VALUES(N'AccessRiskForms',N'RiskFormPermissions',0,0,0);
    CREATE TABLE #R23L50(
        [Id] int PRIMARY KEY,
        [RiskAssessmentFormId] int NULL,
        [PositionGuid] int NULL);
    SET @Sql=N'INSERT #R23L50 SELECT [AccessRiskForms_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskForms_Fkey]=0 THEN NULL ELSE [RiskForms_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END FROM '+@Old+N'[AccessRiskForms];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'AccessRiskForms',s.Id,NULL,NULL,NULL,s.[PositionGuid],NULL,NULL,0 FROM #R23L50 s;
    UPDATE s SET [RiskAssessmentFormId]=x.CorrectKey FROM #R23L50 s JOIN @ReferenceFix x
        ON x.Src=N'AccessRiskForms' AND x.OldId=s.Id AND x.FieldName=N'RiskAssessmentFormId' AND x.OldKey=s.[RiskAssessmentFormId];
    INSERT #R23Edge SELECT N'AccessRiskForms',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L50 s CROSS APPLY (VALUES
            (N'RiskAssessmentFormId',N'RiskForms',s.[RiskAssessmentFormId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;

    -- ControlDtl -> ControlDetails
    IF EXISTS(SELECT 1 FROM dbo.[ControlDetails] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ControlDetails',1;
    INSERT #R23Stats VALUES(N'ControlDtl',N'ControlDetails',0,0,0);
    CREATE TABLE #R23L51(
        [Id] int PRIMARY KEY,
        [ControlHeaderId] int NULL,
        [StartDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [EndDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ProjectDetailId] int NULL,
        [Description] nvarchar(300) COLLATE DATABASE_DEFAULT NULL,
        [Resources] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [ExecutorPositionGuid] int NULL);
    SET @Sql=N'INSERT #R23L51 SELECT [ControlDtl_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ControlHdr_Fkey]=0 THEN NULL ELSE [ControlHdr_Fkey] END,[ControlDtl_StartDate],[ControlDtl_EndDate],[ProjectDtl_Fkey],[ControlDtl_Desc],[ControlDtl_Manabe],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [PersonelExecute_Fkey]=0 THEN NULL ELSE [PersonelExecute_Fkey] END FROM '+@Old+N'[ControlDtl];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'ControlDtl',s.Id,NULL,NULL,NULL,NULL,NULL,s.[ExecutorPositionGuid],0 FROM #R23L51 s;
    UPDATE s SET [ControlHeaderId]=x.CorrectKey FROM #R23L51 s JOIN @ReferenceFix x
        ON x.Src=N'ControlDtl' AND x.OldId=s.Id AND x.FieldName=N'ControlHeaderId' AND x.OldKey=s.[ControlHeaderId];
    INSERT #R23Edge SELECT N'ControlDtl',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L51 s CROSS APPLY (VALUES
            (N'ControlHeaderId',N'ControlHdr',s.[ControlHeaderId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'ControlDtl' AND e.FieldName=N'ControlHeaderId' AND i.ParentKey IS NULL;

    -- ControlHdr -> ControlHeaders
    IF EXISTS(SELECT 1 FROM dbo.[ControlHeaders] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ControlHeaders',1;
    INSERT #R23Stats VALUES(N'ControlHdr',N'ControlHeaders',0,0,0);
    CREATE TABLE #R23L52(
        [Id] int PRIMARY KEY,
        [CreatedBy] int NULL,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ProjectId] int NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL,
        [Number] int NULL,
        [RiskDetailId] int NULL,
        [RiskHeaderId] int NULL);
    SET @Sql=N'INSERT #R23L52 SELECT [ControlHdr_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[ControlHdr_Date],[Project_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END,[ControlHdr_Number],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskDtl_Fkey]=0 THEN NULL ELSE [RiskDtl_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskHdr_Fkey]=0 THEN NULL ELSE [RiskHdr_Fkey] END FROM '+@Old+N'[ControlHdr];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'ControlHdr',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L52 s;
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L52 s JOIN @ReferenceFix x
        ON x.Src=N'ControlHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L52 s JOIN @ReferenceFix x
        ON x.Src=N'ControlHdr' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [RiskDetailId]=x.CorrectKey FROM #R23L52 s JOIN @ReferenceFix x
        ON x.Src=N'ControlHdr' AND x.OldId=s.Id AND x.FieldName=N'RiskDetailId' AND x.OldKey=s.[RiskDetailId];
    UPDATE s SET [RiskHeaderId]=x.CorrectKey FROM #R23L52 s JOIN @ReferenceFix x
        ON x.Src=N'ControlHdr' AND x.OldId=s.Id AND x.FieldName=N'RiskHeaderId' AND x.OldKey=s.[RiskHeaderId];
    INSERT #R23Edge SELECT N'ControlHdr',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L52 s CROSS APPLY (VALUES
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'RiskDetailId',N'RiskDtl',s.[RiskDetailId]),
            (N'RiskHeaderId',N'RiskHdr',s.[RiskHeaderId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'ControlHdr' AND e.FieldName=N'RiskDetailId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'ControlHdr' AND e.FieldName=N'RiskHeaderId' AND i.ParentKey IS NULL;

    -- DtlStructure -> ImportFields
    IF EXISTS(SELECT 1 FROM dbo.[ImportFields] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ImportFields',1;
    INSERT #R23Stats VALUES(N'DtlStructure',N'ImportFields',0,0,0);
    CREATE TABLE #R23L53(
        [Id] int PRIMARY KEY,
        [ImportLayoutId] int NULL,
        [RowNumber] int NULL,
        [LName] nvarchar(20) COLLATE DATABASE_DEFAULT NULL,
        [FName] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [FieldType] smallint NULL,
        [ColumnNumber] int NULL,
        [CharacterCount] int NULL,
        [StartIndex] int NULL);
    SET @Sql=N'INSERT #R23L53 SELECT [DtlStructure_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [HdrStructure_Fkey]=0 THEN NULL ELSE [HdrStructure_Fkey] END,[DtlStructure_Radif],[DtlStructure_LName],[DtlStructure_FName],[DtlStructure_FldType],[DtlStructure_ColNo],[DtlStructure_CharCount],[DtlStructure_StartIndex] FROM '+@Old+N'[DtlStructure];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'DtlStructure',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L53 s;
    UPDATE s SET [ImportLayoutId]=x.CorrectKey FROM #R23L53 s JOIN @ReferenceFix x
        ON x.Src=N'DtlStructure' AND x.OldId=s.Id AND x.FieldName=N'ImportLayoutId' AND x.OldKey=s.[ImportLayoutId];
    INSERT #R23Edge SELECT N'DtlStructure',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L53 s CROSS APPLY (VALUES
            (N'ImportLayoutId',N'HdrStructure',s.[ImportLayoutId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'DtlStructure' AND e.FieldName=N'ImportLayoutId' AND i.ParentKey IS NULL;

    -- EnvEffects -> EnvironmentalEffects
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalEffects] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalEffects',1;
    INSERT #R23Stats VALUES(N'EnvEffects',N'EnvironmentalEffects',0,0,0);
    CREATE TABLE #R23L54(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(150) COLLATE DATABASE_DEFAULT NULL,
        [ProcessType] smallint NULL);
    SET @Sql=N'INSERT #R23L54 SELECT [EnvEffects_Pkey],[EnvEffects_Desc],[EnvEffects_Ptype] FROM '+@Old+N'[EnvEffects];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvEffects',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L54 s;

    -- EnvEffectsList -> EnvironmentalEffectLinks
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalEffectLinks] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalEffectLinks',1;
    INSERT #R23Stats VALUES(N'EnvEffectsList',N'EnvironmentalEffectLinks',0,0,0);
    CREATE TABLE #R23L55(
        [Id] int PRIMARY KEY,
        [TableValueId] int NULL,
        [EnvironmentalAssessmentDetailId] int NULL,
        [Type] smallint NULL);
    SET @Sql=N'INSERT #R23L55 SELECT [EnvEffectsList_Pkey],[TableValue_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvFeatureAndEffectsDtl_Fkey]=0 THEN NULL ELSE [EnvFeatureAndEffectsDtl_Fkey] END,[EnvEffectsList_Type] FROM '+@Old+N'[EnvEffectsList];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvEffectsList',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L55 s;
    UPDATE s SET [EnvironmentalAssessmentDetailId]=x.CorrectKey FROM #R23L55 s JOIN @ReferenceFix x
        ON x.Src=N'EnvEffectsList' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalAssessmentDetailId' AND x.OldKey=s.[EnvironmentalAssessmentDetailId];
    INSERT #R23Edge SELECT N'EnvEffectsList',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L55 s CROSS APPLY (VALUES
            (N'EnvironmentalAssessmentDetailId',N'EnvFeatureAndEffectsDtl',s.[EnvironmentalAssessmentDetailId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'EnvEffectsList' AND e.FieldName=N'EnvironmentalAssessmentDetailId' AND i.ParentKey IS NULL;

    -- EnvFeature -> EnvironmentalAspects
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalAspects] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalAspects',1;
    INSERT #R23Stats VALUES(N'EnvFeature',N'EnvironmentalAspects',0,0,0);
    CREATE TABLE #R23L56(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(150) COLLATE DATABASE_DEFAULT NULL,
        [ProcessType] smallint NULL);
    SET @Sql=N'INSERT #R23L56 SELECT [EnvFeature_Pkey],[EnvFeature_Desc],[EnvFeature_PType] FROM '+@Old+N'[EnvFeature];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvFeature',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L56 s;

    -- EnvFeatureDefault -> EnvironmentalAspectDefaults
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalAspectDefaults] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalAspectDefaults',1;
    INSERT #R23Stats VALUES(N'EnvFeatureDefault',N'EnvironmentalAspectDefaults',0,0,0);
    CREATE TABLE #R23L57(
        [Id] int PRIMARY KEY,
        [Value] float NULL,
        [StartDate] nvarchar(4) COLLATE DATABASE_DEFAULT NULL,
        [EndDate] nvarchar(4) COLLATE DATABASE_DEFAULT NULL,
        [Series] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L57 SELECT [EnvFeatureDefault_Pkey],[EnvFeatureDefault_Value],[EnvFeatureDefault_StartDate],[EnvFeatureDefault_EndDate],[EnvFeatureDefault_Series] FROM '+@Old+N'[EnvFeatureDefault];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvFeatureDefault',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L57 s;

    -- EnvTemplateActivity -> EnvironmentalTemplateActivities
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalTemplateActivities] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalTemplateActivities',1;
    INSERT #R23Stats VALUES(N'EnvTemplateActivity',N'EnvironmentalTemplateActivities',0,0,0);
    CREATE TABLE #R23L58(
        [Id] int PRIMARY KEY,
        [EnvironmentalActivityId] int NULL,
        [EnvironmentalTemplateUnitId] int NULL);
    SET @Sql=N'INSERT #R23L58 SELECT [EnvTemplateActivity_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvActivity_Fkey]=0 THEN NULL ELSE [EnvActivity_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvTemplateOffice_Fkey]=0 THEN NULL ELSE [EnvTemplateOffice_Fkey] END FROM '+@Old+N'[EnvTemplateActivity];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvTemplateActivity',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L58 s;
    UPDATE s SET [EnvironmentalActivityId]=x.CorrectKey FROM #R23L58 s JOIN @ReferenceFix x
        ON x.Src=N'EnvTemplateActivity' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalActivityId' AND x.OldKey=s.[EnvironmentalActivityId];
    UPDATE s SET [EnvironmentalTemplateUnitId]=x.CorrectKey FROM #R23L58 s JOIN @ReferenceFix x
        ON x.Src=N'EnvTemplateActivity' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalTemplateUnitId' AND x.OldKey=s.[EnvironmentalTemplateUnitId];
    INSERT #R23Edge SELECT N'EnvTemplateActivity',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L58 s CROSS APPLY (VALUES
            (N'EnvironmentalActivityId',N'EnvActivity',s.[EnvironmentalActivityId]),
            (N'EnvironmentalTemplateUnitId',N'EnvTemplateOffice',s.[EnvironmentalTemplateUnitId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'EnvTemplateActivity' AND e.FieldName=N'EnvironmentalTemplateUnitId' AND i.ParentKey IS NULL;

    -- EnvTemplateFeature -> EnvironmentalTemplateAspects
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalTemplateAspects] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalTemplateAspects',1;
    INSERT #R23Stats VALUES(N'EnvTemplateFeature',N'EnvironmentalTemplateAspects',0,0,0);
    CREATE TABLE #R23L59(
        [Id] int PRIMARY KEY,
        [TableId] int NULL,
        [EnvironmentalTemplateActivityId] int NULL,
        [ProcessType] tinyint NULL);
    SET @Sql=N'INSERT #R23L59 SELECT [EnvTemplateFeature_Pkey],[Table_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [EnvTemplateActivity_Fkey]=0 THEN NULL ELSE [EnvTemplateActivity_Fkey] END,[EnvTemplateFeature_pType] FROM '+@Old+N'[EnvTemplateFeature];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvTemplateFeature',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L59 s;
    UPDATE s SET [EnvironmentalTemplateActivityId]=x.CorrectKey FROM #R23L59 s JOIN @ReferenceFix x
        ON x.Src=N'EnvTemplateFeature' AND x.OldId=s.Id AND x.FieldName=N'EnvironmentalTemplateActivityId' AND x.OldKey=s.[EnvironmentalTemplateActivityId];
    INSERT #R23Edge SELECT N'EnvTemplateFeature',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L59 s CROSS APPLY (VALUES
            (N'EnvironmentalTemplateActivityId',N'EnvTemplateActivity',s.[EnvironmentalTemplateActivityId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'EnvTemplateFeature' AND e.FieldName=N'EnvironmentalTemplateActivityId' AND i.ParentKey IS NULL;

    -- EnvTemplateOffice -> EnvironmentalTemplateUnits
    IF EXISTS(SELECT 1 FROM dbo.[EnvironmentalTemplateUnits] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: EnvironmentalTemplateUnits',1;
    INSERT #R23Stats VALUES(N'EnvTemplateOffice',N'EnvironmentalTemplateUnits',0,0,0);
    CREATE TABLE #R23L60(
        [Id] int PRIMARY KEY,
        [UnitGuid] int NULL,
        [ProcessType] smallint NULL);
    SET @Sql=N'INSERT #R23L60 SELECT [EnvTemplateOffice_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Office_Fkey]=0 THEN NULL ELSE [Office_Fkey] END,[EnvTemplateOffice_Ptype] FROM '+@Old+N'[EnvTemplateOffice];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'EnvTemplateOffice',s.Id,NULL,s.[UnitGuid],NULL,NULL,NULL,NULL,0 FROM #R23L60 s;

    -- HdrStructure -> ImportLayouts
    IF EXISTS(SELECT 1 FROM dbo.[ImportLayouts] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: ImportLayouts',1;
    INSERT #R23Stats VALUES(N'HdrStructure',N'ImportLayouts',0,0,0);
    CREATE TABLE #R23L61(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(50) COLLATE DATABASE_DEFAULT NULL,
        [Separator] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [FileType] smallint NULL);
    SET @Sql=N'INSERT #R23L61 SELECT [HdrStructure_Pkey],[HdrStructure_Desc],[HdrStructure_Seprator],[HdrStructure_FileType] FROM '+@Old+N'[HdrStructure];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'HdrStructure',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L61 s;

    -- IdentityComControl -> IdentificationControlComments
    IF EXISTS(SELECT 1 FROM dbo.[IdentificationControlComments] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: IdentificationControlComments',1;
    INSERT #R23Stats VALUES(N'IdentityComControl',N'IdentificationControlComments',0,0,0);
    CREATE TABLE #R23L62(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [RiskIdentificationId] int NULL);
    SET @Sql=N'INSERT #R23L62 SELECT [IdentityComControl_Pkey],[IdentityComControl_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [IdentityHdr_Fkey]=0 THEN NULL ELSE [IdentityHdr_Fkey] END FROM '+@Old+N'[IdentityComControl];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'IdentityComControl',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L62 s;
    UPDATE s SET [RiskIdentificationId]=x.CorrectKey FROM #R23L62 s JOIN @ReferenceFix x
        ON x.Src=N'IdentityComControl' AND x.OldId=s.Id AND x.FieldName=N'RiskIdentificationId' AND x.OldKey=s.[RiskIdentificationId];
    INSERT #R23Edge SELECT N'IdentityComControl',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L62 s CROSS APPLY (VALUES
            (N'RiskIdentificationId',N'IdentityHdr',s.[RiskIdentificationId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'IdentityComControl' AND e.FieldName=N'RiskIdentificationId' AND i.ParentKey IS NULL;

    -- IdentityComManage -> IdentificationManagementComments
    IF EXISTS(SELECT 1 FROM dbo.[IdentificationManagementComments] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: IdentificationManagementComments',1;
    INSERT #R23Stats VALUES(N'IdentityComManage',N'IdentificationManagementComments',0,0,0);
    CREATE TABLE #R23L63(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [RiskIdentificationId] int NULL);
    SET @Sql=N'INSERT #R23L63 SELECT [IdentityComManage_Pkey],[IdentityComManage_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [IdentityHdr_Fkey]=0 THEN NULL ELSE [IdentityHdr_Fkey] END FROM '+@Old+N'[IdentityComManage];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'IdentityComManage',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L63 s;
    UPDATE s SET [RiskIdentificationId]=x.CorrectKey FROM #R23L63 s JOIN @ReferenceFix x
        ON x.Src=N'IdentityComManage' AND x.OldId=s.Id AND x.FieldName=N'RiskIdentificationId' AND x.OldKey=s.[RiskIdentificationId];
    INSERT #R23Edge SELECT N'IdentityComManage',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L63 s CROSS APPLY (VALUES
            (N'RiskIdentificationId',N'IdentityHdr',s.[RiskIdentificationId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'IdentityComManage' AND e.FieldName=N'RiskIdentificationId' AND i.ParentKey IS NULL;

    -- JobHazardsAgent -> JobHazardFactors
    IF EXISTS(SELECT 1 FROM dbo.[JobHazardFactors] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: JobHazardFactors',1;
    INSERT #R23Stats VALUES(N'JobHazardsAgent',N'JobHazardFactors',0,0,0);
    CREATE TABLE #R23L64(
        [Id] int PRIMARY KEY,
        [Title] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [JobHazardId] int NULL,
        [Model] smallint NULL,
        [CreatedBy] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L64 SELECT [Id],[Title],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [JobHazardsHdrId]=0 THEN NULL ELSE [JobHazardsHdrId] END,[Model],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Creator]=0 THEN NULL ELSE [Creator] END,[CreationDate] FROM '+@Old+N'[JobHazardsAgent];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'JobHazardsAgent',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L64 s;
    UPDATE s SET [JobHazardId]=x.CorrectKey FROM #R23L64 s JOIN @ReferenceFix x
        ON x.Src=N'JobHazardsAgent' AND x.OldId=s.Id AND x.FieldName=N'JobHazardId' AND x.OldKey=s.[JobHazardId];
    INSERT #R23Edge SELECT N'JobHazardsAgent',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L64 s CROSS APPLY (VALUES
            (N'JobHazardId',N'JobHazardsHdr',s.[JobHazardId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'JobHazardsAgent' AND e.FieldName=N'JobHazardId' AND i.ParentKey IS NULL;

    -- RiskActions -> RiskMitigationActions
    IF EXISTS(SELECT 1 FROM dbo.[RiskMitigationActions] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskMitigationActions',1;
    INSERT #R23Stats VALUES(N'RiskActions',N'RiskMitigationActions',0,0,0);
    CREATE TABLE #R23L65(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [RiskDetailId] int NULL,
        [State] smallint NULL);
    SET @Sql=N'INSERT #R23L65 SELECT [RiskActions_Pkey],[RiskActions_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskDtl_Fkey]=0 THEN NULL ELSE [RiskDtl_Fkey] END,[RiskActions_State] FROM '+@Old+N'[RiskActions];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskActions',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L65 s;
    UPDATE s SET [RiskDetailId]=x.CorrectKey FROM #R23L65 s JOIN @ReferenceFix x
        ON x.Src=N'RiskActions' AND x.OldId=s.Id AND x.FieldName=N'RiskDetailId' AND x.OldKey=s.[RiskDetailId];
    INSERT #R23Edge SELECT N'RiskActions',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L65 s CROSS APPLY (VALUES
            (N'RiskDetailId',N'RiskDtl',s.[RiskDetailId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskActions' AND e.FieldName=N'RiskDetailId' AND i.ParentKey IS NULL;

    -- RiskAnalizeLog -> RiskAnalysisLogs
    IF EXISTS(SELECT 1 FROM dbo.[RiskAnalysisLogs] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskAnalysisLogs',1;
    INSERT #R23Stats VALUES(N'RiskAnalizeLog',N'RiskAnalysisLogs',0,0,0);
    CREATE TABLE #R23L66(
        [Id] int PRIMARY KEY,
        [Date] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [CreatedBy] int NULL,
        [RiskAnalysisId] int NULL,
        [RiskRecordId] int NULL,
        [PreviousAnalysisDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ConsequenceBeforeId] int NULL,
        [ProbabilityBeforeId] int NULL,
        [PreviousApproachIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL,
        [ProcessStepId] int NULL,
        [ProcessPeriodId] int NULL,
        [NewAnalysisDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [ConsequenceAfterId] int NULL,
        [NewApproachIds] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L66 SELECT [RiskAnalizeLog_Pkey],[RiskAnalizeLog_Date],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskAnalize_Fkey]=0 THEN NULL ELSE [RiskAnalize_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskMain_Fkey]=0 THEN NULL ELSE [RiskMain_Fkey] END,[RiskAnalize_BeforeDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Consequence_BeforeFkey]=0 THEN NULL ELSE [Consequence_BeforeFkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Probability_BeforeFkey]=0 THEN NULL ELSE [Probability_BeforeFkey] END,[Approach_BeforeListFkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [FlwProcessBox_Fkey]=0 THEN NULL ELSE [FlwProcessBox_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [ProcessDorehHdr_Fkey]=0 THEN NULL ELSE [ProcessDorehHdr_Fkey] END,[RiskAnalize_AfterDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Consequence_AfterFkey]=0 THEN NULL ELSE [Consequence_AfterFkey] END,[Approach_AfterListFkey] FROM '+@Old+N'[RiskAnalizeLog];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskAnalizeLog',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L66 s;
    UPDATE s SET [RiskAnalysisId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'RiskAnalysisId' AND x.OldKey=s.[RiskAnalysisId];
    UPDATE s SET [RiskRecordId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'RiskRecordId' AND x.OldKey=s.[RiskRecordId];
    UPDATE s SET [ConsequenceBeforeId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'ConsequenceBeforeId' AND x.OldKey=s.[ConsequenceBeforeId];
    UPDATE s SET [ProbabilityBeforeId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'ProbabilityBeforeId' AND x.OldKey=s.[ProbabilityBeforeId];
    UPDATE s SET [ProcessStepId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'ProcessStepId' AND x.OldKey=s.[ProcessStepId];
    UPDATE s SET [ProcessPeriodId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'ProcessPeriodId' AND x.OldKey=s.[ProcessPeriodId];
    UPDATE s SET [ConsequenceAfterId]=x.CorrectKey FROM #R23L66 s JOIN @ReferenceFix x
        ON x.Src=N'RiskAnalizeLog' AND x.OldId=s.Id AND x.FieldName=N'ConsequenceAfterId' AND x.OldKey=s.[ConsequenceAfterId];
    INSERT #R23Edge SELECT N'RiskAnalizeLog',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L66 s CROSS APPLY (VALUES
            (N'RiskAnalysisId',N'RiskAnalize',s.[RiskAnalysisId]),
            (N'RiskRecordId',N'RiskMain',s.[RiskRecordId]),
            (N'ConsequenceBeforeId',N'Consequence',s.[ConsequenceBeforeId]),
            (N'ProbabilityBeforeId',N'Probability',s.[ProbabilityBeforeId]),
            (N'ProcessStepId',N'FlwProcessBox',s.[ProcessStepId]),
            (N'ProcessPeriodId',N'ProcessDorehHdr',s.[ProcessPeriodId]),
            (N'ConsequenceAfterId',N'Consequence',s.[ConsequenceAfterId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskAnalizeLog' AND e.FieldName=N'RiskAnalysisId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskAnalizeLog' AND e.FieldName=N'RiskRecordId' AND i.ParentKey IS NULL;

    -- RiskControl -> RiskControls
    IF EXISTS(SELECT 1 FROM dbo.[RiskControls] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskControls',1;
    INSERT #R23Stats VALUES(N'RiskControl',N'RiskControls',0,0,0);
    CREATE TABLE #R23L67(
        [Id] int PRIMARY KEY,
        [ProcessType] smallint NULL,
        [Comment] nvarchar(max) COLLATE DATABASE_DEFAULT NULL,
        [MasterId] int NULL,
        [RiskAnalysisId] int NULL,
        [RiskRecordId] int NULL);
    SET @Sql=N'INSERT #R23L67 SELECT [RiskControl_Pkey],[RiskControl_pType],[RiskControl_Comment],[TblMaster_Fkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskAnalize_Fkey]=0 THEN NULL ELSE [RiskAnalize_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [RiskMain_Fkey]=0 THEN NULL ELSE [RiskMain_Fkey] END FROM '+@Old+N'[RiskControl];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskControl',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L67 s;
    UPDATE s SET [RiskAnalysisId]=x.CorrectKey FROM #R23L67 s JOIN @ReferenceFix x
        ON x.Src=N'RiskControl' AND x.OldId=s.Id AND x.FieldName=N'RiskAnalysisId' AND x.OldKey=s.[RiskAnalysisId];
    UPDATE s SET [RiskRecordId]=x.CorrectKey FROM #R23L67 s JOIN @ReferenceFix x
        ON x.Src=N'RiskControl' AND x.OldId=s.Id AND x.FieldName=N'RiskRecordId' AND x.OldKey=s.[RiskRecordId];
    INSERT #R23Edge SELECT N'RiskControl',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L67 s CROSS APPLY (VALUES
            (N'RiskAnalysisId',N'RiskAnalize',s.[RiskAnalysisId]),
            (N'RiskRecordId',N'RiskMain',s.[RiskRecordId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskControl' AND e.FieldName=N'RiskAnalysisId' AND i.ParentKey IS NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'RiskControl' AND e.FieldName=N'RiskRecordId' AND i.ParentKey IS NULL;

    -- RiskForms -> RiskAssessmentForms
    IF EXISTS(SELECT 1 FROM dbo.[RiskAssessmentForms] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: RiskAssessmentForms',1;
    INSERT #R23Stats VALUES(N'RiskForms',N'RiskAssessmentForms',0,0,0);
    CREATE TABLE #R23L68(
        [Id] int PRIMARY KEY,
        [Name] nvarchar(100) COLLATE DATABASE_DEFAULT NULL);
    SET @Sql=N'INSERT #R23L68 SELECT [RiskForms_Pkey],[RiskForms_Name] FROM '+@Old+N'[RiskForms];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'RiskForms',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,@CopyLookups FROM #R23L68 s;

    -- VentureAgent -> VentureAgents
    IF EXISTS(SELECT 1 FROM dbo.[VentureAgents] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VentureAgents',1;
    INSERT #R23Stats VALUES(N'VentureAgent',N'VentureAgents',0,0,0);
    CREATE TABLE #R23L69(
        [Id] int PRIMARY KEY,
        [Description] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [VentureId] int NULL,
        [AgentRiskTypeInsideId] int NULL);
    SET @Sql=N'INSERT #R23L69 SELECT [VentureAgent_Pkey],[VentureAgent_Desc],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Venture_Fkey]=0 THEN NULL ELSE [Venture_Fkey] END,CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [AgentRiskTypeInsideId]=0 THEN NULL ELSE [AgentRiskTypeInsideId] END FROM '+@Old+N'[VentureAgent];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VentureAgent',s.Id,NULL,NULL,NULL,NULL,NULL,NULL,0 FROM #R23L69 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L69 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAgent' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId];
    UPDATE s SET [AgentRiskTypeInsideId]=x.CorrectKey FROM #R23L69 s JOIN @ReferenceFix x
        ON x.Src=N'VentureAgent' AND x.OldId=s.Id AND x.FieldName=N'AgentRiskTypeInsideId' AND x.OldKey=s.[AgentRiskTypeInsideId];
    INSERT #R23Edge SELECT N'VentureAgent',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L69 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',s.[VentureId]),
            (N'AgentRiskTypeInsideId',N'RiskTypeInside',s.[AgentRiskTypeInsideId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VentureAgent' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;

    -- VenturePositive -> VenturePositiveFactors
    IF EXISTS(SELECT 1 FROM dbo.[VenturePositiveFactors] WITH (UPDLOCK,HOLDLOCK))
        THROW 52100,N'Nonempty destination: VenturePositiveFactors',1;
    INSERT #R23Stats VALUES(N'VenturePositive',N'VenturePositiveFactors',0,0,0);
    CREATE TABLE #R23L70(
        [Id] int PRIMARY KEY,
        [VentureId] int NULL,
        [Description] nvarchar(1000) COLLATE DATABASE_DEFAULT NULL,
        [VenturePtype] smallint NULL,
        [CreatedBy] int NULL,
        [CreationDate] nvarchar(10) COLLATE DATABASE_DEFAULT NULL,
        [PositiveRiskTypeInsideId] int NULL);
    SET @Sql=N'INSERT #R23L70 SELECT [VenturePositive_Pkey],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Venture_Fkey]=0 THEN NULL ELSE [Venture_Fkey] END,[VenturePositive_Desc],[Venture_Ptype],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [Personeli_Fkey]=0 THEN NULL ELSE [Personeli_Fkey] END,[CreationDate],CASE WHEN ' + CONVERT(nvarchar(1),@ZeroIsNull) + N'=1 AND [PositiveRiskTypeInsideId]=0 THEN NULL ELSE [PositiveRiskTypeInsideId] END FROM '+@Old+N'[VenturePositive];';
    EXEC(@Sql);
    INSERT #R23Item(Src,OldId,PersonKey,OfficeKey,GroupKey,PositionPerson,ReceiverKey,ExecutorKey,Shareable)
        SELECT N'VenturePositive',s.Id,s.[CreatedBy],NULL,NULL,NULL,NULL,NULL,0 FROM #R23L70 s;
    UPDATE s SET [VentureId]=x.CorrectKey FROM #R23L70 s JOIN @ReferenceFix x
        ON x.Src=N'VenturePositive' AND x.OldId=s.Id AND x.FieldName=N'VentureId' AND x.OldKey=s.[VentureId];
    UPDATE s SET [PositiveRiskTypeInsideId]=x.CorrectKey FROM #R23L70 s JOIN @ReferenceFix x
        ON x.Src=N'VenturePositive' AND x.OldId=s.Id AND x.FieldName=N'PositiveRiskTypeInsideId' AND x.OldKey=s.[PositiveRiskTypeInsideId];
    INSERT #R23Edge SELECT N'VenturePositive',s.Id,e.FieldName,e.ParentSrc,e.ParentKey
        FROM #R23L70 s CROSS APPLY (VALUES
            (N'VentureId',N'Venture',s.[VentureId]),
            (N'PositiveRiskTypeInsideId',N'RiskTypeInside',s.[PositiveRiskTypeInsideId])) e(FieldName,ParentSrc,ParentKey) WHERE e.ParentKey IS NOT NULL;
    UPDATE i SET ParentSrc=e.ParentSrc,ParentKey=e.ParentKey FROM #R23Item i
        JOIN #R23Edge e ON e.Src=i.Src AND e.OldId=i.OldId
        WHERE i.Src=N'VenturePositive' AND e.FieldName=N'VentureId' AND i.ParentKey IS NULL;
    IF EXISTS(SELECT 1 FROM @ReferenceFix x LEFT JOIN #R23Edge e ON e.Src=x.Src AND e.OldId=x.OldId AND e.FieldName=x.FieldName
        LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
        WHERE e.ParentKey IS NULL OR e.ParentKey<>x.CorrectKey OR p.OldId IS NULL)
        THROW 52105,N'Invalid ReferenceFix. Check row, field and parent key. Use FormFix for VentureControli form.',1;
    -- تعیین مالک هر سند و سمت‌های ارجاع با شناسه‌های مدیریت کاربران
    UPDATE i SET CreatorGuid=CASE WHEN i.PersonKey IS NULL THEN @ImportGuid ELSE author.UserGuid END,
        UnitGuid=un.UnitGuid,ReceiverGuid=rp.[Guid],ExecutorGuid=xp.[Guid],
        OwnerId=CASE WHEN i.Src IN(N'WorkFlow',N'AccessRiskForms',N'RelationPersVenture') THEN actor.PositionId
                     WHEN fix.PositionId IS NOT NULL THEN fix.PositionId
                     WHEN i.GroupKey IS NOT NULL THEN grp.PositionId
                     WHEN i.ParentKey IS NOT NULL THEN NULL
                     WHEN i.PersonKey IS NOT NULL THEN author.PositionId ELSE @DefaultPositionId END
    FROM #R23Item i
    LEFT JOIN #R23People author ON author.OldId=i.PersonKey
    LEFT JOIN #R23People actor ON actor.OldId=i.PositionPerson
    LEFT JOIN #R23People rec ON rec.OldId=i.ReceiverKey
    LEFT JOIN #R23People ex ON ex.OldId=i.ExecutorKey
    LEFT JOIN #R23Pos rp ON rp.Id=rec.PositionId
    LEFT JOIN #R23Pos xp ON xp.Id=ex.PositionId
    LEFT JOIN #R23Units un ON un.OldId=i.OfficeKey
    LEFT JOIN @GroupFix grp ON grp.OldGroupId=i.GroupKey
    LEFT JOIN @OwnerFix fix ON fix.Src=i.Src AND fix.OldId=i.OldId;
    WHILE 1=1
    BEGIN
        UPDATE i SET OwnerId=p.OwnerId FROM #R23Item i
        JOIN #R23Item p ON p.Src=i.ParentSrc AND p.OldId=i.ParentKey
        WHERE i.OwnerId IS NULL AND p.OwnerId IS NOT NULL;
        IF @@ROWCOUNT=0 BREAK;
    END;
    INSERT #R23Issue
    SELECT f.Src,f.OldId,N'Owner override invalid',f.PositionId,N'Positions'
    FROM @OwnerFix f LEFT JOIN #R23Item i ON i.Src=f.Src AND i.OldId=f.OldId
    WHERE i.OwnerId IS NULL OR i.OwnerId<>f.PositionId;
    INSERT #R23Issue
    SELECT i.Src,i.OldId,N'Unresolved owner',COALESCE(i.GroupKey,i.PositionPerson,i.ParentKey,i.PersonKey),
        CASE WHEN i.GroupKey IS NOT NULL THEN N'UserGroup' WHEN i.PositionPerson IS NOT NULL THEN N'Tbl_Personel'
             WHEN i.ParentKey IS NOT NULL THEN i.ParentSrc ELSE N'Tbl_Personel' END
    FROM #R23Item i LEFT JOIN #R23Pos p ON p.Id=i.OwnerId WHERE p.Id IS NULL;
    INSERT #R23Issue
    SELECT Src,OldId,N'Creator',PersonKey,N'Tbl_Personel' FROM #R23Item WHERE CreatorGuid IS NULL
    UNION ALL SELECT Src,OldId,N'Unit',OfficeKey,N'Tbl_Office' FROM #R23Item
       WHERE UnitGuid IS NULL AND (OfficeKey IS NOT NULL OR Src=N'RiskType')
    UNION ALL SELECT Src,OldId,N'Receiver',ReceiverKey,N'Tbl_Personel' FROM #R23Item
       WHERE ReceiverGuid IS NULL AND Src=N'WorkFlow'
    UNION ALL SELECT Src,OldId,N'Executor',ExecutorKey,N'Tbl_Personel' FROM #R23Item
       WHERE ExecutorGuid IS NULL AND ExecutorKey IS NOT NULL;

    CREATE TABLE #R23Gap(Src sysname COLLATE DATABASE_DEFAULT,OldId int,PositionId int,
        FieldName sysname COLLATE DATABASE_DEFAULT,ParentSrc sysname COLLATE DATABASE_DEFAULT,ParentKey int,
        BlockRow bit,Reason nvarchar(100));
    CREATE INDEX IX_Bad ON #R23Issue(Src,OldId);
    INSERT #R23Issue SELECT Src,OldId,N'Missing permission scope',NULL,N'RiskForms'
        FROM #R23Item i WHERE Src=N'AccessRiskForms' AND NOT EXISTS
        (SELECT 1 FROM #R23Edge e WHERE e.Src=i.Src AND e.OldId=i.OldId AND e.FieldName=N'RiskAssessmentFormId');
    INSERT #R23Issue SELECT N'EnvFeatureAndEffectsDtl',Id,N'Required: CoefficientId',NULL,NULL FROM #R23L03 WHERE [CoefficientId] IS NULL;
    INSERT #R23Issue SELECT N'RiskType',Id,N'Required: Title',NULL,NULL FROM #R23L32 WHERE [Title] IS NULL;
    INSERT #R23Issue SELECT N'EnvFeatureAndEffectsHdr',Id,N'Required: ProcessType',NULL,NULL FROM #R23L34 WHERE [ProcessType] IS NULL;
    INSERT #R23Issue SELECT N'Probability',Id,N'Required: Abbreviation',NULL,NULL FROM #R23L35 WHERE [Abbreviation] IS NULL;
    INSERT #R23Issue SELECT N'Probability',Id,N'Required: Title',NULL,NULL FROM #R23L35 WHERE [Title] IS NULL;
    INSERT #R23Issue SELECT N'Consequence',Id,N'Required: Number',NULL,NULL FROM #R23L36 WHERE [Number] IS NULL;
    INSERT #R23Issue SELECT N'Consequence',Id,N'Required: Title',NULL,NULL FROM #R23L36 WHERE [Title] IS NULL;
    INSERT #R23Issue SELECT N'EnvEffects',Id,N'Required: ProcessType',NULL,NULL FROM #R23L54 WHERE [ProcessType] IS NULL;
    INSERT #R23Issue SELECT N'EnvFeature',Id,N'Required: ProcessType',NULL,NULL FROM #R23L56 WHERE [ProcessType] IS NULL;
    INSERT #R23Issue SELECT N'EnvTemplateOffice',Id,N'Required: ProcessType',NULL,NULL FROM #R23L60 WHERE [ProcessType] IS NULL;
    CREATE TABLE #R23Keys(Src sysname COLLATE DATABASE_DEFAULT,OldId int,PositionId int,NewId int NULL,
        RowGuid uniqueidentifier NOT NULL DEFAULT NEWID(),PRIMARY KEY(Src,OldId,PositionId));
    INSERT #R23Keys(Src,OldId,PositionId,NewId)
        SELECT Src,OldId,OwnerId,OldId FROM #R23Item WHERE OwnerId IS NOT NULL AND NOT EXISTS
        (SELECT 1 FROM #R23Issue bad WHERE bad.Src=#R23Item.Src AND bad.OldId=#R23Item.OldId);
    -- فقط داده‌های پایه مورد نیاز سمت دیگر کپی می‌شوند. شناسه اولیه برای رکورد اصلی حفظ می‌شود.
    WHILE 1=1
    BEGIN
        INSERT #R23Keys(Src,OldId,PositionId)
        SELECT DISTINCT e.ParentSrc,e.ParentKey,k.PositionId FROM #R23Keys k
        JOIN #R23Edge e ON e.Src=k.Src AND e.OldId=k.OldId
        JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey AND p.Shareable=1
        WHERE NOT EXISTS(SELECT 1 FROM #R23Issue bad WHERE bad.Src=p.Src AND bad.OldId=p.OldId)
        AND NOT EXISTS(SELECT 1 FROM #R23Keys z WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
        IF @@ROWCOUNT=0 BREAK;
    END;
    ;WITH Copies AS (
        SELECT Src,OldId,PositionId,ROW_NUMBER() OVER(PARTITION BY Src ORDER BY OldId,PositionId) AS rn
        FROM #R23Keys WHERE NewId IS NULL
    ), Limits AS (SELECT Src,MAX(OldId) AS LastId FROM #R23Item GROUP BY Src)
    UPDATE k SET NewId=m.LastId+c.rn FROM #R23Keys k JOIN Copies c
        ON c.Src=k.Src AND c.OldId=k.OldId AND c.PositionId=k.PositionId JOIN Limits m ON m.Src=k.Src;
    CREATE UNIQUE INDEX IX_NewId ON #R23Keys(Src,NewId);

    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'TblForms') WHERE Src=N'TblForms';

    -- FormDefinitions
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] INTO #R23T00
        FROM dbo.[FormDefinitions] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T00 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description]
    FROM #R23L00 s
    JOIN #R23Item i ON i.Src=N'TblForms' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T00)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'TblForms')
        THROW 52102,N'Projection count mismatch: FormDefinitions',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'ProcessDorehHdr' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'ProcessDorehHdr' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'ProcessDorehHdr') WHERE Src=N'ProcessDorehHdr';

    -- ProcessPeriods
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId] INTO #R23T01
        FROM dbo.[ProcessPeriods] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T01 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           f0.NewId AS [FormDefinitionId]
    FROM #R23L01 s
    JOIN #R23Item i ON i.Src=N'ProcessDorehHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'TblForms' AND f0.OldId=s.[FormDefinitionId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T01)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'ProcessDorehHdr')
        THROW 52102,N'Projection count mismatch: ProcessPeriods',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'FlwProcessBox') WHERE Src=N'FlwProcessBox';

    -- ProcessSteps
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription] INTO #R23T02
        FROM dbo.[ProcessSteps] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T02 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[FirstDescription] AS [FirstDescription],
           s.[SecondDescription] AS [SecondDescription]
    FROM #R23L02 s
    JOIN #R23Item i ON i.Src=N'FlwProcessBox' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T02)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'FlwProcessBox')
        THROW 52102,N'Projection count mismatch: ProcessSteps',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'ParameterFeatureEffects') WHERE Src=N'ParameterFeatureEffects';

    -- EnvironmentalParameters
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit] INTO #R23T04
        FROM dbo.[EnvironmentalParameters] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T04 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Parent] AS [Parent],
           s.[LevelNo] AS [LevelNo],
           s.[Code] AS [Code],
           s.[IsLastLevel] AS [IsLastLevel],
           s.[Title] AS [Title],
           s.[Score] AS [Score],
           s.[TotalCode] AS [TotalCode],
           s.[PollutantTitle] AS [PollutantTitle],
           s.[MeasuringUnit] AS [MeasuringUnit],
           s.[AcceptableLimit] AS [AcceptableLimit]
    FROM #R23L04 s
    JOIN #R23Item i ON i.Src=N'ParameterFeatureEffects' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T04)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'ParameterFeatureEffects')
        THROW 52102,N'Projection count mismatch: EnvironmentalParameters',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvActivity') WHERE Src=N'EnvActivity';

    -- EnvironmentalActivities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType] INTO #R23T05
        FROM dbo.[EnvironmentalActivities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T05 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[Exception] AS [Exception],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L05 s
    JOIN #R23Item i ON i.Src=N'EnvActivity' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T05)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvActivity')
        THROW 52102,N'Projection count mismatch: EnvironmentalActivities',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Impact') WHERE Src=N'Impact';

    -- Impacts
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] INTO #R23T07
        FROM dbo.[Impacts] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T07 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description]
    FROM #R23L07 s
    JOIN #R23Item i ON i.Src=N'Impact' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T07)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Impact')
        THROW 52102,N'Projection count mismatch: Impacts',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Imediacy') WHERE Src=N'Imediacy';

    -- Urgencies
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType] INTO #R23T10
        FROM dbo.[Urgencies] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T10 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[UrgencyDescription] AS [UrgencyDescription],
           s.[UrgencyNumber] AS [UrgencyNumber],
           s.[VentureType] AS [VentureType]
    FROM #R23L10 s
    JOIN #R23Item i ON i.Src=N'Imediacy' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T10)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Imediacy')
        THROW 52102,N'Projection count mismatch: Urgencies',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Durance') WHERE Src=N'Durance';

    -- Durations
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType] INTO #R23T11
        FROM dbo.[Durations] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T11 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[DurationDescription] AS [DurationDescription],
           s.[DurationNumber] AS [DurationNumber],
           s.[VentureType] AS [VentureType]
    FROM #R23L11 s
    JOIN #R23Item i ON i.Src=N'Durance' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T11)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Durance')
        THROW 52102,N'Projection count mismatch: Durations',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Complexity') WHERE Src=N'Complexity';

    -- Complexities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber] INTO #R23T14
        FROM dbo.[Complexities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T14 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[ComplexityDescription] AS [ComplexityDescription],
           s.[ComplexityNumber] AS [ComplexityNumber]
    FROM #R23L14 s
    JOIN #R23Item i ON i.Src=N'Complexity' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T14)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Complexity')
        THROW 52102,N'Projection count mismatch: Complexities',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'DominoAffect') WHERE Src=N'DominoAffect';

    -- DominoEffects
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] INTO #R23T15
        FROM dbo.[DominoEffects] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T15 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           s.[Score] AS [Score],
           s.[VentureType] AS [VentureType]
    FROM #R23L15 s
    JOIN #R23Item i ON i.Src=N'DominoAffect' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T15)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'DominoAffect')
        THROW 52102,N'Projection count mismatch: DominoEffects',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VenturePeriod') WHERE Src=N'VenturePeriod';

    -- VenturePeriods
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId] INTO #R23T16
        FROM dbo.[VenturePeriods] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T16 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[StartDate] AS [StartDate],
           s.[EndDate] AS [EndDate],
           s.[ClosePeriod] AS [ClosePeriod],
           s.[PeriodDescription] AS [PeriodDescription],
           s.[IsVisible] AS [IsVisible],
           s.[RelatedId] AS [RelatedId]
    FROM #R23L16 s
    JOIN #R23Item i ON i.Src=N'VenturePeriod' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T16)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VenturePeriod')
        THROW 52102,N'Projection count mismatch: VenturePeriods',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureColumnName' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureColumnName' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureColumnName') WHERE Src=N'VentureColumnName';

    -- VentureColumns
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId] INTO #R23T17
        FROM dbo.[VentureColumns] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T17 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           f0.NewId AS [FormDefinitionId]
    FROM #R23L17 s
    JOIN #R23Item i ON i.Src=N'VentureColumnName' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'TblForms' AND f0.OldId=s.[FormDefinitionId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T17)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureColumnName')
        THROW 52102,N'Projection count mismatch: VentureColumns',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'Tbl_Probability' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'Tbl_Probability' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Tbl_Probability') WHERE Src=N'Tbl_Probability';

    -- VentureProbabilities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType] INTO #R23T09
        FROM dbo.[VentureProbabilities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T09 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[ProbabilityDescription] AS [ProbabilityDescription],
           s.[ProbabilityNumber] AS [ProbabilityNumber],
           f0.NewId AS [VentureColumnId],
           s.[VentureType] AS [VentureType]
    FROM #R23L09 s
    JOIN #R23Item i ON i.Src=N'Tbl_Probability' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'VentureColumnName' AND f0.OldId=s.[VentureColumnId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T09)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Tbl_Probability')
        THROW 52102,N'Projection count mismatch: VentureProbabilities',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'Intensity' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'Intensity' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Intensity') WHERE Src=N'Intensity';

    -- Intensities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType] INTO #R23T12
        FROM dbo.[Intensities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T12 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[IntensityFactor] AS [IntensityFactor],
           s.[IntensityTitle] AS [IntensityTitle],
           s.[IntensityRange] AS [IntensityRange],
           f0.NewId AS [VentureColumnId],
           s.[VentureType] AS [VentureType]
    FROM #R23L12 s
    JOIN #R23Item i ON i.Src=N'Intensity' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'VentureColumnName' AND f0.OldId=s.[VentureColumnId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T12)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Intensity')
        THROW 52102,N'Projection count mismatch: Intensities',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'Compatibility' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'Compatibility' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Compatibility') WHERE Src=N'Compatibility';

    -- Compatibilities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType] INTO #R23T13
        FROM dbo.[Compatibilities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T13 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[CompatibilityDescription] AS [CompatibilityDescription],
           s.[CompatibilityNumber] AS [CompatibilityNumber],
           f0.NewId AS [VentureColumnId],
           s.[VentureType] AS [VentureType]
    FROM #R23L13 s
    JOIN #R23Item i ON i.Src=N'Compatibility' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'VentureColumnName' AND f0.OldId=s.[VentureColumnId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T13)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Compatibility')
        THROW 52102,N'Projection count mismatch: Compatibilities',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'AffectDomain') WHERE Src=N'AffectDomain';

    -- ImpactScopes
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] INTO #R23T18
        FROM dbo.[ImpactScopes] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T18 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           s.[Score] AS [Score],
           s.[VentureType] AS [VentureType]
    FROM #R23L18 s
    JOIN #R23Item i ON i.Src=N'AffectDomain' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T18)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'AffectDomain')
        THROW 52102,N'Projection count mismatch: ImpactScopes',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureRelation') WHERE Src=N'VentureRelation';

    -- VentureRelations
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid] INTO #R23T20
        FROM dbo.[VentureRelations] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T20 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[RelationName] AS [RelationName],
           i.UnitGuid AS [UnitGuid]
    FROM #R23L20 s
    JOIN #R23Item i ON i.Src=N'VentureRelation' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T20)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureRelation')
        THROW 52102,N'Projection count mismatch: VentureRelations',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureControliState') WHERE Src=N'VentureControliState';

    -- VentureControlStatuses
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] INTO #R23T22
        FROM dbo.[VentureControlStatuses] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T22 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description]
    FROM #R23L22 s
    JOIN #R23Item i ON i.Src=N'VentureControliState' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T22)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureControliState')
        THROW 52102,N'Projection count mismatch: VentureControlStatuses',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureControliType') WHERE Src=N'VentureControliType';

    -- VentureControlTypes
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription] INTO #R23T23
        FROM dbo.[VentureControlTypes] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T23 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[ControlDescription] AS [ControlDescription]
    FROM #R23L23 s
    JOIN #R23Item i ON i.Src=N'VentureControliType' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T23)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureControliType')
        THROW 52102,N'Projection count mismatch: VentureControlTypes',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RelationPersVenture') WHERE Src=N'RelationPersVenture';

    -- VentureResponsibilities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved] INTO #R23T24
        FROM dbo.[VentureResponsibilities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T24 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved]
    FROM #R23L24 s
    JOIN #R23Item i ON i.Src=N'RelationPersVenture' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T24)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RelationPersVenture')
        THROW 52102,N'Projection count mismatch: VentureResponsibilities',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RelationOfficeVenture' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RelationOfficeVenture' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RelationOfficeVenture') WHERE Src=N'RelationOfficeVenture';

    -- VentureResponsibleUnits
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId] INTO #R23T25
        FROM dbo.[VentureResponsibleUnits] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T25 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           i.UnitGuid AS [UnitGuid],
           f0.NewId AS [VentureResponsibilityId]
    FROM #R23L25 s
    JOIN #R23Item i ON i.Src=N'RelationOfficeVenture' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RelationPersVenture' AND f0.OldId=s.[VentureResponsibilityId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T25)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RelationOfficeVenture')
        THROW 52102,N'Projection count mismatch: VentureResponsibleUnits',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskTypeInside') WHERE Src=N'RiskTypeInside';

    -- InternalRiskTypes
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2] INTO #R23T26
        FROM dbo.[InternalRiskTypes] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T26 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[Type] AS [Type],
           s.[RiskGroupName] AS [RiskGroupName],
           s.[Comment1] AS [Comment1],
           s.[Comment2] AS [Comment2]
    FROM #R23L26 s
    JOIN #R23Item i ON i.Src=N'RiskTypeInside' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T26)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskTypeInside')
        THROW 52102,N'Projection count mismatch: InternalRiskTypes',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureResponse') WHERE Src=N'VentureResponse';

    -- VentureResponses
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType] INTO #R23T27
        FROM dbo.[VentureResponses] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T27 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[ResponseDescription] AS [ResponseDescription],
           s.[ResponseType] AS [ResponseType]
    FROM #R23L27 s
    JOIN #R23Item i ON i.Src=N'VentureResponse' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T27)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureResponse')
        THROW 52102,N'Projection count mismatch: VentureResponses',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'Venture' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'Venture' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Venture') WHERE Src=N'Venture';

    -- Ventures
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo] INTO #R23T19
        FROM dbo.[Ventures] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T19 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [InternalRiskTypeId],
           i.UnitGuid AS [UnitGuid],
           s.[FormNumber] AS [FormNumber],
           s.[VentureType] AS [VentureType],
           s.[Description] AS [Description],
           s.[VentureIdentity] AS [VentureIdentity],
           s.[CreationDate] AS [CreationDate],
           s.[DateWrite] AS [DateWrite],
           f1.NewId AS [ProcessStepId],
           f2.NewId AS [ProcessPeriodId],
           f3.NewId AS [ImpactId],
           s.[SendType] AS [SendType],
           f4.NewId AS [PeriodId],
           f5.NewId AS [VentureResponseId],
           s.[TopReport] AS [TopReport],
           s.[ManageChangeNo] AS [ManageChangeNo]
    FROM #R23L19 s
    JOIN #R23Item i ON i.Src=N'Venture' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskTypeInside' AND f0.OldId=s.[InternalRiskTypeId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'FlwProcessBox' AND f1.OldId=s.[ProcessStepId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'ProcessDorehHdr' AND f2.OldId=s.[ProcessPeriodId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'Impact' AND f3.OldId=s.[ImpactId] AND f3.PositionId=k.PositionId
    LEFT JOIN #R23Keys f4 ON f4.Src=N'VenturePeriod' AND f4.OldId=s.[PeriodId] AND f4.PositionId=k.PositionId
    LEFT JOIN #R23Keys f5 ON f5.Src=N'VentureResponse' AND f5.OldId=s.[VentureResponseId] AND f5.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T19)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Venture')
        THROW 52102,N'Projection count mismatch: Ventures',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureAnalize' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureAnalize' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureAnalize') WHERE Src=N'VentureAnalize';

    -- VentureAnalyses
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId] INTO #R23T08
        FROM dbo.[VentureAnalyses] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T08 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [VentureId],
           s.[CreationDate] AS [CreationDate],
           f1.NewId AS [VentureProbabilityId],
           f2.NewId AS [IntensityId],
           f3.NewId AS [CompatibilityId],
           f4.NewId AS [ComplexityId],
           f5.NewId AS [UrgencyId],
           f6.NewId AS [DurationId],
           f7.NewId AS [ImpactId],
           f8.NewId AS [VenturePeriodId],
           f9.NewId AS [ProcessStepId],
           f10.NewId AS [ProcessPeriodId],
           s.[SendType] AS [SendType],
           f11.NewId AS [ImpactScopeId],
           f12.NewId AS [DominoEffectId]
    FROM #R23L08 s
    JOIN #R23Item i ON i.Src=N'VentureAnalize' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.[VentureId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'Tbl_Probability' AND f1.OldId=s.[VentureProbabilityId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Intensity' AND f2.OldId=s.[IntensityId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'Compatibility' AND f3.OldId=s.[CompatibilityId] AND f3.PositionId=k.PositionId
    LEFT JOIN #R23Keys f4 ON f4.Src=N'Complexity' AND f4.OldId=s.[ComplexityId] AND f4.PositionId=k.PositionId
    LEFT JOIN #R23Keys f5 ON f5.Src=N'Imediacy' AND f5.OldId=s.[UrgencyId] AND f5.PositionId=k.PositionId
    LEFT JOIN #R23Keys f6 ON f6.Src=N'Durance' AND f6.OldId=s.[DurationId] AND f6.PositionId=k.PositionId
    LEFT JOIN #R23Keys f7 ON f7.Src=N'Impact' AND f7.OldId=s.[ImpactId] AND f7.PositionId=k.PositionId
    LEFT JOIN #R23Keys f8 ON f8.Src=N'VenturePeriod' AND f8.OldId=s.[VenturePeriodId] AND f8.PositionId=k.PositionId
    LEFT JOIN #R23Keys f9 ON f9.Src=N'FlwProcessBox' AND f9.OldId=s.[ProcessStepId] AND f9.PositionId=k.PositionId
    LEFT JOIN #R23Keys f10 ON f10.Src=N'ProcessDorehHdr' AND f10.OldId=s.[ProcessPeriodId] AND f10.PositionId=k.PositionId
    LEFT JOIN #R23Keys f11 ON f11.Src=N'AffectDomain' AND f11.OldId=s.[ImpactScopeId] AND f11.PositionId=k.PositionId
    LEFT JOIN #R23Keys f12 ON f12.Src=N'DominoAffect' AND f12.OldId=s.[DominoEffectId] AND f12.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T08)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureAnalize')
        THROW 52102,N'Projection count mismatch: VentureAnalyses',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureMerge' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureMerge' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureMerge') WHERE Src=N'VentureMerge';

    -- VentureMerges
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId] INTO #R23T28
        FROM dbo.[VentureMerges] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T28 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [VentureId],
           f1.NewId AS [RelatedId],
           s.[CreationDate] AS [CreationDate],
           f2.NewId AS [LastProcessStepId]
    FROM #R23L28 s
    JOIN #R23Item i ON i.Src=N'VentureMerge' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.[VentureId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'Venture' AND f1.OldId=s.[RelatedId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'FlwProcessBox' AND f2.OldId=s.[LastProcessStepId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T28)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureMerge')
        THROW 52102,N'Projection count mismatch: VentureMerges',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Strategies') WHERE Src=N'Strategies';

    -- RiskStrategies
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore] INTO #R23T29
        FROM dbo.[RiskStrategies] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T29 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[LatinName] AS [LatinName],
           s.[Title] AS [Title],
           s.[QSPMScore] AS [QSPMScore]
    FROM #R23L29 s
    JOIN #R23Item i ON i.Src=N'Strategies' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T29)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Strategies')
        THROW 52102,N'Projection count mismatch: RiskStrategies',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'StraImpactItem') WHERE Src=N'StraImpactItem';

    -- StrategyImpactItems
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score] INTO #R23T30
        FROM dbo.[StrategyImpactItems] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T30 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           s.[Score] AS [Score]
    FROM #R23L30 s
    JOIN #R23Item i ON i.Src=N'StraImpactItem' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T30)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'StraImpactItem')
        THROW 52102,N'Projection count mismatch: StrategyImpactItems',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureStrategyImpact' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureStrategyImpact' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureStrategyImpact') WHERE Src=N'VentureStrategyImpact';

    -- VentureStrategyImpacts
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId] INTO #R23T31
        FROM dbo.[VentureStrategyImpacts] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T31 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [VentureId],
           f1.NewId AS [RiskStrategyId],
           f2.NewId AS [StrategyImpactItemId]
    FROM #R23L31 s
    JOIN #R23Item i ON i.Src=N'VentureStrategyImpact' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.[VentureId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'Strategies' AND f1.OldId=s.[RiskStrategyId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'StraImpactItem' AND f2.OldId=s.[StrategyImpactItemId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T31)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureStrategyImpact')
        THROW 52102,N'Projection count mismatch: VentureStrategyImpacts',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskType') WHERE Src=N'RiskType';

    -- RiskTypes
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences] INTO #R23T32
        FROM dbo.[RiskTypes] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T32 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           i.UnitGuid AS [UnitGuid],
           CASE WHEN EXISTS(SELECT 1 FROM #R23Edge e WHERE e.ParentSrc=N'RiskType' AND e.ParentKey=s.Id) THEN 1 ELSE 0 END AS [HasLegacyReferences]
    FROM #R23L32 s
    JOIN #R23Item i ON i.Src=N'RiskType' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T32)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskType')
        THROW 52102,N'Projection count mismatch: RiskTypes',1;
    ;WITH dup AS (SELECT Id,COUNT_BIG(*) OVER(PARTITION BY [PositionGuid],[Title]) AS copies FROM #R23T32 WHERE [PositionGuid] IS NOT NULL AND [Title] IS NOT NULL)
    INSERT #R23Issue SELECT k.Src,k.OldId,CONCAT(N'Duplicate [PositionGuid],[Title] position ',k.PositionId),k.PositionId,N'Positions'
        FROM dup JOIN #R23Keys k ON k.Src=N'RiskType' AND k.NewId=dup.Id WHERE dup.copies>1;
    DELETE k FROM #R23Keys k JOIN #R23Issue i ON i.Src=k.Src AND i.OldId=k.OldId
        AND i.LegacyKey=k.PositionId WHERE k.Src=N'RiskType' AND i.Reason LIKE N'Duplicate%';
    DELETE x FROM #R23T32 x WHERE NOT EXISTS(SELECT 1 FROM #R23Keys k WHERE k.Src=N'RiskType' AND k.NewId=x.Id);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23T32) WHERE Src=N'RiskType';
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvFeatureAndEffectsHdr') WHERE Src=N'EnvFeatureAndEffectsHdr';

    -- EnvironmentalAssessments
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber] INTO #R23T34
        FROM dbo.[EnvironmentalAssessments] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T34 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Date] AS [Date],
           s.[Year] AS [Year],
           s.[ProcessLevelId] AS [ProcessLevelId],
           i.UnitGuid AS [UnitGuid],
           s.[ProcessType] AS [ProcessType],
           s.[SendType] AS [SendType],
           s.[FormNumber] AS [FormNumber]
    FROM #R23L34 s
    JOIN #R23Item i ON i.Src=N'EnvFeatureAndEffectsHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T34)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvFeatureAndEffectsHdr')
        THROW 52102,N'Projection count mismatch: EnvironmentalAssessments',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'EnvFeatureAndEffectsDtl' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'EnvFeatureAndEffectsDtl' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvFeatureAndEffectsDtl') WHERE Src=N'EnvFeatureAndEffectsDtl';

    -- EnvironmentalAssessmentDetails
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType] INTO #R23T03
        FROM dbo.[EnvironmentalAssessmentDetails] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T03 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [EnvironmentalAssessmentId],
           f1.NewId AS [EnvironmentalActivityId],
           s.[PhysicalScore] AS [PhysicalScore],
           s.[PhysicalId] AS [PhysicalId],
           s.[DischargeScore] AS [DischargeScore],
           s.[DischargeId] AS [DischargeId],
           s.[ToxicityScore] AS [ToxicityScore],
           s.[ToxicityId] AS [ToxicityId],
           s.[ControlScore] AS [ControlScore],
           s.[ControlId] AS [ControlId],
           s.[DegreeScore] AS [DegreeScore],
           s.[DegreeId] AS [DegreeId],
           s.[SensitivityScore] AS [SensitivityScore],
           s.[SensitivityId] AS [SensitivityId],
           s.[LifeCycleScore] AS [LifeCycleScore],
           s.[LifeCycleId] AS [LifeCycleId],
           s.[LegalRequirementScore] AS [LegalRequirementScore],
           s.[LegalRequirementId] AS [LegalRequirementId],
           s.[ResourceWasteScore] AS [ResourceWasteScore],
           s.[ResourceWasteId] AS [ResourceWasteId],
           s.[Quantity] AS [Quantity],
           s.[ProbabilityScore] AS [ProbabilityScore],
           s.[ProbabilityId] AS [ProbabilityId],
           s.[DetectionScore] AS [DetectionScore],
           s.[DetectabilityId] AS [DetectabilityId],
           s.[ControlCoefficient] AS [ControlCoefficient],
           s.[CoefficientId] AS [CoefficientId],
           s.[Actions] AS [Actions],
           s.[IsNormal] AS [IsNormal],
           s.[IsAbnormal] AS [IsAbnormal],
           s.[IsEmergency] AS [IsEmergency],
           s.[DangerType] AS [DangerType]
    FROM #R23L03 s
    JOIN #R23Item i ON i.Src=N'EnvFeatureAndEffectsDtl' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'EnvFeatureAndEffectsHdr' AND f0.OldId=s.[EnvironmentalAssessmentId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'EnvActivity' AND f1.OldId=s.[EnvironmentalActivityId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T03)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvFeatureAndEffectsDtl')
        THROW 52102,N'Projection count mismatch: EnvironmentalAssessmentDetails',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'QFeatureEffects' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'QFeatureEffects' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'QFeatureEffects') WHERE Src=N'QFeatureEffects';

    -- EnvironmentalMeasurements
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid] INTO #R23T06
        FROM dbo.[EnvironmentalMeasurements] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T06 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [EnvironmentalParameterId],
           s.[ParameterQtyFeatureEffectsId] AS [ParameterQtyFeatureEffectsId],
           f1.NewId AS [EnvironmentalAssessmentDetailId],
           s.[Amount] AS [Amount],
           s.[EnvironmentalParameterGuid] AS [EnvironmentalParameterGuid]
    FROM #R23L06 s
    JOIN #R23Item i ON i.Src=N'QFeatureEffects' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'ParameterFeatureEffects' AND f0.OldId=s.[EnvironmentalParameterId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'EnvFeatureAndEffectsDtl' AND f1.OldId=s.[EnvironmentalAssessmentDetailId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T06)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'QFeatureEffects')
        THROW 52102,N'Projection count mismatch: EnvironmentalMeasurements',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Probability') WHERE Src=N'Probability';

    -- Probabilities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences] INTO #R23T35
        FROM dbo.[Probabilities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T35 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           s.[Abbreviation] AS [Abbreviation],
           s.[LatinDesc] AS [LatinDesc],
           s.[Comment] AS [Comment],
           CASE WHEN EXISTS(SELECT 1 FROM #R23Edge e WHERE e.ParentSrc=N'Probability' AND e.ParentKey=s.Id) THEN 1 ELSE 0 END AS [HasLegacyReferences]
    FROM #R23L35 s
    JOIN #R23Item i ON i.Src=N'Probability' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T35)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Probability')
        THROW 52102,N'Projection count mismatch: Probabilities',1;
    ;WITH dup AS (SELECT Id,COUNT_BIG(*) OVER(PARTITION BY [PositionGuid],[Abbreviation]) AS copies FROM #R23T35 WHERE [PositionGuid] IS NOT NULL AND [Abbreviation] IS NOT NULL)
    INSERT #R23Issue SELECT k.Src,k.OldId,CONCAT(N'Duplicate [PositionGuid],[Abbreviation] position ',k.PositionId),k.PositionId,N'Positions'
        FROM dup JOIN #R23Keys k ON k.Src=N'Probability' AND k.NewId=dup.Id WHERE dup.copies>1;
    DELETE k FROM #R23Keys k JOIN #R23Issue i ON i.Src=k.Src AND i.OldId=k.OldId
        AND i.LegacyKey=k.PositionId WHERE k.Src=N'Probability' AND i.Reason LIKE N'Duplicate%';
    DELETE x FROM #R23T35 x WHERE NOT EXISTS(SELECT 1 FROM #R23Keys k WHERE k.Src=N'Probability' AND k.NewId=x.Id);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23T35) WHERE Src=N'Probability';
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Consequence') WHERE Src=N'Consequence';

    -- Consequences
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences] INTO #R23T36
        FROM dbo.[Consequences] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T36 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           s.[Number] AS [Number],
           s.[LatinDesc] AS [LatinDesc],
           s.[Comment] AS [Comment],
           CASE WHEN EXISTS(SELECT 1 FROM #R23Edge e WHERE e.ParentSrc=N'Consequence' AND e.ParentKey=s.Id) THEN 1 ELSE 0 END AS [HasLegacyReferences]
    FROM #R23L36 s
    JOIN #R23Item i ON i.Src=N'Consequence' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T36)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Consequence')
        THROW 52102,N'Projection count mismatch: Consequences',1;
    ;WITH dup AS (SELECT Id,COUNT_BIG(*) OVER(PARTITION BY [PositionGuid],[Title]) AS copies FROM #R23T36 WHERE [PositionGuid] IS NOT NULL AND [Title] IS NOT NULL)
    INSERT #R23Issue SELECT k.Src,k.OldId,CONCAT(N'Duplicate [PositionGuid],[Title] position ',k.PositionId),k.PositionId,N'Positions'
        FROM dup JOIN #R23Keys k ON k.Src=N'Consequence' AND k.NewId=dup.Id WHERE dup.copies>1;
    DELETE k FROM #R23Keys k JOIN #R23Issue i ON i.Src=k.Src AND i.OldId=k.OldId
        AND i.LegacyKey=k.PositionId WHERE k.Src=N'Consequence' AND i.Reason LIKE N'Duplicate%';
    DELETE x FROM #R23T36 x WHERE NOT EXISTS(SELECT 1 FROM #R23Keys k WHERE k.Src=N'Consequence' AND k.NewId=x.Id);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23T36) WHERE Src=N'Consequence';
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'Approach') WHERE Src=N'Approach';

    -- Approaches
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] INTO #R23T38
        FROM dbo.[Approaches] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T38 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L38 s
    JOIN #R23Item i ON i.Src=N'Approach' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T38)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'Approach')
        THROW 52102,N'Projection count mismatch: Approaches',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'ForceRisk' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'ForceRisk' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'ForceRisk') WHERE Src=N'ForceRisk';

    -- RiskSeverities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity] INTO #R23T39
        FROM dbo.[RiskSeverities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T39 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[Abbreviation] AS [Abbreviation],
           f0.NewId AS [ApproachId],
           s.[IsFormIdentity] AS [IsFormIdentity]
    FROM #R23L39 s
    JOIN #R23Item i ON i.Src=N'ForceRisk' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Approach' AND f0.OldId=s.[ApproachId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T39)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'ForceRisk')
        THROW 52102,N'Projection count mismatch: RiskSeverities',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'GradeRisk' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'GradeRisk' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'GradeRisk') WHERE Src=N'GradeRisk';

    -- RiskGrades
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId] INTO #R23T40
        FROM dbo.[RiskGrades] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T40 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [ProbabilityId],
           f1.NewId AS [RiskSeverityId],
           f2.NewId AS [ConsequenceId]
    FROM #R23L40 s
    JOIN #R23Item i ON i.Src=N'GradeRisk' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Probability' AND f0.OldId=s.[ProbabilityId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'ForceRisk' AND f1.OldId=s.[RiskSeverityId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Consequence' AND f2.OldId=s.[ConsequenceId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T40)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'GradeRisk')
        THROW 52102,N'Projection count mismatch: RiskGrades',1;
    ;WITH dup AS (SELECT Id,COUNT_BIG(*) OVER(PARTITION BY [PositionGuid],[ProbabilityId],[ConsequenceId]) AS copies FROM #R23T40 WHERE [PositionGuid] IS NOT NULL AND [ProbabilityId] IS NOT NULL AND [ConsequenceId] IS NOT NULL)
    INSERT #R23Issue SELECT k.Src,k.OldId,CONCAT(N'Duplicate [PositionGuid],[ProbabilityId],[ConsequenceId] position ',k.PositionId),k.PositionId,N'Positions'
        FROM dup JOIN #R23Keys k ON k.Src=N'GradeRisk' AND k.NewId=dup.Id WHERE dup.copies>1;
    DELETE k FROM #R23Keys k JOIN #R23Issue i ON i.Src=k.Src AND i.OldId=k.OldId
        AND i.LegacyKey=k.PositionId WHERE k.Src=N'GradeRisk' AND i.Reason LIKE N'Duplicate%';
    DELETE x FROM #R23T40 x WHERE NOT EXISTS(SELECT 1 FROM #R23Keys k WHERE k.Src=N'GradeRisk' AND k.NewId=x.Id);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23T40) WHERE Src=N'GradeRisk';
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'WorkFlow' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'WorkFlow' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'WorkFlow') WHERE Src=N'WorkFlow';

    -- Workflows
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime] INTO #R23T43
        FROM dbo.[Workflows] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T43 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [FormDefinitionId],
           s.[MasterId] AS [MasterId],
           s.[DetailId] AS [DetailId],
           f1.NewId AS [ProcessStepId],
           i.ReceiverGuid AS [ReceiverPositionGuid],
           pos.[Guid] AS [SenderPositionGuid],
           s.[Date] AS [Date],
           s.[Time] AS [Time],
           s.[Comment] AS [Comment],
           s.[IsRead] AS [IsRead],
           s.[SendType] AS [SendType],
           s.[ReceivedDate] AS [ReceivedDate],
           s.[ReceivedTime] AS [ReceivedTime]
    FROM #R23L43 s
    JOIN #R23Item i ON i.Src=N'WorkFlow' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'TblForms' AND f0.OldId=s.[FormDefinitionId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'FlwProcessBox' AND f1.OldId=s.[ProcessStepId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T43)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'WorkFlow')
        THROW 52102,N'Projection count mismatch: Workflows',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'HazarsType') WHERE Src=N'HazarsType';

    -- HazardTypes
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title] INTO #R23T44
        FROM dbo.[HazardTypes] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T44 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title]
    FROM #R23L44 s
    JOIN #R23Item i ON i.Src=N'HazarsType' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T44)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'HazarsType')
        THROW 52102,N'Projection count mismatch: HazardTypes',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'JobHazardsPeriod') WHERE Src=N'JobHazardsPeriod';

    -- JobHazardPeriods
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId] INTO #R23T49
        FROM dbo.[JobHazardPeriods] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T49 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[StartDate] AS [StartDate],
           s.[EndDate] AS [EndDate],
           s.[ClosePeriod] AS [ClosePeriod],
           s.[PeriodDescription] AS [PeriodDescription],
           s.[IsVisible] AS [IsVisible],
           s.[JobHazardPeriodId] AS [JobHazardPeriodId]
    FROM #R23L49 s
    JOIN #R23Item i ON i.Src=N'JobHazardsPeriod' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T49)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'JobHazardsPeriod')
        THROW 52102,N'Projection count mismatch: JobHazardPeriods',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'JobHazardsHdr' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'JobHazardsHdr' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'JobHazardsHdr') WHERE Src=N'JobHazardsHdr';

    -- JobHazards
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId] INTO #R23T45
        FROM dbo.[JobHazards] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T45 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[CreationDate] AS [CreationDate],
           s.[Title] AS [Title],
           f0.NewId AS [HazardTypeId],
           i.UnitGuid AS [UnitGuid],
           s.[FormNumber] AS [FormNumber],
           s.[FormDate] AS [FormDate],
           f1.NewId AS [ProcessPeriodId],
           f2.NewId AS [ProcessStepId],
           s.[NormalType] AS [NormalType],
           s.[SendType] AS [SendType],
           f3.NewId AS [JobHazardPeriodId]
    FROM #R23L45 s
    JOIN #R23Item i ON i.Src=N'JobHazardsHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'HazarsType' AND f0.OldId=s.[HazardTypeId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'ProcessDorehHdr' AND f1.OldId=s.[ProcessPeriodId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'FlwProcessBox' AND f2.OldId=s.[ProcessStepId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'JobHazardsPeriod' AND f3.OldId=s.[JobHazardPeriodId] AND f3.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T45)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'JobHazardsHdr')
        THROW 52102,N'Projection count mismatch: JobHazards',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureControli' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureControli' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureControli') WHERE Src=N'VentureControli';

    -- VentureControls
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId] INTO #R23T21
        FROM dbo.[VentureControls] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T21 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [VentureId],
           s.[Description] AS [Description],
           s.[Comment] AS [Comment],
           f1.NewId AS [VentureControlStatusId],
           s.[Number] AS [Number],
           s.[ControlStatusDescription] AS [ControlStatusDescription],
           s.[CreationDate] AS [CreationDate],
           f2.NewId AS [VentureControlTypeId],
           i.UnitGuid AS [LeadUnitGuid],
           s.[VentureRelationList] AS [VentureRelationList],
           s.[DuplicatedId] AS [DuplicatedId],
           s.[ActionDate] AS [ActionDate],
           f3.NewId AS [FormDefinitionId],
           f4.NewId AS [EnvironmentalAssessmentDetailId],
           f5.NewId AS [JobHazardId]
    FROM #R23L21 s
    JOIN #R23Item i ON i.Src=N'VentureControli' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.VentureId AND s.FormDefinitionId=3 AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'VentureControliState' AND f1.OldId=s.[VentureControlStatusId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'VentureControliType' AND f2.OldId=s.[VentureControlTypeId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'TblForms' AND f3.OldId=s.[FormDefinitionId] AND f3.PositionId=k.PositionId
    LEFT JOIN #R23Keys f4 ON f4.Src=N'EnvFeatureAndEffectsDtl' AND f4.OldId=s.VentureId AND s.FormDefinitionId=4 AND f4.PositionId=k.PositionId
    LEFT JOIN #R23Keys f5 ON f5.Src=N'JobHazardsHdr' AND f5.OldId=s.VentureId AND s.FormDefinitionId=5 AND f5.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T21)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureControli')
        THROW 52102,N'Projection count mismatch: VentureControls',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'JobHazardsAnalize' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'JobHazardsAnalize' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'JobHazardsAnalize') WHERE Src=N'JobHazardsAnalize';

    -- JobHazardAnalyses
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType] INTO #R23T48
        FROM dbo.[JobHazardAnalyses] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T48 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [JobHazardId],
           f1.NewId AS [VentureProbabilityId],
           f2.NewId AS [IntensityId],
           s.[CreationDate] AS [CreationDate],
           f3.NewId AS [JobHazardPeriodId],
           s.[SendType] AS [SendType]
    FROM #R23L48 s
    JOIN #R23Item i ON i.Src=N'JobHazardsAnalize' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'JobHazardsHdr' AND f0.OldId=s.[JobHazardId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'Tbl_Probability' AND f1.OldId=s.[VentureProbabilityId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Intensity' AND f2.OldId=s.[IntensityId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'JobHazardsPeriod' AND f3.OldId=s.[JobHazardPeriodId] AND f3.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T48)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'JobHazardsAnalize')
        THROW 52102,N'Projection count mismatch: JobHazardAnalyses',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvEffects') WHERE Src=N'EnvEffects';

    -- EnvironmentalEffects
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] INTO #R23T54
        FROM dbo.[EnvironmentalEffects] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T54 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L54 s
    JOIN #R23Item i ON i.Src=N'EnvEffects' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T54)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvEffects')
        THROW 52102,N'Projection count mismatch: EnvironmentalEffects',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'EnvEffectsList' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'EnvEffectsList' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvEffectsList') WHERE Src=N'EnvEffectsList';

    -- EnvironmentalEffectLinks
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type] INTO #R23T55
        FROM dbo.[EnvironmentalEffectLinks] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T55 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[TableValueId] AS [TableValueId],
           f0.NewId AS [EnvironmentalAssessmentDetailId],
           s.[Type] AS [Type]
    FROM #R23L55 s
    JOIN #R23Item i ON i.Src=N'EnvEffectsList' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'EnvFeatureAndEffectsDtl' AND f0.OldId=s.[EnvironmentalAssessmentDetailId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T55)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvEffectsList')
        THROW 52102,N'Projection count mismatch: EnvironmentalEffectLinks',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvFeature') WHERE Src=N'EnvFeature';

    -- EnvironmentalAspects
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] INTO #R23T56
        FROM dbo.[EnvironmentalAspects] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T56 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L56 s
    JOIN #R23Item i ON i.Src=N'EnvFeature' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T56)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvFeature')
        THROW 52102,N'Projection count mismatch: EnvironmentalAspects',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvFeatureDefault') WHERE Src=N'EnvFeatureDefault';

    -- EnvironmentalAspectDefaults
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series] INTO #R23T57
        FROM dbo.[EnvironmentalAspectDefaults] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T57 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Value] AS [Value],
           s.[StartDate] AS [StartDate],
           s.[EndDate] AS [EndDate],
           s.[Series] AS [Series]
    FROM #R23L57 s
    JOIN #R23Item i ON i.Src=N'EnvFeatureDefault' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T57)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvFeatureDefault')
        THROW 52102,N'Projection count mismatch: EnvironmentalAspectDefaults',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvTemplateOffice') WHERE Src=N'EnvTemplateOffice';

    -- EnvironmentalTemplateUnits
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType] INTO #R23T60
        FROM dbo.[EnvironmentalTemplateUnits] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T60 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           i.UnitGuid AS [UnitGuid],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L60 s
    JOIN #R23Item i ON i.Src=N'EnvTemplateOffice' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T60)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvTemplateOffice')
        THROW 52102,N'Projection count mismatch: EnvironmentalTemplateUnits',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'EnvTemplateActivity' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'EnvTemplateActivity' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvTemplateActivity') WHERE Src=N'EnvTemplateActivity';

    -- EnvironmentalTemplateActivities
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid] INTO #R23T58
        FROM dbo.[EnvironmentalTemplateActivities] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T58 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [EnvironmentalActivityId],
           f1.NewId AS [EnvironmentalTemplateUnitId],
           office.UnitGuid AS [UnitGuid]
    FROM #R23L58 s
    JOIN #R23Item i ON i.Src=N'EnvTemplateActivity' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'EnvActivity' AND f0.OldId=s.[EnvironmentalActivityId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'EnvTemplateOffice' AND f1.OldId=s.[EnvironmentalTemplateUnitId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Item office ON office.Src=N'EnvTemplateOffice' AND office.OldId=s.EnvironmentalTemplateUnitId;
    IF (SELECT COUNT_BIG(*) FROM #R23T58)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvTemplateActivity')
        THROW 52102,N'Projection count mismatch: EnvironmentalTemplateActivities',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'EnvTemplateFeature' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'EnvTemplateFeature' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'EnvTemplateFeature') WHERE Src=N'EnvTemplateFeature';

    -- EnvironmentalTemplateAspects
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType] INTO #R23T59
        FROM dbo.[EnvironmentalTemplateAspects] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T59 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[TableId] AS [TableId],
           f0.NewId AS [EnvironmentalTemplateActivityId],
           s.[ProcessType] AS [ProcessType]
    FROM #R23L59 s
    JOIN #R23Item i ON i.Src=N'EnvTemplateFeature' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'EnvTemplateActivity' AND f0.OldId=s.[EnvironmentalTemplateActivityId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T59)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'EnvTemplateFeature')
        THROW 52102,N'Projection count mismatch: EnvironmentalTemplateAspects',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'HdrStructure') WHERE Src=N'HdrStructure';

    -- ImportLayouts
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType] INTO #R23T61
        FROM dbo.[ImportLayouts] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T61 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           s.[Separator] AS [Separator],
           s.[FileType] AS [FileType]
    FROM #R23L61 s
    JOIN #R23Item i ON i.Src=N'HdrStructure' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T61)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'HdrStructure')
        THROW 52102,N'Projection count mismatch: ImportLayouts',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'DtlStructure' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'DtlStructure' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'DtlStructure') WHERE Src=N'DtlStructure';

    -- ImportFields
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex] INTO #R23T53
        FROM dbo.[ImportFields] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T53 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [ImportLayoutId],
           s.[RowNumber] AS [RowNumber],
           s.[LName] AS [LName],
           s.[FName] AS [FName],
           s.[FieldType] AS [FieldType],
           s.[ColumnNumber] AS [ColumnNumber],
           s.[CharacterCount] AS [CharacterCount],
           s.[StartIndex] AS [StartIndex]
    FROM #R23L53 s
    JOIN #R23Item i ON i.Src=N'DtlStructure' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'HdrStructure' AND f0.OldId=s.[ImportLayoutId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T53)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'DtlStructure')
        THROW 52102,N'Projection count mismatch: ImportFields',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'JobHazardsAgent' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'JobHazardsAgent' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'JobHazardsAgent') WHERE Src=N'JobHazardsAgent';

    -- JobHazardFactors
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate] INTO #R23T64
        FROM dbo.[JobHazardFactors] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T64 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Title] AS [Title],
           f0.NewId AS [JobHazardId],
           s.[Model] AS [Model],
           s.[CreationDate] AS [CreationDate]
    FROM #R23L64 s
    JOIN #R23Item i ON i.Src=N'JobHazardsAgent' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'JobHazardsHdr' AND f0.OldId=s.[JobHazardId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T64)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'JobHazardsAgent')
        THROW 52102,N'Projection count mismatch: JobHazardFactors',1;
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskForms') WHERE Src=N'RiskForms';

    -- RiskAssessmentForms
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name] INTO #R23T68
        FROM dbo.[RiskAssessmentForms] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T68 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Name] AS [Name]
    FROM #R23L68 s
    JOIN #R23Item i ON i.Src=N'RiskForms' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T68)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskForms')
        THROW 52102,N'Projection count mismatch: RiskAssessmentForms',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskMain' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskMain' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskMain') WHERE Src=N'RiskMain';

    -- RiskRecords
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId] INTO #R23T33
        FROM dbo.[RiskRecords] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T33 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [RiskAssessmentFormId],
           s.[Date] AS [Date],
           s.[ProcessType] AS [ProcessType],
           s.[GroupDescription] AS [GroupDescription],
           s.[Description] AS [Description],
           s.[FirstConsequence] AS [FirstConsequence],
           s.[SecondConsequence] AS [SecondConsequence],
           s.[ThirdConsequence] AS [ThirdConsequence],
           s.[Comment] AS [Comment],
           s.[TimeRisk] AS [TimeRisk],
           s.[LocationType] AS [LocationType],
           s.[Identity] AS [Identity],
           f1.NewId AS [InternalRiskTypeId],
           i.UnitGuid AS [UnitGuid],
           f2.NewId AS [RiskTypeId]
    FROM #R23L33 s
    JOIN #R23Item i ON i.Src=N'RiskMain' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskForms' AND f0.OldId=s.[RiskAssessmentFormId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskTypeInside' AND f1.OldId=s.[InternalRiskTypeId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'RiskType' AND f2.OldId=s.[RiskTypeId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T33)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskMain')
        THROW 52102,N'Projection count mismatch: RiskRecords',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskAnalize' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskAnalize' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskAnalize') WHERE Src=N'RiskAnalize';

    -- RiskAnalyses
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId] INTO #R23T42
        FROM dbo.[RiskAnalyses] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T42 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Date] AS [Date],
           s.[Number] AS [Number],
           f0.NewId AS [RiskRecordId],
           f1.NewId AS [ConsequenceId],
           f2.NewId AS [ProbabilityId],
           s.[ApproachIds] AS [ApproachIds],
           f3.NewId AS [ProcessStepId],
           f4.NewId AS [ProcessPeriodId]
    FROM #R23L42 s
    JOIN #R23Item i ON i.Src=N'RiskAnalize' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskMain' AND f0.OldId=s.[RiskRecordId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'Consequence' AND f1.OldId=s.[ConsequenceId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Probability' AND f2.OldId=s.[ProbabilityId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'FlwProcessBox' AND f3.OldId=s.[ProcessStepId] AND f3.PositionId=k.PositionId
    LEFT JOIN #R23Keys f4 ON f4.Src=N'ProcessDorehHdr' AND f4.OldId=s.[ProcessPeriodId] AND f4.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T42)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskAnalize')
        THROW 52102,N'Projection count mismatch: RiskAnalyses',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskHdr' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskHdr' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskHdr') WHERE Src=N'RiskHdr';

    -- RiskHeaders
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId] INTO #R23T46
        FROM dbo.[RiskHeaders] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T46 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Date] AS [Date],
           s.[Number] AS [Number],
           i.UnitGuid AS [UnitGuid],
           f0.NewId AS [ProcessStepId],
           f1.NewId AS [ProcessPeriodId],
           f2.NewId AS [RiskAssessmentFormId],
           s.[ExternalFormHeaderId] AS [ExternalFormHeaderId]
    FROM #R23L46 s
    JOIN #R23Item i ON i.Src=N'RiskHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'FlwProcessBox' AND f0.OldId=s.[ProcessStepId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'ProcessDorehHdr' AND f1.OldId=s.[ProcessPeriodId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'RiskForms' AND f2.OldId=s.[RiskAssessmentFormId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T46)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskHdr')
        THROW 52102,N'Projection count mismatch: RiskHeaders',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskDtl' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskDtl' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskDtl') WHERE Src=N'RiskDtl';

    -- RiskDetails
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds] INTO #R23T41
        FROM dbo.[RiskDetails] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T41 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [RiskHeaderId],
           s.[Description] AS [Description],
           f1.NewId AS [RiskTypeId],
           f2.NewId AS [ConsequenceId],
           f3.NewId AS [ProbabilityId],
           s.[ExternalFormId] AS [ExternalFormId],
           s.[AmelType] AS [AmelType],
           s.[ApproachIds] AS [ApproachIds]
    FROM #R23L41 s
    JOIN #R23Item i ON i.Src=N'RiskDtl' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskHdr' AND f0.OldId=s.[RiskHeaderId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskType' AND f1.OldId=s.[RiskTypeId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Consequence' AND f2.OldId=s.[ConsequenceId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'Probability' AND f3.OldId=s.[ProbabilityId] AND f3.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T41)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskDtl')
        THROW 52102,N'Projection count mismatch: RiskDetails',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'IdentityHdr' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'IdentityHdr' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'IdentityHdr') WHERE Src=N'IdentityHdr';

    -- RiskIdentifications
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId] INTO #R23T37
        FROM dbo.[RiskIdentifications] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T37 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [RiskDetailId],
           f1.NewId AS [RiskHeaderId],
           s.[LocationType] AS [LocationType],
           s.[Comment] AS [Comment],
           s.[TimeRisk] AS [TimeRisk],
           s.[Identity] AS [Identity],
           s.[Date] AS [Date],
           s.[InternalRiskTypeIds] AS [InternalRiskTypeIds],
           s.[InternalRiskApproachIds] AS [InternalRiskApproachIds],
           f2.NewId AS [InternalRiskTypeId]
    FROM #R23L37 s
    JOIN #R23Item i ON i.Src=N'IdentityHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskDtl' AND f0.OldId=s.[RiskDetailId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskHdr' AND f1.OldId=s.[RiskHeaderId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'RiskTypeInside' AND f2.OldId=s.[InternalRiskTypeId] AND f2.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T37)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'IdentityHdr')
        THROW 52102,N'Projection count mismatch: RiskIdentifications',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'TblConvertRisk' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'TblConvertRisk' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'TblConvertRisk') WHERE Src=N'TblConvertRisk';

    -- RiskConversions
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions] INTO #R23T47
        FROM dbo.[RiskConversions] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T47 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Type] AS [Type],
           s.[Description] AS [Description],
           s.[Probability] AS [Probability],
           s.[Consequence] AS [Consequence],
           s.[MitigationActions] AS [MitigationActions],
           f0.NewId AS [RiskHeaderId],
           s.[Comment] AS [Comment],
           s.[PriorMitigationActions] AS [PriorMitigationActions]
    FROM #R23L47 s
    JOIN #R23Item i ON i.Src=N'TblConvertRisk' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskHdr' AND f0.OldId=s.[RiskHeaderId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T47)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'TblConvertRisk')
        THROW 52102,N'Projection count mismatch: RiskConversions',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'AccessRiskForms' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'AccessRiskForms' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'AccessRiskForms') WHERE Src=N'AccessRiskForms';

    -- RiskFormPermissions
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId] INTO #R23T50
        FROM dbo.[RiskFormPermissions] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T50 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [RiskAssessmentFormId]
    FROM #R23L50 s
    JOIN #R23Item i ON i.Src=N'AccessRiskForms' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskForms' AND f0.OldId=s.[RiskAssessmentFormId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T50)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'AccessRiskForms')
        THROW 52102,N'Projection count mismatch: RiskFormPermissions',1;
    ;WITH dup AS (SELECT Id,COUNT_BIG(*) OVER(PARTITION BY [PositionGuid],[RiskAssessmentFormId]) AS copies FROM #R23T50 WHERE [PositionGuid] IS NOT NULL AND [RiskAssessmentFormId] IS NOT NULL)
    INSERT #R23Issue SELECT k.Src,k.OldId,CONCAT(N'Duplicate [PositionGuid],[RiskAssessmentFormId] position ',k.PositionId),k.PositionId,N'Positions'
        FROM dup JOIN #R23Keys k ON k.Src=N'AccessRiskForms' AND k.NewId=dup.Id WHERE dup.copies>1;
    DELETE k FROM #R23Keys k JOIN #R23Issue i ON i.Src=k.Src AND i.OldId=k.OldId
        AND i.LegacyKey=k.PositionId WHERE k.Src=N'AccessRiskForms' AND i.Reason LIKE N'Duplicate%';
    DELETE x FROM #R23T50 x WHERE NOT EXISTS(SELECT 1 FROM #R23Keys k WHERE k.Src=N'AccessRiskForms' AND k.NewId=x.Id);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23T50) WHERE Src=N'AccessRiskForms';
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'ControlHdr' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'ControlHdr' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'ControlHdr') WHERE Src=N'ControlHdr';

    -- ControlHeaders
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId] INTO #R23T52
        FROM dbo.[ControlHeaders] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T52 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Date] AS [Date],
           s.[ProjectId] AS [ProjectId],
           f0.NewId AS [ProcessStepId],
           f1.NewId AS [ProcessPeriodId],
           s.[Number] AS [Number],
           f2.NewId AS [RiskDetailId],
           f3.NewId AS [RiskHeaderId]
    FROM #R23L52 s
    JOIN #R23Item i ON i.Src=N'ControlHdr' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'FlwProcessBox' AND f0.OldId=s.[ProcessStepId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'ProcessDorehHdr' AND f1.OldId=s.[ProcessPeriodId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'RiskDtl' AND f2.OldId=s.[RiskDetailId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'RiskHdr' AND f3.OldId=s.[RiskHeaderId] AND f3.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T52)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'ControlHdr')
        THROW 52102,N'Projection count mismatch: ControlHeaders',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'ControlDtl' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'ControlDtl' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'ControlDtl') WHERE Src=N'ControlDtl';

    -- ControlDetails
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid] INTO #R23T51
        FROM dbo.[ControlDetails] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T51 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [ControlHeaderId],
           s.[StartDate] AS [StartDate],
           s.[EndDate] AS [EndDate],
           s.[ProjectDetailId] AS [ProjectDetailId],
           s.[Description] AS [Description],
           s.[Resources] AS [Resources],
           i.ExecutorGuid AS [ExecutorPositionGuid]
    FROM #R23L51 s
    JOIN #R23Item i ON i.Src=N'ControlDtl' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'ControlHdr' AND f0.OldId=s.[ControlHeaderId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T51)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'ControlDtl')
        THROW 52102,N'Projection count mismatch: ControlDetails',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'IdentityComControl' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'IdentityComControl' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'IdentityComControl') WHERE Src=N'IdentityComControl';

    -- IdentificationControlComments
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] INTO #R23T62
        FROM dbo.[IdentificationControlComments] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T62 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           f0.NewId AS [RiskIdentificationId]
    FROM #R23L62 s
    JOIN #R23Item i ON i.Src=N'IdentityComControl' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'IdentityHdr' AND f0.OldId=s.[RiskIdentificationId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T62)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'IdentityComControl')
        THROW 52102,N'Projection count mismatch: IdentificationControlComments',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'IdentityComManage' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'IdentityComManage' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'IdentityComManage') WHERE Src=N'IdentityComManage';

    -- IdentificationManagementComments
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] INTO #R23T63
        FROM dbo.[IdentificationManagementComments] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T63 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           f0.NewId AS [RiskIdentificationId]
    FROM #R23L63 s
    JOIN #R23Item i ON i.Src=N'IdentityComManage' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'IdentityHdr' AND f0.OldId=s.[RiskIdentificationId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T63)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'IdentityComManage')
        THROW 52102,N'Projection count mismatch: IdentificationManagementComments',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskActions' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskActions' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskActions') WHERE Src=N'RiskActions';

    -- RiskMitigationActions
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State] INTO #R23T65
        FROM dbo.[RiskMitigationActions] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T65 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           f0.NewId AS [RiskDetailId],
           s.[State] AS [State]
    FROM #R23L65 s
    JOIN #R23Item i ON i.Src=N'RiskActions' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskDtl' AND f0.OldId=s.[RiskDetailId] AND f0.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T65)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskActions')
        THROW 52102,N'Projection count mismatch: RiskMitigationActions',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskAnalizeLog' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskAnalizeLog' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskAnalizeLog') WHERE Src=N'RiskAnalizeLog';

    -- RiskAnalysisLogs
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds] INTO #R23T66
        FROM dbo.[RiskAnalysisLogs] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T66 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Date] AS [Date],
           f0.NewId AS [RiskAnalysisId],
           f1.NewId AS [RiskRecordId],
           s.[PreviousAnalysisDate] AS [PreviousAnalysisDate],
           f2.NewId AS [ConsequenceBeforeId],
           f3.NewId AS [ProbabilityBeforeId],
           s.[PreviousApproachIds] AS [PreviousApproachIds],
           f4.NewId AS [ProcessStepId],
           f5.NewId AS [ProcessPeriodId],
           s.[NewAnalysisDate] AS [NewAnalysisDate],
           f6.NewId AS [ConsequenceAfterId],
           s.[NewApproachIds] AS [NewApproachIds]
    FROM #R23L66 s
    JOIN #R23Item i ON i.Src=N'RiskAnalizeLog' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskAnalize' AND f0.OldId=s.[RiskAnalysisId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskMain' AND f1.OldId=s.[RiskRecordId] AND f1.PositionId=k.PositionId
    LEFT JOIN #R23Keys f2 ON f2.Src=N'Consequence' AND f2.OldId=s.[ConsequenceBeforeId] AND f2.PositionId=k.PositionId
    LEFT JOIN #R23Keys f3 ON f3.Src=N'Probability' AND f3.OldId=s.[ProbabilityBeforeId] AND f3.PositionId=k.PositionId
    LEFT JOIN #R23Keys f4 ON f4.Src=N'FlwProcessBox' AND f4.OldId=s.[ProcessStepId] AND f4.PositionId=k.PositionId
    LEFT JOIN #R23Keys f5 ON f5.Src=N'ProcessDorehHdr' AND f5.OldId=s.[ProcessPeriodId] AND f5.PositionId=k.PositionId
    LEFT JOIN #R23Keys f6 ON f6.Src=N'Consequence' AND f6.OldId=s.[ConsequenceAfterId] AND f6.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T66)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskAnalizeLog')
        THROW 52102,N'Projection count mismatch: RiskAnalysisLogs',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'RiskControl' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'RiskControl' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'RiskControl') WHERE Src=N'RiskControl';

    -- RiskControls
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId] INTO #R23T67
        FROM dbo.[RiskControls] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T67 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[ProcessType] AS [ProcessType],
           s.[Comment] AS [Comment],
           s.[MasterId] AS [MasterId],
           f0.NewId AS [RiskAnalysisId],
           f1.NewId AS [RiskRecordId]
    FROM #R23L67 s
    JOIN #R23Item i ON i.Src=N'RiskControl' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'RiskAnalize' AND f0.OldId=s.[RiskAnalysisId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskMain' AND f1.OldId=s.[RiskRecordId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T67)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'RiskControl')
        THROW 52102,N'Projection count mismatch: RiskControls',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VentureAgent' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VentureAgent' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VentureAgent') WHERE Src=N'VentureAgent';

    -- VentureAgents
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId] INTO #R23T69
        FROM dbo.[VentureAgents] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T69 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           s.[Description] AS [Description],
           f0.NewId AS [VentureId],
           f1.NewId AS [AgentRiskTypeInsideId]
    FROM #R23L69 s
    JOIN #R23Item i ON i.Src=N'VentureAgent' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.[VentureId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskTypeInside' AND f1.OldId=s.[AgentRiskTypeInsideId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T69)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VentureAgent')
        THROW 52102,N'Projection count mismatch: VentureAgents',1;
    -- Resolve references after validation of every parent in this position.
    INSERT #R23Gap
    SELECT e.Src,e.OldId,k.PositionId,e.FieldName,e.ParentSrc,e.ParentKey,
        CASE WHEN e.FieldName IN (N'EnvironmentalAssessmentId',N'EnvironmentalAssessmentDetailId',N'VentureId',N'JobHazardId',N'VentureResponsibilityId',N'RiskDetailId',N'RiskHeaderId',N'RiskAnalysisId',N'RiskRecordId',N'ControlHeaderId',N'ImportLayoutId',N'EnvironmentalTemplateUnitId',N'EnvironmentalTemplateActivityId',N'RiskIdentificationId',N'RiskAssessmentFormId',N'FormDefinitionId',N'RelatedId',N'ProbabilityId',N'ConsequenceId',N'ProcessStepId',N'ProcessPeriodId') THEN 1 ELSE 0 END,
        CASE WHEN p.OldId IS NULL THEN N'Missing legacy row'
             WHEN p.OwnerId<>k.PositionId AND p.Shareable=0 THEN N'Different position'
             ELSE N'Parent excluded' END
    FROM #R23Edge e JOIN #R23Keys k ON k.Src=e.Src AND k.OldId=e.OldId
    LEFT JOIN #R23Item p ON p.Src=e.ParentSrc AND p.OldId=e.ParentKey
    WHERE e.Src=N'VenturePositive' AND NOT EXISTS(SELECT 1 FROM #R23Keys z
        WHERE z.Src=e.ParentSrc AND z.OldId=e.ParentKey AND z.PositionId=k.PositionId);
    DELETE k FROM #R23Keys k WHERE k.Src=N'VenturePositive' AND EXISTS
        (SELECT 1 FROM #R23Gap g WHERE g.Src=k.Src AND g.OldId=k.OldId AND g.PositionId=k.PositionId AND g.BlockRow=1);
    UPDATE #R23Stats SET PlannedRows=(SELECT COUNT_BIG(*) FROM #R23Keys WHERE Src=N'VenturePositive') WHERE Src=N'VenturePositive';

    -- VenturePositiveFactors
    SELECT TOP (0) [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId] INTO #R23T70
        FROM dbo.[VenturePositiveFactors] CROSS JOIN (VALUES(1)) dummy(dummy23);
    INSERT #R23T70 ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId])
    SELECT k.NewId AS [Id],
           k.OldId AS [LegacyId],
           k.RowGuid AS [Guid],
           pos.[Guid] AS [PositionGuid],
           1 AS [Revision],
           @Now AS [Created],
           i.CreatorGuid AS [CreatedBy],
           1 AS [IsActive],
           3 AS [IsLocked],
           0 AS [IsRemoved],
           f0.NewId AS [VentureId],
           s.[Description] AS [Description],
           s.[VenturePtype] AS [VenturePtype],
           s.[CreationDate] AS [CreationDate],
           f1.NewId AS [PositiveRiskTypeInsideId]
    FROM #R23L70 s
    JOIN #R23Item i ON i.Src=N'VenturePositive' AND i.OldId=s.Id
    JOIN #R23Keys k ON k.Src=i.Src AND k.OldId=i.OldId
    JOIN #R23Pos pos ON pos.Id=k.PositionId
    LEFT JOIN #R23Keys f0 ON f0.Src=N'Venture' AND f0.OldId=s.[VentureId] AND f0.PositionId=k.PositionId
    LEFT JOIN #R23Keys f1 ON f1.Src=N'RiskTypeInside' AND f1.OldId=s.[PositiveRiskTypeInsideId] AND f1.PositionId=k.PositionId;
    IF (SELECT COUNT_BIG(*) FROM #R23T70)<>(SELECT PlannedRows FROM #R23Stats WHERE Src=N'VenturePositive')
        THROW 52102,N'Projection count mismatch: VenturePositiveFactors',1;
    -- گزارش مواردی که والد حتی در مبدأ وجود ندارد و مالک فرزند قابل تعیین نیست
    INSERT #R23Issue
    SELECT e.Src,e.OldId,CONCAT(e.FieldName,N' missing legacy parent'),e.ParentKey,e.ParentSrc
    FROM #R23Edge e JOIN #R23Item i ON i.Src=e.Src AND i.OldId=e.OldId
    WHERE i.OwnerId IS NULL AND NOT EXISTS
        (SELECT 1 FROM #R23Item p WHERE p.Src=e.ParentSrc AND p.OldId=e.ParentKey);
    UPDATE s SET SourceRows=(SELECT COUNT_BIG(*) FROM #R23Item i WHERE i.Src=s.Src) FROM #R23Stats s;
    SELECT s.Src,s.Destination,s.SourceRows,s.PlannedRows,
        (SELECT COUNT_BIG(*) FROM #R23Item i WHERE i.Src=s.Src AND NOT EXISTS
         (SELECT 1 FROM #R23Keys k WHERE k.Src=i.Src AND k.OldId=i.OldId AND k.PositionId=i.OwnerId)) AS OmittedOriginals
    FROM #R23Stats s ORDER BY s.Src;
    SELECT i.*,p.PersonnelNo,p.UserId,u.Title AS OldOfficeTitle FROM #R23Issue i
        LEFT JOIN #R23People p ON i.RelatedTable=N'Tbl_Personel' AND p.OldId=i.LegacyKey
        LEFT JOIN #R23Units u ON i.RelatedTable=N'Tbl_Office' AND u.OldId=i.LegacyKey
        ORDER BY i.Src,i.OldId;
    SELECT g.*,CASE WHEN k.NewId IS NULL THEN N'Excluded' ELSE N'NULL' END AS Disposition
    FROM #R23Gap g LEFT JOIN #R23Keys k ON k.Src=g.Src AND k.OldId=g.OldId AND k.PositionId=g.PositionId
    ORDER BY g.Src,g.OldId,g.PositionId;
    -- قبل از اجرای قطعی، توزیع رکوردها میان سمت‌ها و واحدهای تطبیق یافته را مرور کنید.
    SELECT k.Src,k.PositionId,p.UnitId AS PositionUnitId,COUNT_BIG(*) AS PlannedRows
        FROM #R23Keys k JOIN #R23Pos p ON p.Id=k.PositionId
        GROUP BY k.Src,k.PositionId,p.UnitId ORDER BY k.Src,k.PositionId;
    SELECT a.OldId,a.PersonnelNo,a.UserId,a.PositionId FROM #R23People a
        WHERE EXISTS(SELECT 1 FROM #R23Item i WHERE a.OldId IN(i.PersonKey,i.PositionPerson,i.ReceiverKey,i.ExecutorKey))
        ORDER BY a.OldId;
    SELECT u.OldId,u.Title,u.UnitId FROM #R23Units u
        WHERE EXISTS(SELECT 1 FROM #R23Item i WHERE i.OfficeKey=u.OldId) ORDER BY u.OldId;
    IF @Apply=1 AND ISNULL(@AllowPartial,0)=0 AND
        (EXISTS(SELECT 1 FROM #R23Issue) OR EXISTS(SELECT 1 FROM #R23Gap))
        THROW 52101,N'ابتدا گزارش را ذخیره و بررسی کنید. برای پذیرش موارد کنارگذاشته‌شده و روابط خالی، AllowPartial را ۱ کنید.',1;

    IF @Apply=1
    BEGIN

        SET @IdentityTable=N'FormDefinitions';
        SET IDENTITY_INSERT dbo.[FormDefinitions] ON;
        INSERT dbo.[FormDefinitions] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T00;
        SET IDENTITY_INSERT dbo.[FormDefinitions] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[FormDefinitions]) WHERE Src=N'TblForms';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'TblForms' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T00
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM dbo.[FormDefinitions])
            THROW 52104,N'Verification failed: FormDefinitions',1;

        SET @IdentityTable=N'ProcessPeriods';
        SET IDENTITY_INSERT dbo.[ProcessPeriods] ON;
        INSERT dbo.[ProcessPeriods] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId] FROM #R23T01;
        SET IDENTITY_INSERT dbo.[ProcessPeriods] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ProcessPeriods]) WHERE Src=N'ProcessDorehHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'ProcessDorehHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId] FROM #R23T01
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[FormDefinitionId] FROM dbo.[ProcessPeriods])
            THROW 52104,N'Verification failed: ProcessPeriods',1;

        SET @IdentityTable=N'ProcessSteps';
        SET IDENTITY_INSERT dbo.[ProcessSteps] ON;
        INSERT dbo.[ProcessSteps] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription] FROM #R23T02;
        SET IDENTITY_INSERT dbo.[ProcessSteps] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ProcessSteps]) WHERE Src=N'FlwProcessBox';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'FlwProcessBox' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription] FROM #R23T02
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FirstDescription],[SecondDescription] FROM dbo.[ProcessSteps])
            THROW 52104,N'Verification failed: ProcessSteps',1;

        SET @IdentityTable=N'EnvironmentalParameters';
        SET IDENTITY_INSERT dbo.[EnvironmentalParameters] ON;
        INSERT dbo.[EnvironmentalParameters] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit] FROM #R23T04;
        SET IDENTITY_INSERT dbo.[EnvironmentalParameters] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalParameters]) WHERE Src=N'ParameterFeatureEffects';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'ParameterFeatureEffects' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit] FROM #R23T04
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Parent],[LevelNo],[Code],[IsLastLevel],[Title],[Score],[TotalCode],[PollutantTitle],[MeasuringUnit],[AcceptableLimit] FROM dbo.[EnvironmentalParameters])
            THROW 52104,N'Verification failed: EnvironmentalParameters',1;

        SET @IdentityTable=N'EnvironmentalActivities';
        SET IDENTITY_INSERT dbo.[EnvironmentalActivities] ON;
        INSERT dbo.[EnvironmentalActivities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType] FROM #R23T05;
        SET IDENTITY_INSERT dbo.[EnvironmentalActivities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalActivities]) WHERE Src=N'EnvActivity';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvActivity' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType] FROM #R23T05
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Exception],[ProcessType] FROM dbo.[EnvironmentalActivities])
            THROW 52104,N'Verification failed: EnvironmentalActivities',1;

        SET @IdentityTable=N'Impacts';
        SET IDENTITY_INSERT dbo.[Impacts] ON;
        INSERT dbo.[Impacts] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T07;
        SET IDENTITY_INSERT dbo.[Impacts] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Impacts]) WHERE Src=N'Impact';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Impact' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T07
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM dbo.[Impacts])
            THROW 52104,N'Verification failed: Impacts',1;

        SET @IdentityTable=N'Urgencies';
        SET IDENTITY_INSERT dbo.[Urgencies] ON;
        INSERT dbo.[Urgencies] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType] FROM #R23T10;
        SET IDENTITY_INSERT dbo.[Urgencies] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Urgencies]) WHERE Src=N'Imediacy';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Imediacy' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType] FROM #R23T10
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UrgencyDescription],[UrgencyNumber],[VentureType] FROM dbo.[Urgencies])
            THROW 52104,N'Verification failed: Urgencies',1;

        SET @IdentityTable=N'Durations';
        SET IDENTITY_INSERT dbo.[Durations] ON;
        INSERT dbo.[Durations] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType] FROM #R23T11;
        SET IDENTITY_INSERT dbo.[Durations] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Durations]) WHERE Src=N'Durance';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Durance' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType] FROM #R23T11
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[DurationDescription],[DurationNumber],[VentureType] FROM dbo.[Durations])
            THROW 52104,N'Verification failed: Durations',1;

        SET @IdentityTable=N'Complexities';
        SET IDENTITY_INSERT dbo.[Complexities] ON;
        INSERT dbo.[Complexities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber] FROM #R23T14;
        SET IDENTITY_INSERT dbo.[Complexities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Complexities]) WHERE Src=N'Complexity';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Complexity' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber] FROM #R23T14
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ComplexityDescription],[ComplexityNumber] FROM dbo.[Complexities])
            THROW 52104,N'Verification failed: Complexities',1;

        SET @IdentityTable=N'DominoEffects';
        SET IDENTITY_INSERT dbo.[DominoEffects] ON;
        INSERT dbo.[DominoEffects] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM #R23T15;
        SET IDENTITY_INSERT dbo.[DominoEffects] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[DominoEffects]) WHERE Src=N'DominoAffect';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'DominoAffect' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM #R23T15
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM dbo.[DominoEffects])
            THROW 52104,N'Verification failed: DominoEffects',1;

        SET @IdentityTable=N'VenturePeriods';
        SET IDENTITY_INSERT dbo.[VenturePeriods] ON;
        INSERT dbo.[VenturePeriods] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId] FROM #R23T16;
        SET IDENTITY_INSERT dbo.[VenturePeriods] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VenturePeriods]) WHERE Src=N'VenturePeriod';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VenturePeriod' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId] FROM #R23T16
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[RelatedId] FROM dbo.[VenturePeriods])
            THROW 52104,N'Verification failed: VenturePeriods',1;

        SET @IdentityTable=N'VentureColumns';
        SET IDENTITY_INSERT dbo.[VentureColumns] ON;
        INSERT dbo.[VentureColumns] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId] FROM #R23T17;
        SET IDENTITY_INSERT dbo.[VentureColumns] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureColumns]) WHERE Src=N'VentureColumnName';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureColumnName' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId] FROM #R23T17
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[FormDefinitionId] FROM dbo.[VentureColumns])
            THROW 52104,N'Verification failed: VentureColumns',1;

        SET @IdentityTable=N'VentureProbabilities';
        SET IDENTITY_INSERT dbo.[VentureProbabilities] ON;
        INSERT dbo.[VentureProbabilities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType] FROM #R23T09;
        SET IDENTITY_INSERT dbo.[VentureProbabilities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureProbabilities]) WHERE Src=N'Tbl_Probability';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Tbl_Probability' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType] FROM #R23T09
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityDescription],[ProbabilityNumber],[VentureColumnId],[VentureType] FROM dbo.[VentureProbabilities])
            THROW 52104,N'Verification failed: VentureProbabilities',1;

        SET @IdentityTable=N'Intensities';
        SET IDENTITY_INSERT dbo.[Intensities] ON;
        INSERT dbo.[Intensities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType] FROM #R23T12;
        SET IDENTITY_INSERT dbo.[Intensities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Intensities]) WHERE Src=N'Intensity';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Intensity' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType] FROM #R23T12
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[IntensityFactor],[IntensityTitle],[IntensityRange],[VentureColumnId],[VentureType] FROM dbo.[Intensities])
            THROW 52104,N'Verification failed: Intensities',1;

        SET @IdentityTable=N'Compatibilities';
        SET IDENTITY_INSERT dbo.[Compatibilities] ON;
        INSERT dbo.[Compatibilities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType] FROM #R23T13;
        SET IDENTITY_INSERT dbo.[Compatibilities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Compatibilities]) WHERE Src=N'Compatibility';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Compatibility' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType] FROM #R23T13
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CompatibilityDescription],[CompatibilityNumber],[VentureColumnId],[VentureType] FROM dbo.[Compatibilities])
            THROW 52104,N'Verification failed: Compatibilities',1;

        SET @IdentityTable=N'ImpactScopes';
        SET IDENTITY_INSERT dbo.[ImpactScopes] ON;
        INSERT dbo.[ImpactScopes] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM #R23T18;
        SET IDENTITY_INSERT dbo.[ImpactScopes] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ImpactScopes]) WHERE Src=N'AffectDomain';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'AffectDomain' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM #R23T18
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score],[VentureType] FROM dbo.[ImpactScopes])
            THROW 52104,N'Verification failed: ImpactScopes',1;

        SET @IdentityTable=N'VentureRelations';
        SET IDENTITY_INSERT dbo.[VentureRelations] ON;
        INSERT dbo.[VentureRelations] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid] FROM #R23T20;
        SET IDENTITY_INSERT dbo.[VentureRelations] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureRelations]) WHERE Src=N'VentureRelation';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureRelation' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid] FROM #R23T20
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RelationName],[UnitGuid] FROM dbo.[VentureRelations])
            THROW 52104,N'Verification failed: VentureRelations',1;

        SET @IdentityTable=N'VentureControlStatuses';
        SET IDENTITY_INSERT dbo.[VentureControlStatuses] ON;
        INSERT dbo.[VentureControlStatuses] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T22;
        SET IDENTITY_INSERT dbo.[VentureControlStatuses] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureControlStatuses]) WHERE Src=N'VentureControliState';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureControliState' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM #R23T22
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description] FROM dbo.[VentureControlStatuses])
            THROW 52104,N'Verification failed: VentureControlStatuses',1;

        SET @IdentityTable=N'VentureControlTypes';
        SET IDENTITY_INSERT dbo.[VentureControlTypes] ON;
        INSERT dbo.[VentureControlTypes] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription] FROM #R23T23;
        SET IDENTITY_INSERT dbo.[VentureControlTypes] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureControlTypes]) WHERE Src=N'VentureControliType';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureControliType' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription] FROM #R23T23
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlDescription] FROM dbo.[VentureControlTypes])
            THROW 52104,N'Verification failed: VentureControlTypes',1;

        SET @IdentityTable=N'VentureResponsibilities';
        SET IDENTITY_INSERT dbo.[VentureResponsibilities] ON;
        INSERT dbo.[VentureResponsibilities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved] FROM #R23T24;
        SET IDENTITY_INSERT dbo.[VentureResponsibilities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureResponsibilities]) WHERE Src=N'RelationPersVenture';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RelationPersVenture' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved] FROM #R23T24
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved] FROM dbo.[VentureResponsibilities])
            THROW 52104,N'Verification failed: VentureResponsibilities',1;

        SET @IdentityTable=N'VentureResponsibleUnits';
        SET IDENTITY_INSERT dbo.[VentureResponsibleUnits] ON;
        INSERT dbo.[VentureResponsibleUnits] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId] FROM #R23T25;
        SET IDENTITY_INSERT dbo.[VentureResponsibleUnits] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureResponsibleUnits]) WHERE Src=N'RelationOfficeVenture';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RelationOfficeVenture' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId] FROM #R23T25
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[VentureResponsibilityId] FROM dbo.[VentureResponsibleUnits])
            THROW 52104,N'Verification failed: VentureResponsibleUnits',1;

        SET @IdentityTable=N'InternalRiskTypes';
        SET IDENTITY_INSERT dbo.[InternalRiskTypes] ON;
        INSERT dbo.[InternalRiskTypes] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2] FROM #R23T26;
        SET IDENTITY_INSERT dbo.[InternalRiskTypes] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[InternalRiskTypes]) WHERE Src=N'RiskTypeInside';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskTypeInside' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2] FROM #R23T26
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Type],[RiskGroupName],[Comment1],[Comment2] FROM dbo.[InternalRiskTypes])
            THROW 52104,N'Verification failed: InternalRiskTypes',1;

        SET @IdentityTable=N'VentureResponses';
        SET IDENTITY_INSERT dbo.[VentureResponses] ON;
        INSERT dbo.[VentureResponses] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType] FROM #R23T27;
        SET IDENTITY_INSERT dbo.[VentureResponses] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureResponses]) WHERE Src=N'VentureResponse';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureResponse' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType] FROM #R23T27
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ResponseDescription],[ResponseType] FROM dbo.[VentureResponses])
            THROW 52104,N'Verification failed: VentureResponses',1;

        SET @IdentityTable=N'Ventures';
        SET IDENTITY_INSERT dbo.[Ventures] ON;
        INSERT dbo.[Ventures] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo] FROM #R23T19;
        SET IDENTITY_INSERT dbo.[Ventures] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Ventures]) WHERE Src=N'Venture';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Venture' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo] FROM #R23T19
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[InternalRiskTypeId],[UnitGuid],[FormNumber],[VentureType],[Description],[VentureIdentity],[CreationDate],[DateWrite],[ProcessStepId],[ProcessPeriodId],[ImpactId],[SendType],[PeriodId],[VentureResponseId],[TopReport],[ManageChangeNo] FROM dbo.[Ventures])
            THROW 52104,N'Verification failed: Ventures',1;

        SET @IdentityTable=N'VentureAnalyses';
        SET IDENTITY_INSERT dbo.[VentureAnalyses] ON;
        INSERT dbo.[VentureAnalyses] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId] FROM #R23T08;
        SET IDENTITY_INSERT dbo.[VentureAnalyses] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureAnalyses]) WHERE Src=N'VentureAnalize';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureAnalize' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId] FROM #R23T08
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[CreationDate],[VentureProbabilityId],[IntensityId],[CompatibilityId],[ComplexityId],[UrgencyId],[DurationId],[ImpactId],[VenturePeriodId],[ProcessStepId],[ProcessPeriodId],[SendType],[ImpactScopeId],[DominoEffectId] FROM dbo.[VentureAnalyses])
            THROW 52104,N'Verification failed: VentureAnalyses',1;

        SET @IdentityTable=N'VentureMerges';
        SET IDENTITY_INSERT dbo.[VentureMerges] ON;
        INSERT dbo.[VentureMerges] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId] FROM #R23T28;
        SET IDENTITY_INSERT dbo.[VentureMerges] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureMerges]) WHERE Src=N'VentureMerge';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureMerge' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId] FROM #R23T28
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RelatedId],[CreationDate],[LastProcessStepId] FROM dbo.[VentureMerges])
            THROW 52104,N'Verification failed: VentureMerges',1;

        SET @IdentityTable=N'RiskStrategies';
        SET IDENTITY_INSERT dbo.[RiskStrategies] ON;
        INSERT dbo.[RiskStrategies] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore] FROM #R23T29;
        SET IDENTITY_INSERT dbo.[RiskStrategies] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskStrategies]) WHERE Src=N'Strategies';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Strategies' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore] FROM #R23T29
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[LatinName],[Title],[QSPMScore] FROM dbo.[RiskStrategies])
            THROW 52104,N'Verification failed: RiskStrategies',1;

        SET @IdentityTable=N'StrategyImpactItems';
        SET IDENTITY_INSERT dbo.[StrategyImpactItems] ON;
        INSERT dbo.[StrategyImpactItems] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score] FROM #R23T30;
        SET IDENTITY_INSERT dbo.[StrategyImpactItems] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[StrategyImpactItems]) WHERE Src=N'StraImpactItem';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'StraImpactItem' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score] FROM #R23T30
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Score] FROM dbo.[StrategyImpactItems])
            THROW 52104,N'Verification failed: StrategyImpactItems',1;

        SET @IdentityTable=N'VentureStrategyImpacts';
        SET IDENTITY_INSERT dbo.[VentureStrategyImpacts] ON;
        INSERT dbo.[VentureStrategyImpacts] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId] FROM #R23T31;
        SET IDENTITY_INSERT dbo.[VentureStrategyImpacts] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureStrategyImpacts]) WHERE Src=N'VentureStrategyImpact';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureStrategyImpact' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId] FROM #R23T31
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[RiskStrategyId],[StrategyImpactItemId] FROM dbo.[VentureStrategyImpacts])
            THROW 52104,N'Verification failed: VentureStrategyImpacts',1;

        SET @IdentityTable=N'RiskTypes';
        SET IDENTITY_INSERT dbo.[RiskTypes] ON;
        INSERT dbo.[RiskTypes] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences] FROM #R23T32;
        SET IDENTITY_INSERT dbo.[RiskTypes] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskTypes]) WHERE Src=N'RiskType';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskType' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences] FROM #R23T32
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[UnitGuid],[HasLegacyReferences] FROM dbo.[RiskTypes])
            THROW 52104,N'Verification failed: RiskTypes',1;

        SET @IdentityTable=N'EnvironmentalAssessments';
        SET IDENTITY_INSERT dbo.[EnvironmentalAssessments] ON;
        INSERT dbo.[EnvironmentalAssessments] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber] FROM #R23T34;
        SET IDENTITY_INSERT dbo.[EnvironmentalAssessments] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalAssessments]) WHERE Src=N'EnvFeatureAndEffectsHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvFeatureAndEffectsHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber] FROM #R23T34
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Year],[ProcessLevelId],[UnitGuid],[ProcessType],[SendType],[FormNumber] FROM dbo.[EnvironmentalAssessments])
            THROW 52104,N'Verification failed: EnvironmentalAssessments',1;

        SET @IdentityTable=N'EnvironmentalAssessmentDetails';
        SET IDENTITY_INSERT dbo.[EnvironmentalAssessmentDetails] ON;
        INSERT dbo.[EnvironmentalAssessmentDetails] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType] FROM #R23T03;
        SET IDENTITY_INSERT dbo.[EnvironmentalAssessmentDetails] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalAssessmentDetails]) WHERE Src=N'EnvFeatureAndEffectsDtl';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvFeatureAndEffectsDtl' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType] FROM #R23T03
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalAssessmentId],[EnvironmentalActivityId],[PhysicalScore],[PhysicalId],[DischargeScore],[DischargeId],[ToxicityScore],[ToxicityId],[ControlScore],[ControlId],[DegreeScore],[DegreeId],[SensitivityScore],[SensitivityId],[LifeCycleScore],[LifeCycleId],[LegalRequirementScore],[LegalRequirementId],[ResourceWasteScore],[ResourceWasteId],[Quantity],[ProbabilityScore],[ProbabilityId],[DetectionScore],[DetectabilityId],[ControlCoefficient],[CoefficientId],[Actions],[IsNormal],[IsAbnormal],[IsEmergency],[DangerType] FROM dbo.[EnvironmentalAssessmentDetails])
            THROW 52104,N'Verification failed: EnvironmentalAssessmentDetails',1;

        SET @IdentityTable=N'EnvironmentalMeasurements';
        SET IDENTITY_INSERT dbo.[EnvironmentalMeasurements] ON;
        INSERT dbo.[EnvironmentalMeasurements] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid] FROM #R23T06;
        SET IDENTITY_INSERT dbo.[EnvironmentalMeasurements] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalMeasurements]) WHERE Src=N'QFeatureEffects';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'QFeatureEffects' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid] FROM #R23T06
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalParameterId],[ParameterQtyFeatureEffectsId],[EnvironmentalAssessmentDetailId],[Amount],[EnvironmentalParameterGuid] FROM dbo.[EnvironmentalMeasurements])
            THROW 52104,N'Verification failed: EnvironmentalMeasurements',1;

        SET @IdentityTable=N'Probabilities';
        SET IDENTITY_INSERT dbo.[Probabilities] ON;
        INSERT dbo.[Probabilities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences] FROM #R23T35;
        SET IDENTITY_INSERT dbo.[Probabilities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Probabilities]) WHERE Src=N'Probability';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Probability' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences] FROM #R23T35
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Abbreviation],[LatinDesc],[Comment],[HasLegacyReferences] FROM dbo.[Probabilities])
            THROW 52104,N'Verification failed: Probabilities',1;

        SET @IdentityTable=N'Consequences';
        SET IDENTITY_INSERT dbo.[Consequences] ON;
        INSERT dbo.[Consequences] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences] FROM #R23T36;
        SET IDENTITY_INSERT dbo.[Consequences] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Consequences]) WHERE Src=N'Consequence';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Consequence' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences] FROM #R23T36
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[Number],[LatinDesc],[Comment],[HasLegacyReferences] FROM dbo.[Consequences])
            THROW 52104,N'Verification failed: Consequences',1;

        SET @IdentityTable=N'Approaches';
        SET IDENTITY_INSERT dbo.[Approaches] ON;
        INSERT dbo.[Approaches] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T38;
        SET IDENTITY_INSERT dbo.[Approaches] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Approaches]) WHERE Src=N'Approach';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'Approach' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T38
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM dbo.[Approaches])
            THROW 52104,N'Verification failed: Approaches',1;

        SET @IdentityTable=N'RiskSeverities';
        SET IDENTITY_INSERT dbo.[RiskSeverities] ON;
        INSERT dbo.[RiskSeverities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity] FROM #R23T39;
        SET IDENTITY_INSERT dbo.[RiskSeverities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskSeverities]) WHERE Src=N'ForceRisk';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'ForceRisk' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity] FROM #R23T39
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Abbreviation],[ApproachId],[IsFormIdentity] FROM dbo.[RiskSeverities])
            THROW 52104,N'Verification failed: RiskSeverities',1;

        SET @IdentityTable=N'RiskGrades';
        SET IDENTITY_INSERT dbo.[RiskGrades] ON;
        INSERT dbo.[RiskGrades] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId] FROM #R23T40;
        SET IDENTITY_INSERT dbo.[RiskGrades] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskGrades]) WHERE Src=N'GradeRisk';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'GradeRisk' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId] FROM #R23T40
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProbabilityId],[RiskSeverityId],[ConsequenceId] FROM dbo.[RiskGrades])
            THROW 52104,N'Verification failed: RiskGrades',1;

        SET @IdentityTable=N'Workflows';
        SET IDENTITY_INSERT dbo.[Workflows] ON;
        INSERT dbo.[Workflows] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime] FROM #R23T43;
        SET IDENTITY_INSERT dbo.[Workflows] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[Workflows]) WHERE Src=N'WorkFlow';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'WorkFlow' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime] FROM #R23T43
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[FormDefinitionId],[MasterId],[DetailId],[ProcessStepId],[ReceiverPositionGuid],[SenderPositionGuid],[Date],[Time],[Comment],[IsRead],[SendType],[ReceivedDate],[ReceivedTime] FROM dbo.[Workflows])
            THROW 52104,N'Verification failed: Workflows',1;

        SET @IdentityTable=N'HazardTypes';
        SET IDENTITY_INSERT dbo.[HazardTypes] ON;
        INSERT dbo.[HazardTypes] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title] FROM #R23T44;
        SET IDENTITY_INSERT dbo.[HazardTypes] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[HazardTypes]) WHERE Src=N'HazarsType';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'HazarsType' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title] FROM #R23T44
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title] FROM dbo.[HazardTypes])
            THROW 52104,N'Verification failed: HazardTypes',1;

        SET @IdentityTable=N'JobHazardPeriods';
        SET IDENTITY_INSERT dbo.[JobHazardPeriods] ON;
        INSERT dbo.[JobHazardPeriods] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId] FROM #R23T49;
        SET IDENTITY_INSERT dbo.[JobHazardPeriods] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[JobHazardPeriods]) WHERE Src=N'JobHazardsPeriod';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'JobHazardsPeriod' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId] FROM #R23T49
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[StartDate],[EndDate],[ClosePeriod],[PeriodDescription],[IsVisible],[JobHazardPeriodId] FROM dbo.[JobHazardPeriods])
            THROW 52104,N'Verification failed: JobHazardPeriods',1;

        SET @IdentityTable=N'JobHazards';
        SET IDENTITY_INSERT dbo.[JobHazards] ON;
        INSERT dbo.[JobHazards] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId] FROM #R23T45;
        SET IDENTITY_INSERT dbo.[JobHazards] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[JobHazards]) WHERE Src=N'JobHazardsHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'JobHazardsHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId] FROM #R23T45
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[CreationDate],[Title],[HazardTypeId],[UnitGuid],[FormNumber],[FormDate],[ProcessPeriodId],[ProcessStepId],[NormalType],[SendType],[JobHazardPeriodId] FROM dbo.[JobHazards])
            THROW 52104,N'Verification failed: JobHazards',1;

        SET @IdentityTable=N'VentureControls';
        SET IDENTITY_INSERT dbo.[VentureControls] ON;
        INSERT dbo.[VentureControls] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId] FROM #R23T21;
        SET IDENTITY_INSERT dbo.[VentureControls] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureControls]) WHERE Src=N'VentureControli';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureControli' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId] FROM #R23T21
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[Comment],[VentureControlStatusId],[Number],[ControlStatusDescription],[CreationDate],[VentureControlTypeId],[LeadUnitGuid],[VentureRelationList],[DuplicatedId],[ActionDate],[FormDefinitionId],[EnvironmentalAssessmentDetailId],[JobHazardId] FROM dbo.[VentureControls])
            THROW 52104,N'Verification failed: VentureControls',1;

        SET @IdentityTable=N'JobHazardAnalyses';
        SET IDENTITY_INSERT dbo.[JobHazardAnalyses] ON;
        INSERT dbo.[JobHazardAnalyses] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType] FROM #R23T48;
        SET IDENTITY_INSERT dbo.[JobHazardAnalyses] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[JobHazardAnalyses]) WHERE Src=N'JobHazardsAnalize';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'JobHazardsAnalize' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType] FROM #R23T48
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[JobHazardId],[VentureProbabilityId],[IntensityId],[CreationDate],[JobHazardPeriodId],[SendType] FROM dbo.[JobHazardAnalyses])
            THROW 52104,N'Verification failed: JobHazardAnalyses',1;

        SET @IdentityTable=N'EnvironmentalEffects';
        SET IDENTITY_INSERT dbo.[EnvironmentalEffects] ON;
        INSERT dbo.[EnvironmentalEffects] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T54;
        SET IDENTITY_INSERT dbo.[EnvironmentalEffects] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalEffects]) WHERE Src=N'EnvEffects';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvEffects' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T54
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM dbo.[EnvironmentalEffects])
            THROW 52104,N'Verification failed: EnvironmentalEffects',1;

        SET @IdentityTable=N'EnvironmentalEffectLinks';
        SET IDENTITY_INSERT dbo.[EnvironmentalEffectLinks] ON;
        INSERT dbo.[EnvironmentalEffectLinks] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type] FROM #R23T55;
        SET IDENTITY_INSERT dbo.[EnvironmentalEffectLinks] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalEffectLinks]) WHERE Src=N'EnvEffectsList';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvEffectsList' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type] FROM #R23T55
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableValueId],[EnvironmentalAssessmentDetailId],[Type] FROM dbo.[EnvironmentalEffectLinks])
            THROW 52104,N'Verification failed: EnvironmentalEffectLinks',1;

        SET @IdentityTable=N'EnvironmentalAspects';
        SET IDENTITY_INSERT dbo.[EnvironmentalAspects] ON;
        INSERT dbo.[EnvironmentalAspects] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T56;
        SET IDENTITY_INSERT dbo.[EnvironmentalAspects] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalAspects]) WHERE Src=N'EnvFeature';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvFeature' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM #R23T56
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[ProcessType] FROM dbo.[EnvironmentalAspects])
            THROW 52104,N'Verification failed: EnvironmentalAspects',1;

        SET @IdentityTable=N'EnvironmentalAspectDefaults';
        SET IDENTITY_INSERT dbo.[EnvironmentalAspectDefaults] ON;
        INSERT dbo.[EnvironmentalAspectDefaults] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series] FROM #R23T57;
        SET IDENTITY_INSERT dbo.[EnvironmentalAspectDefaults] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalAspectDefaults]) WHERE Src=N'EnvFeatureDefault';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvFeatureDefault' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series] FROM #R23T57
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Value],[StartDate],[EndDate],[Series] FROM dbo.[EnvironmentalAspectDefaults])
            THROW 52104,N'Verification failed: EnvironmentalAspectDefaults',1;

        SET @IdentityTable=N'EnvironmentalTemplateUnits';
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateUnits] ON;
        INSERT dbo.[EnvironmentalTemplateUnits] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType] FROM #R23T60;
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateUnits] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalTemplateUnits]) WHERE Src=N'EnvTemplateOffice';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvTemplateOffice' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType] FROM #R23T60
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[UnitGuid],[ProcessType] FROM dbo.[EnvironmentalTemplateUnits])
            THROW 52104,N'Verification failed: EnvironmentalTemplateUnits',1;

        SET @IdentityTable=N'EnvironmentalTemplateActivities';
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateActivities] ON;
        INSERT dbo.[EnvironmentalTemplateActivities] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid] FROM #R23T58;
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateActivities] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalTemplateActivities]) WHERE Src=N'EnvTemplateActivity';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvTemplateActivity' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid] FROM #R23T58
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[EnvironmentalActivityId],[EnvironmentalTemplateUnitId],[UnitGuid] FROM dbo.[EnvironmentalTemplateActivities])
            THROW 52104,N'Verification failed: EnvironmentalTemplateActivities',1;

        SET @IdentityTable=N'EnvironmentalTemplateAspects';
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateAspects] ON;
        INSERT dbo.[EnvironmentalTemplateAspects] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType] FROM #R23T59;
        SET IDENTITY_INSERT dbo.[EnvironmentalTemplateAspects] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[EnvironmentalTemplateAspects]) WHERE Src=N'EnvTemplateFeature';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'EnvTemplateFeature' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType] FROM #R23T59
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[TableId],[EnvironmentalTemplateActivityId],[ProcessType] FROM dbo.[EnvironmentalTemplateAspects])
            THROW 52104,N'Verification failed: EnvironmentalTemplateAspects',1;

        SET @IdentityTable=N'ImportLayouts';
        SET IDENTITY_INSERT dbo.[ImportLayouts] ON;
        INSERT dbo.[ImportLayouts] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType] FROM #R23T61;
        SET IDENTITY_INSERT dbo.[ImportLayouts] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ImportLayouts]) WHERE Src=N'HdrStructure';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'HdrStructure' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType] FROM #R23T61
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[Separator],[FileType] FROM dbo.[ImportLayouts])
            THROW 52104,N'Verification failed: ImportLayouts',1;

        SET @IdentityTable=N'ImportFields';
        SET IDENTITY_INSERT dbo.[ImportFields] ON;
        INSERT dbo.[ImportFields] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex] FROM #R23T53;
        SET IDENTITY_INSERT dbo.[ImportFields] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ImportFields]) WHERE Src=N'DtlStructure';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'DtlStructure' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex] FROM #R23T53
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ImportLayoutId],[RowNumber],[LName],[FName],[FieldType],[ColumnNumber],[CharacterCount],[StartIndex] FROM dbo.[ImportFields])
            THROW 52104,N'Verification failed: ImportFields',1;

        SET @IdentityTable=N'JobHazardFactors';
        SET IDENTITY_INSERT dbo.[JobHazardFactors] ON;
        INSERT dbo.[JobHazardFactors] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate] FROM #R23T64;
        SET IDENTITY_INSERT dbo.[JobHazardFactors] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[JobHazardFactors]) WHERE Src=N'JobHazardsAgent';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'JobHazardsAgent' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate] FROM #R23T64
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Title],[JobHazardId],[Model],[CreationDate] FROM dbo.[JobHazardFactors])
            THROW 52104,N'Verification failed: JobHazardFactors',1;

        SET @IdentityTable=N'RiskAssessmentForms';
        SET IDENTITY_INSERT dbo.[RiskAssessmentForms] ON;
        INSERT dbo.[RiskAssessmentForms] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name] FROM #R23T68;
        SET IDENTITY_INSERT dbo.[RiskAssessmentForms] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskAssessmentForms]) WHERE Src=N'RiskForms';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskForms' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name] FROM #R23T68
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Name] FROM dbo.[RiskAssessmentForms])
            THROW 52104,N'Verification failed: RiskAssessmentForms',1;

        SET @IdentityTable=N'RiskRecords';
        SET IDENTITY_INSERT dbo.[RiskRecords] ON;
        INSERT dbo.[RiskRecords] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId] FROM #R23T33;
        SET IDENTITY_INSERT dbo.[RiskRecords] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskRecords]) WHERE Src=N'RiskMain';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskMain' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId] FROM #R23T33
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId],[Date],[ProcessType],[GroupDescription],[Description],[FirstConsequence],[SecondConsequence],[ThirdConsequence],[Comment],[TimeRisk],[LocationType],[Identity],[InternalRiskTypeId],[UnitGuid],[RiskTypeId] FROM dbo.[RiskRecords])
            THROW 52104,N'Verification failed: RiskRecords',1;

        SET @IdentityTable=N'RiskAnalyses';
        SET IDENTITY_INSERT dbo.[RiskAnalyses] ON;
        INSERT dbo.[RiskAnalyses] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId] FROM #R23T42;
        SET IDENTITY_INSERT dbo.[RiskAnalyses] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskAnalyses]) WHERE Src=N'RiskAnalize';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskAnalize' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId] FROM #R23T42
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[RiskRecordId],[ConsequenceId],[ProbabilityId],[ApproachIds],[ProcessStepId],[ProcessPeriodId] FROM dbo.[RiskAnalyses])
            THROW 52104,N'Verification failed: RiskAnalyses',1;

        SET @IdentityTable=N'RiskHeaders';
        SET IDENTITY_INSERT dbo.[RiskHeaders] ON;
        INSERT dbo.[RiskHeaders] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId] FROM #R23T46;
        SET IDENTITY_INSERT dbo.[RiskHeaders] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskHeaders]) WHERE Src=N'RiskHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId] FROM #R23T46
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[Number],[UnitGuid],[ProcessStepId],[ProcessPeriodId],[RiskAssessmentFormId],[ExternalFormHeaderId] FROM dbo.[RiskHeaders])
            THROW 52104,N'Verification failed: RiskHeaders',1;

        SET @IdentityTable=N'RiskDetails';
        SET IDENTITY_INSERT dbo.[RiskDetails] ON;
        INSERT dbo.[RiskDetails] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds] FROM #R23T41;
        SET IDENTITY_INSERT dbo.[RiskDetails] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskDetails]) WHERE Src=N'RiskDtl';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskDtl' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds] FROM #R23T41
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskHeaderId],[Description],[RiskTypeId],[ConsequenceId],[ProbabilityId],[ExternalFormId],[AmelType],[ApproachIds] FROM dbo.[RiskDetails])
            THROW 52104,N'Verification failed: RiskDetails',1;

        SET @IdentityTable=N'RiskIdentifications';
        SET IDENTITY_INSERT dbo.[RiskIdentifications] ON;
        INSERT dbo.[RiskIdentifications] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId] FROM #R23T37;
        SET IDENTITY_INSERT dbo.[RiskIdentifications] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskIdentifications]) WHERE Src=N'IdentityHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'IdentityHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId] FROM #R23T37
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskDetailId],[RiskHeaderId],[LocationType],[Comment],[TimeRisk],[Identity],[Date],[InternalRiskTypeIds],[InternalRiskApproachIds],[InternalRiskTypeId] FROM dbo.[RiskIdentifications])
            THROW 52104,N'Verification failed: RiskIdentifications',1;

        SET @IdentityTable=N'RiskConversions';
        SET IDENTITY_INSERT dbo.[RiskConversions] ON;
        INSERT dbo.[RiskConversions] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions] FROM #R23T47;
        SET IDENTITY_INSERT dbo.[RiskConversions] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskConversions]) WHERE Src=N'TblConvertRisk';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'TblConvertRisk' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions] FROM #R23T47
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Type],[Description],[Probability],[Consequence],[MitigationActions],[RiskHeaderId],[Comment],[PriorMitigationActions] FROM dbo.[RiskConversions])
            THROW 52104,N'Verification failed: RiskConversions',1;

        SET @IdentityTable=N'RiskFormPermissions';
        SET IDENTITY_INSERT dbo.[RiskFormPermissions] ON;
        INSERT dbo.[RiskFormPermissions] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId] FROM #R23T50;
        SET IDENTITY_INSERT dbo.[RiskFormPermissions] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskFormPermissions]) WHERE Src=N'AccessRiskForms';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'AccessRiskForms' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId] FROM #R23T50
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[RiskAssessmentFormId] FROM dbo.[RiskFormPermissions])
            THROW 52104,N'Verification failed: RiskFormPermissions',1;

        SET @IdentityTable=N'ControlHeaders';
        SET IDENTITY_INSERT dbo.[ControlHeaders] ON;
        INSERT dbo.[ControlHeaders] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId] FROM #R23T52;
        SET IDENTITY_INSERT dbo.[ControlHeaders] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ControlHeaders]) WHERE Src=N'ControlHdr';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'ControlHdr' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId] FROM #R23T52
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[ProjectId],[ProcessStepId],[ProcessPeriodId],[Number],[RiskDetailId],[RiskHeaderId] FROM dbo.[ControlHeaders])
            THROW 52104,N'Verification failed: ControlHeaders',1;

        SET @IdentityTable=N'ControlDetails';
        SET IDENTITY_INSERT dbo.[ControlDetails] ON;
        INSERT dbo.[ControlDetails] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid] FROM #R23T51;
        SET IDENTITY_INSERT dbo.[ControlDetails] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[ControlDetails]) WHERE Src=N'ControlDtl';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'ControlDtl' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid] FROM #R23T51
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ControlHeaderId],[StartDate],[EndDate],[ProjectDetailId],[Description],[Resources],[ExecutorPositionGuid] FROM dbo.[ControlDetails])
            THROW 52104,N'Verification failed: ControlDetails',1;

        SET @IdentityTable=N'IdentificationControlComments';
        SET IDENTITY_INSERT dbo.[IdentificationControlComments] ON;
        INSERT dbo.[IdentificationControlComments] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM #R23T62;
        SET IDENTITY_INSERT dbo.[IdentificationControlComments] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[IdentificationControlComments]) WHERE Src=N'IdentityComControl';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'IdentityComControl' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM #R23T62
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM dbo.[IdentificationControlComments])
            THROW 52104,N'Verification failed: IdentificationControlComments',1;

        SET @IdentityTable=N'IdentificationManagementComments';
        SET IDENTITY_INSERT dbo.[IdentificationManagementComments] ON;
        INSERT dbo.[IdentificationManagementComments] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM #R23T63;
        SET IDENTITY_INSERT dbo.[IdentificationManagementComments] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[IdentificationManagementComments]) WHERE Src=N'IdentityComManage';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'IdentityComManage' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM #R23T63
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskIdentificationId] FROM dbo.[IdentificationManagementComments])
            THROW 52104,N'Verification failed: IdentificationManagementComments',1;

        SET @IdentityTable=N'RiskMitigationActions';
        SET IDENTITY_INSERT dbo.[RiskMitigationActions] ON;
        INSERT dbo.[RiskMitigationActions] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State] FROM #R23T65;
        SET IDENTITY_INSERT dbo.[RiskMitigationActions] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskMitigationActions]) WHERE Src=N'RiskActions';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskActions' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State] FROM #R23T65
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[RiskDetailId],[State] FROM dbo.[RiskMitigationActions])
            THROW 52104,N'Verification failed: RiskMitigationActions',1;

        SET @IdentityTable=N'RiskAnalysisLogs';
        SET IDENTITY_INSERT dbo.[RiskAnalysisLogs] ON;
        INSERT dbo.[RiskAnalysisLogs] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds] FROM #R23T66;
        SET IDENTITY_INSERT dbo.[RiskAnalysisLogs] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskAnalysisLogs]) WHERE Src=N'RiskAnalizeLog';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskAnalizeLog' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds] FROM #R23T66
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Date],[RiskAnalysisId],[RiskRecordId],[PreviousAnalysisDate],[ConsequenceBeforeId],[ProbabilityBeforeId],[PreviousApproachIds],[ProcessStepId],[ProcessPeriodId],[NewAnalysisDate],[ConsequenceAfterId],[NewApproachIds] FROM dbo.[RiskAnalysisLogs])
            THROW 52104,N'Verification failed: RiskAnalysisLogs',1;

        SET @IdentityTable=N'RiskControls';
        SET IDENTITY_INSERT dbo.[RiskControls] ON;
        INSERT dbo.[RiskControls] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId] FROM #R23T67;
        SET IDENTITY_INSERT dbo.[RiskControls] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[RiskControls]) WHERE Src=N'RiskControl';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'RiskControl' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId] FROM #R23T67
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[ProcessType],[Comment],[MasterId],[RiskAnalysisId],[RiskRecordId] FROM dbo.[RiskControls])
            THROW 52104,N'Verification failed: RiskControls',1;

        SET @IdentityTable=N'VentureAgents';
        SET IDENTITY_INSERT dbo.[VentureAgents] ON;
        INSERT dbo.[VentureAgents] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId] FROM #R23T69;
        SET IDENTITY_INSERT dbo.[VentureAgents] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VentureAgents]) WHERE Src=N'VentureAgent';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VentureAgent' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId] FROM #R23T69
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[Description],[VentureId],[AgentRiskTypeInsideId] FROM dbo.[VentureAgents])
            THROW 52104,N'Verification failed: VentureAgents',1;

        SET @IdentityTable=N'VenturePositiveFactors';
        SET IDENTITY_INSERT dbo.[VenturePositiveFactors] ON;
        INSERT dbo.[VenturePositiveFactors] ([Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId])
            SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId] FROM #R23T70;
        SET IDENTITY_INSERT dbo.[VenturePositiveFactors] OFF;
        SET @IdentityTable=NULL;
        UPDATE #R23Stats SET WrittenRows=(SELECT COUNT_BIG(*) FROM dbo.[VenturePositiveFactors]) WHERE Src=N'VenturePositive';
        IF EXISTS(SELECT 1 FROM #R23Stats WHERE Src=N'VenturePositive' AND WrittenRows<>PlannedRows)
            OR EXISTS(SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId] FROM #R23T70
                      EXCEPT SELECT [Id],[LegacyId],[Guid],[PositionGuid],[Revision],[Created],[CreatedBy],[IsActive],[IsLocked],[IsRemoved],[VentureId],[Description],[VenturePtype],[CreationDate],[PositiveRiskTypeInsideId] FROM dbo.[VenturePositiveFactors])
            THROW 52104,N'Verification failed: VenturePositiveFactors',1;
    END;
    COMMIT TRANSACTION;
    SELECT @Apply AS Applied,* FROM #R23Stats ORDER BY Src;
    SELECT Src,OldId,PositionId,NewId FROM #R23Keys WHERE NewId<>OldId ORDER BY Src,OldId,PositionId;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    IF @IdentityTable IS NOT NULL
    BEGIN
        SET @Sql=N'SET IDENTITY_INSERT dbo.'+QUOTENAME(@IdentityTable)+N' OFF;';
        EXEC(@Sql);
    END;
    THROW;
END CATCH;
