# مدیریت ریسک

[گزارش مقایسه با مدیریت جلسات و تنظیمات استقرار](docs/meeting-alignment.md)

[راهنمای گردش سند، مجوزهای سمت و ارتقای بانک](docs/workflow.md)

برای ۷۱ مدل منتخب، مسیر خواندن از Controller، Query Facade و Query Handler تا EF Core پیاده شده است. برای ۷۰ مدل مسیر فرمان شامل قرارداد، Command Facade، Handler و Repository نیز وجود دارد. RiskAnalysisLog فقط هنگام ویرایش تحلیل در همان تراکنش ثبت می‌شود. دسترسی به سابقه از API فقط خواندنی است.

[فهرست مسیرها و مجوزها](ApiRoutes.csv) از ۴۲۸ مسیر Swagger و ویژگی‌های مجوز کنترلرها استخراج شده است. مجوزهای RiskManagement.Common/Security/Permissions.cs باید در UserManagement برای client و سمت‌های مجاز تعریف شوند. ثبت یا تغییر مجوز روی سرور سازمان انجام نشده است.

- RiskGrade/GetMatrix از روی احتمال، پیامد و شدت ریسک با LINQ ساخته می‌شود.
- Workflow/Create سمت فرستنده را از سرور می‌گیرد. فقط گیرنده می‌تواند با MarkRead و نسخهٔ صحیح، زمان دریافت را ثبت کند. اعلان به گروه سمت در SignalR فرستاده می‌شود. ارجاع به‌تنهایی دسترسی به پروندهٔ مبدأ نمی‌دهد.
- VentureResponsibility به سمت جاری وابسته است و فیلد قابل ویرایش دیگری ندارد.
- در محیط Development مستندات در /swagger و وضعیت سرویس در /service-status قرار دارند. نمونهٔ appsettings.json فاقد اسرار و نشانی‌های سازمانی است. تنظیمات الزامی را با متغیرهای محیطی بخش اجرا وارد کنید. AllowedOrigins برای فرانت با مبدأ جدا و Realtime__Sso__Url و Realtime__Sso__SharedSecret برای اتصال اختیاری به درگاه اعلان هستند. پیام‌های صرفاً سمت‌محور در هاب داخلی ارسال می‌شوند.

## رابط کاربری Angular

[پیش‌نمایش داشبورد با دادهٔ نمایشی](docs/dashboard.png)

منو و مسیرهای ۷۱ بخش بر اساس مجوز سمت فعال نمایش داده می‌شوند. داشبورد به پرونده‌ها، کارتابل و ماتریس ریسک متصل است. جست‌وجو و انتخاب رکورد، فرم ثبت و ویرایش و عملیات حذف مطابق قابلیت‌های کنترلر هر بخش ارائه می‌شوند. تاریخچهٔ تحلیل فقط خواندنی است. ارجاع و مسئولیت، ویرایش ندارند. فهرست سمت‌های گیرنده از RiskAccess/OrganizationPositions می‌آید و با سمت‌های قابل انتخاب کاربر متفاوت است.

برای بررسی انطباق نام کنترلرها، مسیرها و سرویس‌ها از داخل Risk/Front دستور `node --test tests/*.mjs` را اجرا کنید. این آزمون ساختاری است. برای آزمون عملی، نشانی‌های ورود و API در محیط Angular و مجوزهای UserManagement را تنظیم کنید. ابزار انتقال اولیه در Tools/DelphiTransfer قرار دارد.

## تغییر نام‌ها و ارتقا از نسخهٔ 22c159f

نام جدول از نام جمع DbSet در هر دو Context به دست می‌آید. برای نمونه RiskHdr به RiskHeaders و RiskDtl به RiskDetails تغییر کرده‌اند. کلید اصلی Id و ارجاع سطر جزئیات به سربرگ RiskHeaderId است. نام‌های مبدأ در سابقهٔ Migration، گزارش تطبیق و کد خواندن بانک دلفی باقی مانده‌اند.

- [نگاشت جدول‌ها](SchemaTables.csv) نام مبدأ، نام مقصد و کلاس را کنار هم نشان می‌دهد. ستون Source در [گزارش کاربرد](TableUsage.csv) نام دلفی است.
- پس از RiskDomainTables، مهاجرت StandardizeRiskNames جدول‌ها، ستون‌ها و ایندکس‌ها را تغییر نام می‌دهد. SQL Server برای تغییر نام از دستور سیستمی sp_rename تولیدشده توسط EF استفاده می‌کند. هیچ رویهٔ کاربردی برای عملیات ریسک ساخته نمی‌شود.
- AlignAggregateAuditing فیلدهای استاندارد EPC را اضافه می‌کند. در سوابق پیشین شناسهٔ ثبت‌کننده در صورت وجود حفظ می‌شود. در نبود اطلاعات، Guid.Empty و DateTime.MinValue نشانگر دادهٔ نامعلوم هستند. این مقادیر تاریخ و هویت واقعی نیستند.
- پیش از ارتقای عملیاتی، نسخهٔ پشتیبان بگیرید و ابتدا روی کپی بانک آزمایش کنید. اسکریپت رو‌به‌جلو از RiskDomainTables بررسی شده و فاقد DROP TABLE و DROP COLUMN است. بازگشت از مهاجرت ممیزی فیلدهای جدید را حذف می‌کند.
- نام قراردادها، مسیرها و مجوزها نیز تغییر کرده است. مثلاً مسیر GradeRisk/GetMatrix به RiskGrade/GetMatrix و مجوز GradeRisk.Read به RiskGrade.Read تبدیل شده است. برای تطبیق کلاینت‌ها و مجوزهای سازمان از [فهرست API](ApiRoutes.csv) استفاده کنید.

الگوی نام‌گذاری از MeetingManagementCommandContext و LabelMapping و الگوی ممیزی از Label گرفته شده است. سرویس دامنه کنار موجودیت در Agg/Service است و اعتبارسنجی ارجاع‌ها از طریق Repository انجام می‌شود. ترکیب PositionGuid و Id در رابطه‌ها مانع ارجاع بین دو سمت است. برای مجوز Facade از PermissionGuardedProxy و UserManagement استفاده می‌شود. SecurityInterceptor بستهٔ EPC برای مجوز به spGetPermission وابسته است و در پروژهٔ ریسک فعال نشده است.

## انتخاب جدول‌ها بر اساس کاربرد در دلفی

[گزارش کاربرد](TableUsage.csv) برای هر جدول اسکریپت، تصمیم و اولین شاهد شناسایی‌شده را نشان می‌دهد. [جدول‌های مقصد](SchemaTables.csv) و [نگاشت ستون‌ها](SchemaColumns.csv) مربوط به ۷۱ جدول منتخب هستند. برای ۶۲ جدول ارجاع SQL پیدا شد. برای ۶ جدول نام رویهٔ قدیمی و برای ۳ جدول Manager یا فیلد مرتبط شاهد غیرمستقیم است. این ۹ مورد به بررسی هنگام تبدیل فرم‌ها نیاز دارند. جست‌وجوی ایستا می‌تواند SQL پویا را از قلم بیندازد.

از ۲۸ جدول کنارگذاشته‌شده، ۱۰ مورد را به UserManagement و ۵ مورد را به ورود یا رابط مشترک نسبت دادیم. ۷ مورد موقت یا قدیمی بودند و برای ۶ مورد شاهد کافی پیدا نشد. این تصمیم‌ها داده‌ای را از بانک دلفی حذف نمی‌کنند.

SYSTEM20، SYSTEM21، Tbl_Personel و Tbl_Office در بانک ریسک ساخته نمی‌شوند. دسترسی با سمت فعال تأیید می‌شود. شناسهٔ کاربر ایجادکننده فقط برای ممیزی است. در Risk_U_RelationVenture.pas رابطهٔ مسئول و اداره به ریسک تعلق دارد و با شناسهٔ سمت و واحد نگهداری می‌شود. مطابق Frame_U_ControlMeasures.pas پیگیر اصلی یک واحد است.

در مدل فعلی ۷۱ جدول منتخب، دو جدول زیرساختی OperationLogs و __EFMigrationsHistory و ۱۰۲ کلید خارجی وجود دارد. روابط استنباط‌شده باید پیش از انتقال دادهٔ واقعی بررسی شوند. انتقال آفلاین فقط سه فرم اولیه را پوشش می‌دهد.

**هشدار ارتقا** اگر CompleteRiskTables نسخهٔ 21a538e اجرا شده است، روی همان بانک database update اجرا نکنید. این نسخه آن Migration را جایگزین کرده و ایجاد مجدد جدول‌های مشترک خطا می‌دهد. برای آزمایش از بانک جدید استفاده کنید. ارتقای بانک قبلی با حفظ داده به مهاجرت جداگانه نیاز دارد.

## مسیر اجرای یک درخواست

برای نمونه، ثبت نوع ریسک از RiskTypeComponent و RiskTypeService به مسیر POST /api/RiskType/Create می‌رسد. پس از بررسی سمت در فیلتر API و کنترل مجوز در PermissionGuardedProxy، کلاس RiskTypeCommandFacade فرمان CreateRiskTypeDto را از طریق IResponsiveCommandBusAsync به RiskTypeCommandHandler می‌فرستد. RiskTypeService در Domain/RiskTypeAgg/Service تکراری بودن عنوان را بررسی می‌کند. مخزن از BaseRepository ارث می‌برد و ذخیره و تراکنش با تزئین‌کنندهٔ EPC انجام می‌شود. خروجی Result<Guid> است. پرس‌وجوهای GetList و GetForEdit و GetForCombo از IQueryBusAsync و Context خواندن استفاده می‌کنند.

برای ویرایش از Edit و برای حذف از Delete/{guid}?revision=... استفاده می‌شود. شماره نسخه برای جلوگیری از بازنویسی و حذف تغییرات هم‌زمان نگه داشته شده است. CreatedBy و LastModifiedBy برای ثبت عامل عملیات هستند. مالکیت در PositionGuid باقی می‌ماند.

## آماده‌سازی EPC

پیش‌نیاز بک‌اند SDK دات‌نت ۱۰ و بسته‌های EPC نسخه ۱.۲.۷ است. اگر بسته‌ها در منبع داخلی NuGet موجود نیستند، آرشیو Packages.rar را بیرون از مخزن استخراج کنید و از ریشهٔ مخزن در PowerShell مسیر پوشه‌ای را بدهید که Epc.Core و هشت پروژه دیگر مستقیماً در آن قرار دارند.

```powershell
./Prepare-Epc.ps1 -Packages 'D:\Source\Packages'
```

اسکریپت بسته‌ها را در .feed می‌سازد. این مسیر در Git نادیده گرفته می‌شود و Directory.Build.props آن را به منابع بازیابی اضافه می‌کند. برای آزمون لینوکس، هر ۹ پروژه با dotnet pack و PackageVersion=1.2.7 ساخته شدند. خود اسکریپت PowerShell روی ویندوز اجرا نشده است. اگر مخزن خصوصی NuGet دارید، می‌توانید مستقیم از همان منبع استفاده کنید.

## ساختار دسترسی به داده

- مدل‌ها در Domain قرار دارند. در Infrastructure.Persistence دو Context فرمان و پرس‌وجو، پوشه‌های Mapping، Repository و Migrations مطابق تفکیک مدیریت جلسات قرار دارند. Query از LINQ و خواندن بدون رهگیری استفاده می‌کند. تغییرات را فقط Context فرمان ذخیره می‌کند.
- پس از InitialRisk، مهاجرت CatalogAggregates شناسه عمومی، ستون‌های ممیزی و ساختار OperationLog را اضافه می‌کند. برای مقداردهی یکتای ردیف‌های قبلی، Migration از پیش‌فرض داخلی NEWID() در SQL Server استفاده می‌کند. فایل Snapshot در کنار آن قرار دارد. بانک جدید به رویه، تابع، نما، تریگر اختصاصی یا اسکریپت SQL دستی نیاز ندارد. اسکریپت‌های نسخه‌های پیشین را اجرا نکنید.
- مجوز از سمت و تفویض تأییدشدهٔ UserManagement تعیین می‌شود. کاربر مالک رکورد نیست. PositionGuid در فیلتر داده و کنترل هم‌زمانی حضور دارد. Revision از بازنویسی نسخه قدیمی جلوگیری می‌کند. HasLegacyReferences مانع حذف رکورد دارای ارجاع در برش انتقالی است. هنگام تبدیل جداول وابسته باید روابط واقعی و کلید خارجی با رفتار محدودکننده جایگزین این علامت شوند.
- یکتایی در هر سمت برای نوع ریسک و پیامد بر اساس عنوان و برای احتمال بر اساس حرف اختصاری است. این دامنهٔ یکتایی فرض طراحی فعلی است. ادارهٔ نوع ریسک الزامی است. اعتبار داده‌ها و دسترسی‌ها در C# بررسی می‌شوند.

## اجرا

با .NET SDK 10 در ریشه بسته متغیر محیطی ConnectionStrings__Application را برای یک بانک جدید و مجزای SQL Server تنظیم کنید. مقدار آن را در سورس ذخیره نکنید. برای نصب جدید از بانک خالی استفاده کنید. ارتقا از نسخهٔ سوم را ابتدا روی کپی داده آزمایش کنید. تاریخ و ایجادکنندهٔ واقعی سوابق قبلی از دادهٔ موجود قابل بازیابی نیست. اگر نسخهٔ دوم داده دارد، آن را حفظ کنید و روی همان بانک دستور update اجرا نکنید.

```sh
dotnet tool restore
dotnet build Risk/RiskManagement.Presentation.Api
dotnet run --project Verification
dotnet ef migrations has-pending-model-changes --project Risk/RiskManagement.Infrastructure.Persistence --context RiskManagementCommandContext
dotnet ef database update --project Risk/RiskManagement.Infrastructure.Persistence --context RiskManagementCommandContext
```

پس از تغییر مدل، با همان project و context یک migrations add با نام توصیفی بسازید، تغییرات را بررسی و سپس update کنید. برنامه موقع راه‌اندازی بانک را خودکار تغییر نمی‌دهد.

## انتقال اطلاعات دلفی

برای انتقال اولیهٔ ۷۱ جدول به بانک خالی، [راهنمای انتقال، نگاشت سمت و اجرای آزمایشی](docs/delphi-transfer.md) و [اسکریپت PowerShell](Transfer-Delphi.ps1) را ببینید. ابزار کامل و فرمان قدیمی سه جدول را روی یک مقصد اجرا نکنید.

### فرمان قدیمی ویژهٔ سه جدول پایه

فقط در محیط آفلاین، ConnectionStrings__Legacy را برای یک نسخه ثابت قدیمی با دسترسی فقط خواندنی تنظیم کنید. منبع قدیمی صرفاً از طریق LINQ و نگاشت بدون کلید خوانده می‌شود. در مقصد هر سه جدول باید خالی باشند. فایل نمونه mapping.example.json را با نام mapping.json و شناسه‌های واقعی تأییدشده در UserManagement آماده کنید. شناسه‌های صفر نمونه عمداً نامعتبرند. هر نوع ریسک دقیقاً یک نگاشت سمت و اداره دارد. برای احتمال و پیامد هر جفت شناسه قدیمی و سمت یک نسخه مستقل می‌گیرد. فرمان آفلاین اعتبار سازمانی این GUIDها را آنلاین استعلام نمی‌کند.

```sh
dotnet run --project Risk/RiskManagement.Presentation.Api -- import-legacy /absolute/path/mapping.json
```

خواندن سوابق استفاده از RiskMain، RiskDtl، GradeRisk، RiskAnalize و RiskAnalizeLog انجام می‌شود. رکوردهای بدون نگاشت، ارجاع یتیم یا مقادیر تکراری باعث توقف انتقال می‌شوند. ثبت مقصد تراکنشی است. این فرمان برای انتقال از دیتابیس دلفی است و داده‌های ویرایش‌شدهٔ وب نسخهٔ دوم را منتقل نمی‌کند.

## راه‌اندازی وب

[راهنمای تنظیم احراز هویت و بررسی ۴۰۱](docs/authentication.md)

مقادیر IdentityAuthorities__0، AllowedOrigins__0، Auth__ClientId، Auth__Scope و UserManagementUrl را مطابق محیط سازمان تنظیم کنید. برای سامانه‌ای که منبع API اختصاصی و aud دارد، مقدار صحیح Auth__Audience را هم تنظیم کنید. دو فایل Front/src/environments نیز باید تنظیم شوند. RiskManage و RiskApi مقادیر پیشنهادی‌اند. برای هر یک از RiskType، Probability و Consequence مجوزهای Read و Write و Delete با جداکننده نقطه تعریف شده‌اند. ورود OIDC با code و PKCE از ریشه سایت صورت می‌گیرد. آدرس بازگشت را با مسیر `/#/challenge` در SSO ثبت کنید.

```sh
cd Risk/Front
npm ci
npm run build
cd ../..
mkdir -p Risk/RiskManagement.Presentation.Api/wwwroot
cp -R Risk/Front/dist/Front/browser/. Risk/RiskManagement.Presentation.Api/wwwroot/
dotnet run --project Risk/RiskManagement.Presentation.Api --urls https://localhost:7043
```

## نتیجه و محدودهٔ آزمون

آزمون RouteChecks عملیات ۶۸ کنترلر افزوده‌شده را با دو سمت، سرویس سازمانی شبیه‌سازی‌شده، کنترل تکرار، کارتابل و ماتریس بررسی می‌کند. بیلد API، اجرای Verification روی SQLite با EPC و Autofac و ASP.NET TestServer، بررسی یکسان بودن مدل با Migration و تولید دستورهای Migration انجام شد. آزمون‌های احراز هویت با توکن امضاشدهٔ آزمایشی، پاسخ‌های ۲۰۰، ۴۰۱ و ۴۰۳ دریافت سمت‌ها را بررسی می‌کنند. بیلد Angular با هشدار حجم اولیه و دو هشدار CommonJS برای toastr و sweetalert2 موفق شد. تغییر سمت و بارگذاری صفحات در Chromium با پاسخ‌های شبیه‌سازی‌شدهٔ UserManagement بررسی شد. دادهٔ سازمانی، SSO، سرویس واقعی UserManagement و اجرای Migration روی SQL Server واقعی آزمایش نشده‌اند.

## تفاوت‌های باقیمانده با مرجع

پوسته، سربرگ، منوی گروه‌بندی‌شده و فرم‌ها از الگوی مدیریت جلسات و Bootstrap RTL استفاده می‌کنند. بخشی از تصاویر و فایل‌های vendor در آرشیو مرجع موجود نبودند. محتوای داشبورد، ماتریس و کارتابل برای دامنهٔ ریسک طراحی شده‌اند. تطبیق تصویری کامل، ورود سازمانی، مجوزهای واقعی، اعلان زنده و برابری با تمام گزارش‌ها و گردش‌های دلفی نیاز به آزمون در محیط سازمان دارند.
