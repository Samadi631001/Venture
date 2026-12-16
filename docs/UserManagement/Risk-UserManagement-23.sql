USE [UserManagement];
GO
SET NOCOUNT ON;


-- مدیریت ریسک، سیستم ۲۳. در اجرای اول می‌توانید هر دو گزینه را NULL نگه دارید.
-- سپس از خروجی، شناسه سمت و کد گروه را تعیین و کل فایل را دوباره اجرا کنید.
-- مثال برای ثبت و ویرایش: مقدار @PositionId را شناسه واقعی سمت و @GroupCode را N'Editor' بگذارید.
-- Reader مشاهده، Editor مشاهده و ویرایش، Manager مشاهده و ویرایش و حذف
-- برای نقش گردش، کد آن را جداگانه انتخاب کنید. تخصیص‌ها افزایشی هستند.
DECLARE @PositionId int = NULL;
DECLARE @GroupCode nvarchar(50) = NULL;
DECLARE @SystemId int = 23;
DECLARE @ExpectedClientId nvarchar(200) = N'RiskManage';
-- شناسه ثبت‌کننده برای گزارش حسابرسی. مقدار صفر نشان‌دهنده ورود سیستمی است.
DECLARE @CreatedBy uniqueidentifier = '00000000-0000-0000-0000-000000000000';

IF @@TRANCOUNT <> 0
BEGIN
    RAISERROR(N'ابتدا تراکنش باز را به پایان برسانید.',16,1);
    RETURN;
END;
SET XACT_ABORT ON;
IF DB_NAME() <> N'UserManagement'
    THROW 51000, N'فایل را در یک پنجره مستقل روی دیتابیس UserManagement اجرا کنید.', 1;
IF (@PositionId IS NULL AND @GroupCode IS NOT NULL) OR (@PositionId IS NOT NULL AND @GroupCode IS NULL)
    THROW 51001, N'شناسه سمت و کد گروه باید با هم تعیین شوند.', 1;

DECLARE @P TABLE (
  Title nvarchar(150) PRIMARY KEY, [Name] nvarchar(250), ParentTitle nvarchar(150), [Sort] int,
  ActionCode nvarchar(50), PermissionId int
);
INSERT INTO @P (Title,[Name],ParentTitle,[Sort],ActionCode) VALUES
    (N'Workflow.Read', N'کارتابل ارجاعات', NULL, 1, N'Read'),
    (N'Workflow.Write', N'ارسال ارجاع و اقدام در گردش', N'Workflow.Read', 1, N'Write'),
    (N'Workflow.Supervisor', N'تأیید مسئول واحد', N'Workflow.Read', 3, N'Supervisor'),
    (N'Workflow.Liaison', N'رابط ریسک', N'Workflow.Read', 4, N'Liaison'),
    (N'Workflow.Secretary', N'دبیر ریسک', N'Workflow.Read', 5, N'Secretary'),
    (N'Workflow.Committee', N'کمیته ریسک', N'Workflow.Read', 6, N'Committee'),
    (N'Workflow.Review', N'خاتمه و بازبینی', N'Workflow.Read', 7, N'Review'),
    (N'Workflow.Environment', N'کارشناس محیط زیست', N'Workflow.Read', 8, N'Environment'),
    (N'Workflow.Safety', N'کارشناس ایمنی', N'Workflow.Read', 9, N'Safety'),
    (N'Workflow.StartAsLiaison', N'شروع گردش از رابط', N'Workflow.Read', 10, N'StartAsLiaison'),
    (N'Workflow.StartAsSecretary', N'شروع گردش از دبیر', N'Workflow.Read', 11, N'StartAsSecretary'),
    (N'RiskRecord.Read', N'پرونده‌های ریسک', NULL, 2, N'Read'),
    (N'RiskRecord.Write', N'ثبت و ویرایش پرونده‌های ریسک', N'RiskRecord.Read', 1, N'Write'),
    (N'RiskRecord.Delete', N'حذف پرونده‌های ریسک', N'RiskRecord.Read', 2, N'Delete'),
    (N'RiskHeader.Read', N'فرم‌های ثبت ریسک', NULL, 3, N'Read'),
    (N'RiskHeader.Write', N'ثبت و ویرایش فرم‌های ثبت ریسک', N'RiskHeader.Read', 1, N'Write'),
    (N'RiskHeader.Delete', N'حذف فرم‌های ثبت ریسک', N'RiskHeader.Read', 2, N'Delete'),
    (N'RiskDetail.Read', N'جزئیات ریسک', NULL, 4, N'Read'),
    (N'RiskDetail.Write', N'ثبت و ویرایش جزئیات ریسک', N'RiskDetail.Read', 1, N'Write'),
    (N'RiskDetail.Delete', N'حذف جزئیات ریسک', N'RiskDetail.Read', 2, N'Delete'),
    (N'RiskIdentification.Read', N'شناسایی ریسک', NULL, 5, N'Read'),
    (N'RiskIdentification.Write', N'ثبت و ویرایش شناسایی ریسک', N'RiskIdentification.Read', 1, N'Write'),
    (N'RiskIdentification.Delete', N'حذف شناسایی ریسک', N'RiskIdentification.Read', 2, N'Delete'),
    (N'RiskAnalysis.Read', N'تحلیل ریسک', NULL, 6, N'Read'),
    (N'RiskAnalysis.Write', N'ثبت و ویرایش تحلیل ریسک', N'RiskAnalysis.Read', 1, N'Write'),
    (N'RiskAnalysis.Delete', N'حذف تحلیل ریسک', N'RiskAnalysis.Read', 2, N'Delete'),
    (N'RiskAnalysisLog.Read', N'تاریخچه تحلیل', NULL, 7, N'Read'),
    (N'RiskGrade.Read', N'ماتریس ریسک', NULL, 8, N'Read'),
    (N'RiskGrade.Write', N'ثبت و ویرایش ماتریس ریسک', N'RiskGrade.Read', 1, N'Write'),
    (N'RiskGrade.Delete', N'حذف ماتریس ریسک', N'RiskGrade.Read', 2, N'Delete'),
    (N'RiskMitigationAction.Read', N'اقدامات کاهش ریسک', NULL, 9, N'Read'),
    (N'RiskMitigationAction.Write', N'ثبت و ویرایش اقدامات کاهش ریسک', N'RiskMitigationAction.Read', 1, N'Write'),
    (N'RiskMitigationAction.Delete', N'حذف اقدامات کاهش ریسک', N'RiskMitigationAction.Read', 2, N'Delete'),
    (N'RiskControl.Read', N'کنترل ریسک', NULL, 10, N'Read'),
    (N'RiskControl.Write', N'ثبت و ویرایش کنترل ریسک', N'RiskControl.Read', 1, N'Write'),
    (N'RiskControl.Delete', N'حذف کنترل ریسک', N'RiskControl.Read', 2, N'Delete'),
    (N'ControlHeader.Read', N'برنامه‌های کنترل', NULL, 11, N'Read'),
    (N'ControlHeader.Write', N'ثبت و ویرایش برنامه‌های کنترل', N'ControlHeader.Read', 1, N'Write'),
    (N'ControlHeader.Delete', N'حذف برنامه‌های کنترل', N'ControlHeader.Read', 2, N'Delete'),
    (N'ControlDetail.Read', N'جزئیات اقدام کنترلی', NULL, 12, N'Read'),
    (N'ControlDetail.Write', N'ثبت و ویرایش جزئیات اقدام کنترلی', N'ControlDetail.Read', 1, N'Write'),
    (N'ControlDetail.Delete', N'حذف جزئیات اقدام کنترلی', N'ControlDetail.Read', 2, N'Delete'),
    (N'IdentificationControlComment.Read', N'نظرات کنترل', NULL, 13, N'Read'),
    (N'IdentificationControlComment.Write', N'ثبت و ویرایش نظرات کنترل', N'IdentificationControlComment.Read', 1, N'Write'),
    (N'IdentificationControlComment.Delete', N'حذف نظرات کنترل', N'IdentificationControlComment.Read', 2, N'Delete'),
    (N'IdentificationManagementComment.Read', N'نظرات مدیریت', NULL, 14, N'Read'),
    (N'IdentificationManagementComment.Write', N'ثبت و ویرایش نظرات مدیریت', N'IdentificationManagementComment.Read', 1, N'Write'),
    (N'IdentificationManagementComment.Delete', N'حذف نظرات مدیریت', N'IdentificationManagementComment.Read', 2, N'Delete'),
    (N'Venture.Read', N'ریسک‌های سازمانی', NULL, 15, N'Read'),
    (N'Venture.Write', N'ثبت و ویرایش ریسک‌های سازمانی', N'Venture.Read', 1, N'Write'),
    (N'Venture.Delete', N'حذف ریسک‌های سازمانی', N'Venture.Read', 2, N'Delete'),
    (N'VentureAnalysis.Read', N'تحلیل ریسک سازمانی', NULL, 16, N'Read'),
    (N'VentureAnalysis.Write', N'ثبت و ویرایش تحلیل ریسک سازمانی', N'VentureAnalysis.Read', 1, N'Write'),
    (N'VentureAnalysis.Delete', N'حذف تحلیل ریسک سازمانی', N'VentureAnalysis.Read', 2, N'Delete'),
    (N'VentureAgent.Read', N'عوامل ریسک', NULL, 17, N'Read'),
    (N'VentureAgent.Write', N'ثبت و ویرایش عوامل ریسک', N'VentureAgent.Read', 1, N'Write'),
    (N'VentureAgent.Delete', N'حذف عوامل ریسک', N'VentureAgent.Read', 2, N'Delete'),
    (N'VenturePositiveFactor.Read', N'عوامل مثبت', NULL, 18, N'Read'),
    (N'VenturePositiveFactor.Write', N'ثبت و ویرایش عوامل مثبت', N'VenturePositiveFactor.Read', 1, N'Write'),
    (N'VenturePositiveFactor.Delete', N'حذف عوامل مثبت', N'VenturePositiveFactor.Read', 2, N'Delete'),
    (N'VentureResponse.Read', N'پاسخ به ریسک', NULL, 19, N'Read'),
    (N'VentureResponse.Write', N'ثبت و ویرایش پاسخ به ریسک', N'VentureResponse.Read', 1, N'Write'),
    (N'VentureResponse.Delete', N'حذف پاسخ به ریسک', N'VentureResponse.Read', 2, N'Delete'),
    (N'VentureControl.Read', N'اقدامات سازمانی', NULL, 20, N'Read'),
    (N'VentureControl.Write', N'ثبت و ویرایش اقدامات سازمانی', N'VentureControl.Read', 1, N'Write'),
    (N'VentureControl.Delete', N'حذف اقدامات سازمانی', N'VentureControl.Read', 2, N'Delete'),
    (N'VentureMerge.Read', N'ادغام ریسک‌ها', NULL, 21, N'Read'),
    (N'VentureMerge.Write', N'ثبت و ویرایش ادغام ریسک‌ها', N'VentureMerge.Read', 1, N'Write'),
    (N'VentureMerge.Delete', N'حذف ادغام ریسک‌ها', N'VentureMerge.Read', 2, N'Delete'),
    (N'VentureRelation.Read', N'روابط ریسک', NULL, 22, N'Read'),
    (N'VentureRelation.Write', N'ثبت و ویرایش روابط ریسک', N'VentureRelation.Read', 1, N'Write'),
    (N'VentureRelation.Delete', N'حذف روابط ریسک', N'VentureRelation.Read', 2, N'Delete'),
    (N'VentureResponsibility.Read', N'مسئولیت سمت', NULL, 23, N'Read'),
    (N'VentureResponsibility.Write', N'ثبت مسئولیت', N'VentureResponsibility.Read', 1, N'Write'),
    (N'VentureResponsibility.Delete', N'حذف مسئولیت سمت', N'VentureResponsibility.Read', 2, N'Delete'),
    (N'VentureResponsibleUnit.Read', N'واحدهای مسئول', NULL, 24, N'Read'),
    (N'VentureResponsibleUnit.Write', N'ثبت و ویرایش واحدهای مسئول', N'VentureResponsibleUnit.Read', 1, N'Write'),
    (N'VentureResponsibleUnit.Delete', N'حذف واحدهای مسئول', N'VentureResponsibleUnit.Read', 2, N'Delete'),
    (N'VenturePeriod.Read', N'دوره‌های ارزیابی', NULL, 25, N'Read'),
    (N'VenturePeriod.Write', N'ثبت و ویرایش دوره‌های ارزیابی', N'VenturePeriod.Read', 1, N'Write'),
    (N'VenturePeriod.Delete', N'حذف دوره‌های ارزیابی', N'VenturePeriod.Read', 2, N'Delete'),
    (N'RiskStrategy.Read', N'راهبردهای ریسک', NULL, 26, N'Read'),
    (N'RiskStrategy.Write', N'ثبت و ویرایش راهبردهای ریسک', N'RiskStrategy.Read', 1, N'Write'),
    (N'RiskStrategy.Delete', N'حذف راهبردهای ریسک', N'RiskStrategy.Read', 2, N'Delete'),
    (N'StrategyImpactItem.Read', N'معیارهای اثرگذاری', NULL, 27, N'Read'),
    (N'StrategyImpactItem.Write', N'ثبت و ویرایش معیارهای اثرگذاری', N'StrategyImpactItem.Read', 1, N'Write'),
    (N'StrategyImpactItem.Delete', N'حذف معیارهای اثرگذاری', N'StrategyImpactItem.Read', 2, N'Delete'),
    (N'VentureStrategyImpact.Read', N'اثر راهبرد بر ریسک', NULL, 28, N'Read'),
    (N'VentureStrategyImpact.Write', N'ثبت و ویرایش اثر راهبرد بر ریسک', N'VentureStrategyImpact.Read', 1, N'Write'),
    (N'VentureStrategyImpact.Delete', N'حذف اثر راهبرد بر ریسک', N'VentureStrategyImpact.Read', 2, N'Delete'),
    (N'VentureProbability.Read', N'احتمال ریسک سازمانی', NULL, 29, N'Read'),
    (N'VentureProbability.Write', N'ثبت و ویرایش احتمال ریسک سازمانی', N'VentureProbability.Read', 1, N'Write'),
    (N'VentureProbability.Delete', N'حذف احتمال ریسک سازمانی', N'VentureProbability.Read', 2, N'Delete'),
    (N'Impact.Read', N'اثرگذاری', NULL, 30, N'Read'),
    (N'Impact.Write', N'ثبت و ویرایش اثرگذاری', N'Impact.Read', 1, N'Write'),
    (N'Impact.Delete', N'حذف اثرگذاری', N'Impact.Read', 2, N'Delete'),
    (N'ImpactScope.Read', N'دامنه اثر', NULL, 31, N'Read'),
    (N'ImpactScope.Write', N'ثبت و ویرایش دامنه اثر', N'ImpactScope.Read', 1, N'Write'),
    (N'ImpactScope.Delete', N'حذف دامنه اثر', N'ImpactScope.Read', 2, N'Delete'),
    (N'Urgency.Read', N'فوریت', NULL, 32, N'Read'),
    (N'Urgency.Write', N'ثبت و ویرایش فوریت', N'Urgency.Read', 1, N'Write'),
    (N'Urgency.Delete', N'حذف فوریت', N'Urgency.Read', 2, N'Delete'),
    (N'Duration.Read', N'مدت اثر', NULL, 33, N'Read'),
    (N'Duration.Write', N'ثبت و ویرایش مدت اثر', N'Duration.Read', 1, N'Write'),
    (N'Duration.Delete', N'حذف مدت اثر', N'Duration.Read', 2, N'Delete'),
    (N'Intensity.Read', N'شدت', NULL, 34, N'Read'),
    (N'Intensity.Write', N'ثبت و ویرایش شدت', N'Intensity.Read', 1, N'Write'),
    (N'Intensity.Delete', N'حذف شدت', N'Intensity.Read', 2, N'Delete'),
    (N'Compatibility.Read', N'سازگاری', NULL, 35, N'Read'),
    (N'Compatibility.Write', N'ثبت و ویرایش سازگاری', N'Compatibility.Read', 1, N'Write'),
    (N'Compatibility.Delete', N'حذف سازگاری', N'Compatibility.Read', 2, N'Delete'),
    (N'Complexity.Read', N'پیچیدگی', NULL, 36, N'Read'),
    (N'Complexity.Write', N'ثبت و ویرایش پیچیدگی', N'Complexity.Read', 1, N'Write'),
    (N'Complexity.Delete', N'حذف پیچیدگی', N'Complexity.Read', 2, N'Delete'),
    (N'DominoEffect.Read', N'اثر دومینویی', NULL, 37, N'Read'),
    (N'DominoEffect.Write', N'ثبت و ویرایش اثر دومینویی', N'DominoEffect.Read', 1, N'Write'),
    (N'DominoEffect.Delete', N'حذف اثر دومینویی', N'DominoEffect.Read', 2, N'Delete'),
    (N'VentureColumn.Read', N'ستون‌های ارزیابی', NULL, 38, N'Read'),
    (N'VentureColumn.Write', N'ثبت و ویرایش ستون‌های ارزیابی', N'VentureColumn.Read', 1, N'Write'),
    (N'VentureColumn.Delete', N'حذف ستون‌های ارزیابی', N'VentureColumn.Read', 2, N'Delete'),
    (N'VentureControlStatus.Read', N'وضعیت اقدام', NULL, 39, N'Read'),
    (N'VentureControlStatus.Write', N'ثبت و ویرایش وضعیت اقدام', N'VentureControlStatus.Read', 1, N'Write'),
    (N'VentureControlStatus.Delete', N'حذف وضعیت اقدام', N'VentureControlStatus.Read', 2, N'Delete'),
    (N'VentureControlType.Read', N'نوع اقدام', NULL, 40, N'Read'),
    (N'VentureControlType.Write', N'ثبت و ویرایش نوع اقدام', N'VentureControlType.Read', 1, N'Write'),
    (N'VentureControlType.Delete', N'حذف نوع اقدام', N'VentureControlType.Read', 2, N'Delete'),
    (N'JobHazard.Read', N'مخاطرات شغلی', NULL, 41, N'Read'),
    (N'JobHazard.Write', N'ثبت و ویرایش مخاطرات شغلی', N'JobHazard.Read', 1, N'Write'),
    (N'JobHazard.Delete', N'حذف مخاطرات شغلی', N'JobHazard.Read', 2, N'Delete'),
    (N'JobHazardAnalysis.Read', N'تحلیل مخاطرات شغلی', NULL, 42, N'Read'),
    (N'JobHazardAnalysis.Write', N'ثبت و ویرایش تحلیل مخاطرات شغلی', N'JobHazardAnalysis.Read', 1, N'Write'),
    (N'JobHazardAnalysis.Delete', N'حذف تحلیل مخاطرات شغلی', N'JobHazardAnalysis.Read', 2, N'Delete'),
    (N'JobHazardFactor.Read', N'عوامل خطر شغلی', NULL, 43, N'Read'),
    (N'JobHazardFactor.Write', N'ثبت و ویرایش عوامل خطر شغلی', N'JobHazardFactor.Read', 1, N'Write'),
    (N'JobHazardFactor.Delete', N'حذف عوامل خطر شغلی', N'JobHazardFactor.Read', 2, N'Delete'),
    (N'JobHazardPeriod.Read', N'دوره‌های ایمنی', NULL, 44, N'Read'),
    (N'JobHazardPeriod.Write', N'ثبت و ویرایش دوره‌های ایمنی', N'JobHazardPeriod.Read', 1, N'Write'),
    (N'JobHazardPeriod.Delete', N'حذف دوره‌های ایمنی', N'JobHazardPeriod.Read', 2, N'Delete'),
    (N'HazardType.Read', N'انواع خطر', NULL, 45, N'Read'),
    (N'HazardType.Write', N'ثبت و ویرایش انواع خطر', N'HazardType.Read', 1, N'Write'),
    (N'HazardType.Delete', N'حذف انواع خطر', N'HazardType.Read', 2, N'Delete'),
    (N'EnvironmentalAssessment.Read', N'ارزیابی زیست‌محیطی', NULL, 46, N'Read'),
    (N'EnvironmentalAssessment.Write', N'ثبت و ویرایش ارزیابی زیست‌محیطی', N'EnvironmentalAssessment.Read', 1, N'Write'),
    (N'EnvironmentalAssessment.Delete', N'حذف ارزیابی زیست‌محیطی', N'EnvironmentalAssessment.Read', 2, N'Delete'),
    (N'EnvironmentalAssessmentDetail.Read', N'جزئیات ارزیابی محیط زیست', NULL, 47, N'Read'),
    (N'EnvironmentalAssessmentDetail.Write', N'ثبت و ویرایش جزئیات ارزیابی محیط زیست', N'EnvironmentalAssessmentDetail.Read', 1, N'Write'),
    (N'EnvironmentalAssessmentDetail.Delete', N'حذف جزئیات ارزیابی محیط زیست', N'EnvironmentalAssessmentDetail.Read', 2, N'Delete'),
    (N'EnvironmentalMeasurement.Read', N'اندازه‌گیری‌ها', NULL, 48, N'Read'),
    (N'EnvironmentalMeasurement.Write', N'ثبت و ویرایش اندازه‌گیری‌ها', N'EnvironmentalMeasurement.Read', 1, N'Write'),
    (N'EnvironmentalMeasurement.Delete', N'حذف اندازه‌گیری‌ها', N'EnvironmentalMeasurement.Read', 2, N'Delete'),
    (N'EnvironmentalParameter.Read', N'پارامترهای ارزیابی', NULL, 49, N'Read'),
    (N'EnvironmentalParameter.Write', N'ثبت و ویرایش پارامترهای ارزیابی', N'EnvironmentalParameter.Read', 1, N'Write'),
    (N'EnvironmentalParameter.Delete', N'حذف پارامترهای ارزیابی', N'EnvironmentalParameter.Read', 2, N'Delete'),
    (N'EnvironmentalActivity.Read', N'فعالیت‌های زیست‌محیطی', NULL, 50, N'Read'),
    (N'EnvironmentalActivity.Write', N'ثبت و ویرایش فعالیت‌های زیست‌محیطی', N'EnvironmentalActivity.Read', 1, N'Write'),
    (N'EnvironmentalActivity.Delete', N'حذف فعالیت‌های زیست‌محیطی', N'EnvironmentalActivity.Read', 2, N'Delete'),
    (N'EnvironmentalAspect.Read', N'جنبه‌های زیست‌محیطی', NULL, 51, N'Read'),
    (N'EnvironmentalAspect.Write', N'ثبت و ویرایش جنبه‌های زیست‌محیطی', N'EnvironmentalAspect.Read', 1, N'Write'),
    (N'EnvironmentalAspect.Delete', N'حذف جنبه‌های زیست‌محیطی', N'EnvironmentalAspect.Read', 2, N'Delete'),
    (N'EnvironmentalAspectDefault.Read', N'مقادیر پیش‌فرض جنبه‌ها', NULL, 52, N'Read'),
    (N'EnvironmentalAspectDefault.Write', N'ثبت و ویرایش مقادیر پیش‌فرض جنبه‌ها', N'EnvironmentalAspectDefault.Read', 1, N'Write'),
    (N'EnvironmentalAspectDefault.Delete', N'حذف مقادیر پیش‌فرض جنبه‌ها', N'EnvironmentalAspectDefault.Read', 2, N'Delete'),
    (N'EnvironmentalEffect.Read', N'پیامدهای زیست‌محیطی', NULL, 53, N'Read'),
    (N'EnvironmentalEffect.Write', N'ثبت و ویرایش پیامدهای زیست‌محیطی', N'EnvironmentalEffect.Read', 1, N'Write'),
    (N'EnvironmentalEffect.Delete', N'حذف پیامدهای زیست‌محیطی', N'EnvironmentalEffect.Read', 2, N'Delete'),
    (N'EnvironmentalEffectLink.Read', N'ارتباط پیامدها', NULL, 54, N'Read'),
    (N'EnvironmentalEffectLink.Write', N'ثبت و ویرایش ارتباط پیامدها', N'EnvironmentalEffectLink.Read', 1, N'Write'),
    (N'EnvironmentalEffectLink.Delete', N'حذف ارتباط پیامدها', N'EnvironmentalEffectLink.Read', 2, N'Delete'),
    (N'EnvironmentalTemplateUnit.Read', N'الگوی واحدها', NULL, 55, N'Read'),
    (N'EnvironmentalTemplateUnit.Write', N'ثبت و ویرایش الگوی واحدها', N'EnvironmentalTemplateUnit.Read', 1, N'Write'),
    (N'EnvironmentalTemplateUnit.Delete', N'حذف الگوی واحدها', N'EnvironmentalTemplateUnit.Read', 2, N'Delete'),
    (N'EnvironmentalTemplateActivity.Read', N'الگوی فعالیت‌ها', NULL, 56, N'Read'),
    (N'EnvironmentalTemplateActivity.Write', N'ثبت و ویرایش الگوی فعالیت‌ها', N'EnvironmentalTemplateActivity.Read', 1, N'Write'),
    (N'EnvironmentalTemplateActivity.Delete', N'حذف الگوی فعالیت‌ها', N'EnvironmentalTemplateActivity.Read', 2, N'Delete'),
    (N'EnvironmentalTemplateAspect.Read', N'الگوی جنبه‌ها', NULL, 57, N'Read'),
    (N'EnvironmentalTemplateAspect.Write', N'ثبت و ویرایش الگوی جنبه‌ها', N'EnvironmentalTemplateAspect.Read', 1, N'Write'),
    (N'EnvironmentalTemplateAspect.Delete', N'حذف الگوی جنبه‌ها', N'EnvironmentalTemplateAspect.Read', 2, N'Delete'),
    (N'RiskType.Read', N'انواع ریسک', NULL, 58, N'Read'),
    (N'RiskType.Write', N'ثبت و ویرایش انواع ریسک', N'RiskType.Read', 1, N'Write'),
    (N'RiskType.Delete', N'حذف انواع ریسک', N'RiskType.Read', 2, N'Delete'),
    (N'Probability.Read', N'احتمال', NULL, 59, N'Read'),
    (N'Probability.Write', N'ثبت و ویرایش احتمال', N'Probability.Read', 1, N'Write'),
    (N'Probability.Delete', N'حذف احتمال', N'Probability.Read', 2, N'Delete'),
    (N'Consequence.Read', N'پیامد', NULL, 60, N'Read'),
    (N'Consequence.Write', N'ثبت و ویرایش پیامد', N'Consequence.Read', 1, N'Write'),
    (N'Consequence.Delete', N'حذف پیامد', N'Consequence.Read', 2, N'Delete'),
    (N'RiskSeverity.Read', N'شدت ریسک', NULL, 61, N'Read'),
    (N'RiskSeverity.Write', N'ثبت و ویرایش شدت ریسک', N'RiskSeverity.Read', 1, N'Write'),
    (N'RiskSeverity.Delete', N'حذف شدت ریسک', N'RiskSeverity.Read', 2, N'Delete'),
    (N'Approach.Read', N'رویکردها', NULL, 62, N'Read'),
    (N'Approach.Write', N'ثبت و ویرایش رویکردها', N'Approach.Read', 1, N'Write'),
    (N'Approach.Delete', N'حذف رویکردها', N'Approach.Read', 2, N'Delete'),
    (N'InternalRiskType.Read', N'انواع ریسک داخلی', NULL, 63, N'Read'),
    (N'InternalRiskType.Write', N'ثبت و ویرایش انواع ریسک داخلی', N'InternalRiskType.Read', 1, N'Write'),
    (N'InternalRiskType.Delete', N'حذف انواع ریسک داخلی', N'InternalRiskType.Read', 2, N'Delete'),
    (N'RiskAssessmentForm.Read', N'تعریف فرم ارزیابی', NULL, 64, N'Read'),
    (N'RiskAssessmentForm.Write', N'ثبت و ویرایش تعریف فرم ارزیابی', N'RiskAssessmentForm.Read', 1, N'Write'),
    (N'RiskAssessmentForm.Delete', N'حذف تعریف فرم ارزیابی', N'RiskAssessmentForm.Read', 2, N'Delete'),
    (N'FormDefinition.Read', N'تعریف فرم‌ها', NULL, 65, N'Read'),
    (N'FormDefinition.Write', N'ثبت و ویرایش تعریف فرم‌ها', N'FormDefinition.Read', 1, N'Write'),
    (N'FormDefinition.Delete', N'حذف تعریف فرم‌ها', N'FormDefinition.Read', 2, N'Delete'),
    (N'RiskFormPermission.Read', N'دسترسی فرم‌ها', NULL, 66, N'Read'),
    (N'RiskFormPermission.Write', N'ثبت و ویرایش دسترسی فرم‌ها', N'RiskFormPermission.Read', 1, N'Write'),
    (N'RiskFormPermission.Delete', N'حذف دسترسی فرم‌ها', N'RiskFormPermission.Read', 2, N'Delete'),
    (N'ProcessStep.Read', N'مراحل فرایند', NULL, 67, N'Read'),
    (N'ProcessStep.Write', N'ثبت و ویرایش مراحل فرایند', N'ProcessStep.Read', 1, N'Write'),
    (N'ProcessStep.Delete', N'حذف مراحل فرایند', N'ProcessStep.Read', 2, N'Delete'),
    (N'ProcessPeriod.Read', N'دوره‌های فرایند', NULL, 68, N'Read'),
    (N'ProcessPeriod.Write', N'ثبت و ویرایش دوره‌های فرایند', N'ProcessPeriod.Read', 1, N'Write'),
    (N'ProcessPeriod.Delete', N'حذف دوره‌های فرایند', N'ProcessPeriod.Read', 2, N'Delete'),
    (N'ImportLayout.Read', N'ساختارهای ورود اطلاعات', NULL, 69, N'Read'),
    (N'ImportLayout.Write', N'ثبت و ویرایش ساختارهای ورود اطلاعات', N'ImportLayout.Read', 1, N'Write'),
    (N'ImportLayout.Delete', N'حذف ساختارهای ورود اطلاعات', N'ImportLayout.Read', 2, N'Delete'),
    (N'ImportField.Read', N'ستون‌های ورودی', NULL, 70, N'Read'),
    (N'ImportField.Write', N'ثبت و ویرایش ستون‌های ورودی', N'ImportField.Read', 1, N'Write'),
    (N'ImportField.Delete', N'حذف ستون‌های ورودی', N'ImportField.Read', 2, N'Delete'),
    (N'RiskConversion.Read', N'تبدیل ریسک', NULL, 71, N'Read'),
    (N'RiskConversion.Write', N'ثبت و ویرایش تبدیل ریسک', N'RiskConversion.Read', 1, N'Write'),
    (N'RiskConversion.Delete', N'حذف تبدیل ریسک', N'RiskConversion.Read', 2, N'Delete');

DECLARE @G TABLE (Code nvarchar(50) PRIMARY KEY, [Name] nvarchar(200), [Guid] uniqueidentifier UNIQUE, GroupId int);
INSERT INTO @G (Code,[Name],[Guid]) VALUES
    (N'Reader', N'مدیریت ریسک ۲۳ - مشاهده', N'c66d46c1-4dae-537a-bce7-257a0438a3dc'),
    (N'Editor', N'مدیریت ریسک ۲۳ - ثبت و ویرایش', N'9889df5d-9fad-5b85-bf1d-e3d7d78c7db2'),
    (N'Manager', N'مدیریت ریسک ۲۳ - مدیریت عملیات و حذف', N'fe8225c7-77a2-555c-b0b3-026306630132'),
    (N'Supervisor', N'مدیریت ریسک ۲۳ - تأیید مسئول واحد', N'38f3a800-8b33-5d90-b5bd-d1a74295eb0f'),
    (N'Liaison', N'مدیریت ریسک ۲۳ - رابط ریسک', N'4728c564-186c-5809-a455-c311073faa15'),
    (N'Secretary', N'مدیریت ریسک ۲۳ - دبیر ریسک', N'31eb1a58-bb07-5a4c-bfa7-12158cb32bce'),
    (N'Committee', N'مدیریت ریسک ۲۳ - کمیته ریسک', N'2e305b32-ef95-58ba-83ee-2d5bbe1503f3'),
    (N'Review', N'مدیریت ریسک ۲۳ - خاتمه و بازبینی', N'd9f64450-8452-5ce5-8132-1bdffd37cbb5'),
    (N'Environment', N'مدیریت ریسک ۲۳ - کارشناس محیط زیست', N'384b98c3-0ff7-5034-98b0-25fa50155cd2'),
    (N'Safety', N'مدیریت ریسک ۲۳ - کارشناس ایمنی', N'595e5409-21ac-5457-bd43-532a35cc2418'),
    (N'StartAsLiaison', N'مدیریت ریسک ۲۳ - شروع گردش از رابط', N'b0e19d08-8758-5c42-bfb0-84cf6d0bd8ca'),
    (N'StartAsSecretary', N'مدیریت ریسک ۲۳ - شروع گردش از دبیر', N'fc03e235-e50a-5012-8f00-6396d96a8f16');

IF @GroupCode IS NOT NULL AND NOT EXISTS (SELECT 1 FROM @G WHERE Code=@GroupCode)
    THROW 51002, N'کد گروه معتبر نیست.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.Systems WITH (UPDLOCK,HOLDLOCK)
                   WHERE Id=@SystemId AND ClientId=@ExpectedClientId AND IsActive=1)
    BEGIN
        SELECT Id,Title,ClientId,IsActive FROM dbo.Systems WHERE Id=@SystemId;
        THROW 51003, N'سیستم ۲۳ فعال نیست یا شناسه کلاینت آن با تنظیمات ریسک مطابقت ندارد.', 1;
    END;
    IF @PositionId IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM dbo.Positions WITH (UPDLOCK,HOLDLOCK)
        WHERE Id=@PositionId AND IsActive=1 AND IsRemoved=0 AND IsLocked=0)
        THROW 51004, N'سمت معتبر و فعال پیدا نشد.', 1;

    -- شناسه در کل جدول یکتا است. قفل تا پایان تراکنش برای جلوگیری از تخصیص هم‌زمان حفظ می‌شود.
    DECLARE @LastPermissionId bigint;
    SELECT @LastPermissionId=ISNULL(MAX(Id),0) FROM dbo.Permissions WITH (TABLOCKX,HOLDLOCK);

    -- مجوزها در سرویس کاربران به صورت رشته‌ای بازگردانده می‌شوند.
    IF EXISTS (SELECT 1 FROM dbo.Permissions p WITH (UPDLOCK,HOLDLOCK)
               JOIN @P s ON s.Title=p.Title WHERE p.SystemId<>@SystemId)
    BEGIN
        SELECT p.Title,p.SystemId FROM dbo.Permissions p JOIN @P s ON s.Title=p.Title WHERE p.SystemId<>@SystemId;
        THROW 51005, N'کلید مشترک با سامانه دیگر وجود دارد. برای جلوگیری از تداخل مجوزها ثبت متوقف شد.', 1;
    END;
    IF EXISTS (SELECT 1 FROM dbo.Permissions p JOIN @P s ON s.Title=p.Title
               WHERE p.SystemId=@SystemId GROUP BY p.Title HAVING COUNT(*)>1)
        THROW 51006, N'کلید تکراری در مجوزهای سیستم ۲۳ وجود دارد.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Permissions p JOIN @P s ON s.Title=p.Title
               WHERE p.SystemId=@SystemId AND CONVERT(varbinary(max),p.Title)<>CONVERT(varbinary(max),s.Title))
        THROW 51007, N'حروف بزرگ یا کوچک کلید قبلی با کد برنامه متفاوت است.', 1;

    INSERT INTO dbo.Permissions (Id,[Guid],SystemId,Title,[Name],ParentId,[Sort],IsPage,ClassificationLevelId)
    SELECT @LastPermissionId + ROW_NUMBER() OVER (ORDER BY s.[Sort],s.Title),
           NEWID(),@SystemId,s.Title,s.[Name],NULL,s.[Sort],1,NULL FROM @P s
    WHERE s.ParentTitle IS NULL AND NOT EXISTS (
        SELECT 1 FROM dbo.Permissions p WHERE p.SystemId=@SystemId AND p.Title=s.Title);
    DECLARE @NewPermissions int=@@ROWCOUNT;

    INSERT INTO dbo.Permissions (Id,[Guid],SystemId,Title,[Name],ParentId,[Sort],IsPage,ClassificationLevelId)
    SELECT @LastPermissionId + @NewPermissions + ROW_NUMBER() OVER (ORDER BY parent.Id,s.[Sort],s.Title),
           NEWID(),@SystemId,s.Title,s.[Name],parent.Id,s.[Sort],0,NULL FROM @P s
    JOIN dbo.Permissions parent ON parent.Title=s.ParentTitle AND parent.SystemId=@SystemId
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Permissions p WHERE p.SystemId=@SystemId AND p.Title=s.Title);
    SET @NewPermissions=@NewPermissions+@@ROWCOUNT;
    UPDATE s SET PermissionId=p.Id FROM @P s JOIN dbo.Permissions p ON p.Title=s.Title AND p.SystemId=@SystemId;
    IF (SELECT COUNT(DISTINCT PermissionId) FROM @P)<>219
        THROW 51008, N'تعداد مجوزهای ریسک کامل نیست.', 1;

    IF EXISTS (SELECT 1 FROM dbo.[Groups] g WITH (UPDLOCK,HOLDLOCK)
        JOIN @G s ON g.[Guid]=s.[Guid] OR g.[Name]=s.[Name]
        WHERE g.SystemId<>@SystemId OR g.[Guid]<>s.[Guid] OR g.[Name]<>s.[Name]
           OR g.IsRemoved=1 OR g.IsActive<>1 OR g.IsLocked<>0)
        THROW 51009, N'تداخل با گروه موجود یا غیرفعال. هیچ گروه قبلی تغییر نکرد.', 1;
    INSERT INTO dbo.[Groups] ([Guid],[Name],SystemId,IsActive,IsLocked,IsRemoved,Created,CreatedBy)
    SELECT s.[Guid],s.[Name],@SystemId,1,0,0,SYSDATETIME(),@CreatedBy FROM @G s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[Groups] g WHERE g.[Guid]=s.[Guid]);
    DECLARE @NewGroups int=@@ROWCOUNT;
    UPDATE s SET GroupId=g.Id FROM @G s JOIN dbo.[Groups] g ON s.[Guid]=g.[Guid] AND g.SystemId=@SystemId;
    IF (SELECT COUNT(DISTINCT GroupId) FROM @G)<>12
        THROW 51010, N'شناسه گروه‌ها معتبر نیست.', 1;

    DECLARE @Links TABLE (GroupId int, PermissionId int, PRIMARY KEY(GroupId,PermissionId));
    INSERT INTO @Links (GroupId,PermissionId)
    SELECT g.GroupId,p.PermissionId FROM @G g CROSS JOIN @P p
    WHERE (g.Code IN ('Reader','Editor','Manager') AND p.ActionCode='Read')
       OR (g.Code IN ('Editor','Manager') AND p.ActionCode='Write')
       OR (g.Code='Manager' AND p.ActionCode='Delete')
       OR (g.Code NOT IN ('Reader','Editor','Manager') AND
           (g.Code=p.ActionCode OR p.Title IN ('Workflow.Read','Workflow.Write')
            OR (g.Code IN ('Supervisor','Environment') AND p.Title='EnvironmentalAssessment.Read')
            OR (g.Code IN ('Supervisor','Safety') AND p.Title='JobHazard.Read')
            OR (g.Code NOT IN ('Safety','Environment') AND p.Title='Venture.Read')
            OR (g.Code IN ('StartAsLiaison','StartAsSecretary') AND p.Title='Venture.Write')
            OR (g.Code='StartAsLiaison' AND p.Title='Workflow.Liaison')
            OR (g.Code='StartAsSecretary' AND p.Title='Workflow.Secretary')));
    IF EXISTS (SELECT 1 FROM dbo.GroupPermissions gp WITH (UPDLOCK,HOLDLOCK)
        JOIN @G g ON g.GroupId=gp.GroupId WHERE NOT EXISTS (
        SELECT 1 FROM @Links l WHERE l.GroupId=gp.GroupId AND l.PermissionId=gp.PermissionId))
        THROW 51011, N'گروه مقصد مجوز اضافی دارد. ترکیب گروه را بررسی کنید.', 1;
    INSERT INTO dbo.GroupPermissions (GroupId,PermissionId)
    SELECT l.GroupId,l.PermissionId FROM @Links l WHERE NOT EXISTS (
        SELECT 1 FROM dbo.GroupPermissions gp WHERE gp.GroupId=l.GroupId AND gp.PermissionId=l.PermissionId);
    DECLARE @NewLinks int=@@ROWCOUNT;
    IF @PositionId IS NOT NULL
    BEGIN
        DECLARE @GroupId int=(SELECT GroupId FROM @G WHERE Code=@GroupCode);
        IF NOT EXISTS (SELECT 1 FROM dbo.PositionSystems WITH (UPDLOCK,HOLDLOCK)
                       WHERE PositionId=@PositionId AND SystemId=@SystemId)
            INSERT INTO dbo.PositionSystems (PositionId,SystemId) VALUES (@PositionId,@SystemId);
        IF NOT EXISTS (SELECT 1 FROM dbo.PositionGroups WITH (UPDLOCK,HOLDLOCK)
                       WHERE PositionId=@PositionId AND GroupId=@GroupId)
            INSERT INTO dbo.PositionGroups (PositionId,GroupId) VALUES (@PositionId,@GroupId);
        IF (SELECT COUNT(*) FROM @P p WHERE p.ActionCode IN ('StartAsLiaison','StartAsSecretary')
            AND (EXISTS (SELECT 1 FROM dbo.PositionPermissions pp WHERE pp.PositionId=@PositionId AND pp.PermissionId=p.PermissionId)
              OR EXISTS (SELECT 1 FROM dbo.PositionGroups pg JOIN dbo.GroupPermissions gp ON gp.GroupId=pg.GroupId
                         WHERE pg.PositionId=@PositionId AND gp.PermissionId=p.PermissionId)))>1
            THROW 51012, N'یک سمت نمی‌تواند هم‌زمان هر دو مجوز شروع گردش را داشته باشد.', 1;
    END;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT @SystemId AS SystemId,@NewPermissions AS NewPermissions,@NewGroups AS NewGroups,@NewLinks AS NewGroupPermissions,
       @PositionId AS PositionId,@GroupCode AS AssignedGroup;
SELECT g.Code AS GroupCode,g.GroupId,g.[Name],COUNT(*) AS PermissionCount
FROM @G g JOIN @Links l ON l.GroupId=g.GroupId GROUP BY g.Code,g.GroupId,g.[Name] ORDER BY g.GroupId;
SELECT p.Id AS PositionId,p.Code,p.Title,p.[Guid] AS PositionGuid
FROM dbo.Positions p WHERE p.IsActive=1 AND p.IsRemoved=0 AND p.IsLocked=0 AND (@PositionId IS NULL OR p.Id=@PositionId)
ORDER BY p.Title,p.Id;
-- کنترل دسترسی کلاینت در SSO؛ این بخش فقط گزارش می‌دهد.
SELECT r.Title AS RequiredScope,CASE WHEN EXISTS (
    SELECT 1 FROM dbo.SystemScopes ss JOIN dbo.Scopes s ON s.Id=ss.ScopeId
    WHERE ss.SystemId=@SystemId AND s.Title=r.Title AND s.IsActive=1) THEN 1 ELSE 0 END AS Assigned
FROM (VALUES (N'RiskApi'),(N'UserManagementApi'),(N'FileManagementApi')) r(Title);
GO
