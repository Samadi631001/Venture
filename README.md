# مدیریت ریسک | نسخهٔ سوم

در این نسخه سه بخش انواع ریسک، احتمال و پیامد با EF Core 10 و SQL Server به روش Code First پیاده شده‌اند. ساختار ۱۳ پروژه و رابط Angular نسخه دوم حفظ شده است. تبدیل باقی فرم‌های دلفی و تطبیق کامل پوسته و بسته‌های داخلی EPC هنوز انجام نشده است.

## ساختار دسترسی به داده

- مدل‌ها در Domain قرار دارند. در Infrastructure.Persistence دو Context فرمان و پرس‌وجو، پوشه‌های Mapping، Repository و Migrations مطابق تفکیک مدیریت جلسات قرار دارند. Query از LINQ و خواندن بدون رهگیری استفاده می‌کند. تغییرات را فقط Context فرمان ذخیره می‌کند.
- تنها Migration فعلی InitialRisk است. فایل Snapshot در کنار آن قرار دارد. بانک جدید به رویه، تابع، نما، تریگر اختصاصی یا اسکریپت SQL دستی نیاز ندارد. اسکریپت‌های نسخه‌های پیشین را اجرا نکنید.
- مجوز از سمت و تفویض تأییدشدهٔ UserManagement تعیین می‌شود. کاربر مالک رکورد نیست. PositionGuid در فیلتر داده و کنترل هم‌زمانی حضور دارد. Revision از بازنویسی نسخه قدیمی جلوگیری می‌کند. HasLegacyReferences مانع حذف رکورد دارای ارجاع در برش انتقالی است. هنگام تبدیل جداول وابسته باید روابط واقعی و کلید خارجی با رفتار محدودکننده جایگزین این علامت شوند.
- یکتایی در هر سمت برای نوع ریسک و پیامد بر اساس عنوان و برای احتمال بر اساس حرف اختصاری است. این دامنهٔ یکتایی فرض طراحی فعلی است. ادارهٔ نوع ریسک الزامی است. اعتبار داده‌ها و دسترسی‌ها در C# بررسی می‌شوند.

## اجرا

با .NET SDK 10 در ریشه بسته متغیر محیطی ConnectionStrings__Risk را برای یک بانک جدید و مجزای SQL Server تنظیم کنید. مقدار آن را در سورس ذخیره نکنید. این Migration برای بانک خالی است و ارتقای درجا از نسخهٔ دوم را انجام نمی‌دهد. اگر نسخهٔ دوم داده دارد، آن را حفظ کنید و روی همان بانک دستور update اجرا نکنید.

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

## اعتبارسنجی

بیلد API بدون خطا و هشدار انجام شد. ۵۹ بررسی شامل اعتبارسنجی فرمان، مجوز و تفویض آزمایشی، عملیات روی SQLite در حافظه، جداسازی سمت، یکتایی، نسخهٔ قدیمی، محدودیت حذف و ترجمهٔ پرس‌وجوی منبع قدیمی برای SQL Server موفق بود. مدل با آخرین Migration همخوان است. Angular همان سورس بیلدشده نسخهٔ دوم است. اجرای Migration روی SQL Server واقعی، انتقال عملی و اتصال SSO و UserManagement در محیط سازمان آزمون نشده‌اند.
