# مدیریت ریسک | بازنویسی لایه‌های اطلاعات پایه

سه فرم انواع ریسک، احتمال و پیامد بر پایه الگوی Label در MeetingManagement پیاده‌سازی شده‌اند. پروژه شامل ۱۳ پروژهٔ دات‌نت، فرانت Angular و آزمون‌های جداگانه است. سایر فرم‌های دلفی، گردش کار و گزارش‌ها هنوز تبدیل نشده‌اند.

## تطبیق جداول SQL با Code First

[نام و شماره خط هر جدول در فایل اصلی](SchemaTables.csv) و [تطبیق ستون‌ها](SchemaColumns.csv) از CreateTableRisk.sql استخراج شدند. مبنای شمارش فقط ۹۹ دستور مستقل CREATE TABLE است. ۲۳ نما در این فهرست و Migration وجود ندارند.

| نوع | تعداد | مقصد |
|---|---:|---|
| انواع ریسک، احتمال و پیامد | ۳ | مدل‌های موجود |
| سایر جداول عملیاتی | ۷۶ | مدل‌های جدید با محدوده سمت |
| ساختارهای قدیمی کاربری، پشتیبان و کمکی | ۲۰ | اسکیمای archive |
| جمع جدول‌های مبدأ | ۹۹ | سه جدول قبلی و ۹۶ جدول جدید |

OperationLog و __EFMigrationsHistory به زیرساخت مقصد تعلق دارند و در عدد ۹۹ نیستند. نام دقیق جدول‌های SQL در نگاشت Fluent حفظ شده است. مثلاً RiskDtl به RiskDetail و RiskAnalize به RiskAnalysis نگاشت شده‌اند. برای هفت جدول فاقد کلید، کلید جدید اضافه شد. در temp از ArchiveRowId استفاده شد تا با id مبدأ تداخل نداشته باشد.

از ۶۳۳ ستون مبدأ، ۶۳۲ مورد نگاشت دارند. ستون Pass در SYSTEM21 عمداً حذف شده است. شناسه‌های پرسنلی قدیمی تنها برای سابقه‌اند و مرجع مجوز نیستند. داده‌های هویتی و تفویض از UserManagement دریافت می‌شوند. جداول archive در پرس‌وجوی معمول قابل مشاهده نیستند و نوشتن در آن‌ها از مسیر SaveChanges رد می‌شود.

Migration جدید CompleteRiskTables شامل ۱۰۵ رابطهٔ پیشنهادی با کنترل سمت و حذف محدود است. اسکریپت ورودی FK صریح نداشت. روابط بر اساس نام و نوع کلیدها استنباط شده‌اند و باید پیش از انتقال داده‌های واقعی با سوابق سازمان تطبیق داده شوند. ارجاع‌های چندمنظوره، فهرست‌های متنی و تاریخ‌های شمسی متنی بدون تبدیل حدسی نگهداری شده‌اند.

این مرحله ساختار بانک را پوشش می‌دهد. انتقال آفلاین داده‌ها، فرم و API هنوز فقط برای سه بخش اولیه اجرا می‌شوند. دستور import-legacy را برای انتقال کامل ۹۹ جدول به کار نبرید. Verification نگاشت هر دو Context، کلیدها، جداسازی سمت، منع ارتباط بین دو سمت و محافظت از آرشیو را با SQLite کنترل می‌کند. ساختار ایجادشده توسط EF برای SQL Server به‌صورت آفلاین بررسی شده است.

## مسیر اجرای یک درخواست

برای نمونه، ثبت نوع ریسک از RiskTypeComponent و RiskTypeService به مسیر POST /api/RiskType/Create می‌رسد. پس از بررسی سمت در فیلتر API و کنترل مجوز در PermissionGuardedProxy، کلاس RiskTypeCommandFacade فرمان CreateRiskTypeDto را از طریق IResponsiveCommandBusAsync به RiskTypeCommandHandler می‌فرستد. RiskTypeService در لایه Configuration تکراری بودن عنوان را بررسی می‌کند. مخزن از BaseRepository ارث می‌برد و ذخیره و تراکنش با تزئین‌کنندهٔ EPC انجام می‌شود. خروجی Result<Guid> است. پرس‌وجوهای GetList و GetForEdit و GetForCombo از IQueryBusAsync و Context خواندن استفاده می‌کنند.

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

با .NET SDK 10 در ریشه بسته متغیر محیطی ConnectionStrings__Risk را برای یک بانک جدید و مجزای SQL Server تنظیم کنید. مقدار آن را در سورس ذخیره نکنید. برای نصب جدید از بانک خالی استفاده کنید. ارتقا از نسخهٔ سوم را ابتدا روی کپی داده آزمایش کنید. تاریخ و ایجادکنندهٔ واقعی سوابق قبلی از دادهٔ موجود قابل بازیابی نیست. اگر نسخهٔ دوم داده دارد، آن را حفظ کنید و روی همان بانک دستور update اجرا نکنید.

```sh
dotnet tool restore
dotnet build Risk/RiskManagement.Presentation.Api
dotnet run --project Verification
dotnet ef migrations has-pending-model-changes --project Risk/RiskManagement.Infrastructure.Persistence --context RiskManagementCommandContext
dotnet ef database update --project Risk/RiskManagement.Infrastructure.Persistence --context RiskManagementCommandContext
```

پس از تغییر مدل، با همان project و context یک migrations add با نام توصیفی بسازید، تغییرات را بررسی و سپس update کنید. برنامه موقع راه‌اندازی بانک را خودکار تغییر نمی‌دهد.

## انتقال اختیاری از بانک دلفی

فقط در محیط آفلاین، ConnectionStrings__Legacy را برای یک نسخه ثابت قدیمی با دسترسی فقط خواندنی تنظیم کنید. منبع قدیمی صرفاً از طریق LINQ و نگاشت بدون کلید خوانده می‌شود. در مقصد هر سه جدول باید خالی باشند. فایل نمونه mapping.example.json را با نام mapping.json و شناسه‌های واقعی تأییدشده در UserManagement آماده کنید. شناسه‌های صفر نمونه عمداً نامعتبرند. هر نوع ریسک دقیقاً یک نگاشت سمت و اداره دارد. برای احتمال و پیامد هر جفت شناسه قدیمی و سمت یک نسخه مستقل می‌گیرد. فرمان آفلاین اعتبار سازمانی این GUIDها را آنلاین استعلام نمی‌کند.

```sh
dotnet run --project Risk/RiskManagement.Presentation.Api -- import-legacy /absolute/path/mapping.json
```

خواندن سوابق استفاده از RiskMain، RiskDtl، GradeRisk، RiskAnalize و RiskAnalizeLog انجام می‌شود. رکوردهای بدون نگاشت، ارجاع یتیم یا مقادیر تکراری باعث توقف انتقال می‌شوند. ثبت مقصد تراکنشی است. این فرمان برای انتقال از دیتابیس دلفی است و داده‌های ویرایش‌شدهٔ وب نسخهٔ دوم را منتقل نمی‌کند.

## راه‌اندازی وب

متغیرهای Auth__Authority، Auth__Audience، Auth__ClientId، Auth__Scope و UserManagementUrl را مطابق محیط سازمان تنظیم کنید. دو فایل Front/src/environments نیز باید تنظیم شوند. RiskManage و RiskApi مقادیر پیشنهادی‌اند. برای هر یک از RiskType، Probability و Consequence مجوزهای Read و Write و Delete با جداکننده نقطه تعریف شده‌اند. ورود OIDC با code و PKCE از ریشه سایت صورت می‌گیرد. آدرس بازگشت را در SSO ثبت کنید.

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

بیلد API، اجرای Verification روی SQLite با EPC و Autofac و ASP.NET TestServer، بررسی یکسان بودن مدل با Migration و تولید دستورهای Migration انجام شد. دریافت سه فهرست بدون توکن کد ۴۰۱ برگرداند. بیلد Angular با دو هشدار CommonJS برای toastr و sweetalert2 موفق شد. باز کردن و ارسال هر سه فرم در Chromium با پاسخ‌های آزمایشی بررسی شد. دادهٔ سازمانی، SSO، سرویس واقعی UserManagement و اجرای Migration روی SQL Server واقعی آزمایش نشده‌اند.

## تفاوت‌های باقیمانده با مرجع

الگوی فرم و لایه‌های اطلاعات پایه منتقل شده است. قالب کامل vendor و تصاویر ارجاع‌شده در index.html مرجع در آرشیو موجود نبودند. پوسته از CSS مرجع و Bootstrap RTL استفاده می‌کند. منو و سربرگ برای سه بخش موجود تنظیم شده‌اند. چرخهٔ کامل نشست، امکانات مدیر، اعلان‌ها، راهنما و همهٔ سرویس‌های سراسری مرجع منتقل نشده‌اند. منطق وابسته به دامنهٔ جلسات نیز وارد مدل ریسک نشده است. کد ورود و انتخاب سمت باید با پیکربندی سامانهٔ واقعی بررسی شود.
