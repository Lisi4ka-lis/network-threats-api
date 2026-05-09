using Microsoft.EntityFrameworkCore;
using NetworkThreats.Data;
using NetworkThreats.Models;
using NetworkThreats.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ThreatsContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IThreatService, ThreatService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ============================================
// ИНИЦИАЛИЗАЦИЯ БАЗЫ ДАННЫХ
// ============================================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ThreatsContext>();
    
    // Применяем миграции
    db.Database.Migrate();
    
    // Заполняем базу данных, если она пустая
    if (!db.ThreatCategories.Any())
    {
        Console.WriteLine("Начало заполнения базы данных...");
        
        // 1. Добавляем категории
        var categories = new List<ThreatCategory>
        {
            new ThreatCategory { Name = "Вредоносное ПО", Description = "Вирусы, черви, трояны, ransomware и другие вредоносные программы" },
            new ThreatCategory { Name = "Кибермошенничество и кража данных", Description = "Фишинг, скимминг, перехват данных, кража учётных записей" },
            new ThreatCategory { Name = "Социальная инженерия", Description = "Манипуляции людьми для получения конфиденциальной информации" },
            new ThreatCategory { Name = "Коммуникационные и контентные риски", Description = "Спам, вредоносный контент, DDoS, перехват трафика" },
            new ThreatCategory { Name = "Технические атаки", Description = "Эксплойты, уязвимости, инъекции, подбор паролей" }
        };
        
        db.ThreatCategories.AddRange(categories);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {categories.Count} категорий");
        
        // Получаем ID добавленных категорий
        var malwareCat = db.ThreatCategories.First(c => c.Name == "Вредоносное ПО");
        var fraudCat = db.ThreatCategories.First(c => c.Name == "Кибермошенничество и кража данных");
        var socialCat = db.ThreatCategories.First(c => c.Name == "Социальная инженерия");
        var commCat = db.ThreatCategories.First(c => c.Name == "Коммуникационные и контентные риски");
        var techCat = db.ThreatCategories.First(c => c.Name == "Технические атаки");
        
        // 2. Добавляем угрозы
        var threats = new List<Threat>
        {
            // Вредоносное ПО
            new Threat { Name = "Ransomware", CategoryId = malwareCat.Id, ShortDescription = "Шифрует файлы и требует выкуп", AttackVector = "Фишинг, уязвимости RDP", Severity = "critical", FirstDetectedYear = 2013 },
            new Threat { Name = "Троян", CategoryId = malwareCat.Id, ShortDescription = "Маскируется под легальное ПО для кражи данных", AttackVector = "Заражённые сайты, вложения", Severity = "high", FirstDetectedYear = 1990 },
            new Threat { Name = "Кейлоггер", CategoryId = malwareCat.Id, ShortDescription = "Запись нажатий клавиш для кражи паролей", AttackVector = "Драйверы, вредоносные скрипты", Severity = "medium", FirstDetectedYear = 1998 },
            
            // Кибермошенничество и кража данных
            new Threat { Name = "Фишинг", CategoryId = fraudCat.Id, ShortDescription = "Поддельные письма/сайты для кражи данных", AttackVector = "Email, SMS, мессенджеры", Severity = "high", FirstDetectedYear = 1996 },
            new Threat { Name = "Скимминг", CategoryId = fraudCat.Id, ShortDescription = "Копирование данных с банковских карт", AttackVector = "Накладки на банкоматы", Severity = "critical", FirstDetectedYear = 2000 },
            new Threat { Name = "Man-in-the-Middle", CategoryId = fraudCat.Id, ShortDescription = "Перехват трафика между узлами", AttackVector = "Незащищённый WiFi, ARP-spoofing", Severity = "high", FirstDetectedYear = 1980 },
            
            // Социальная инженерия
            new Threat { Name = "Претекстинг", CategoryId = socialCat.Id, ShortDescription = "Создание вымышленного сценария для обмана", AttackVector = "Звонки, мессенджеры", Severity = "high", FirstDetectedYear = 2005 },
            new Threat { Name = "Кви про кво", CategoryId = socialCat.Id, ShortDescription = "Злоумышленник предлагает помощь", AttackVector = "Телефонные звонки, поддельная техподдержка", Severity = "medium", FirstDetectedYear = 2007 },
            new Threat { Name = "Бейтинг", CategoryId = socialCat.Id, ShortDescription = "Приманка (USB-накопитель с вредоносом)", AttackVector = "Физический доступ, подброшенные носители", Severity = "medium", FirstDetectedYear = 2006 },
            
            // Коммуникационные и контентные риски
            new Threat { Name = "DDoS-атака", CategoryId = commCat.Id, ShortDescription = "Перегрузка сервера трафиком", AttackVector = "Ботнеты, амплификационные атаки", Severity = "high", FirstDetectedYear = 1999 },
            new Threat { Name = "Спам", CategoryId = commCat.Id, ShortDescription = "Массовая рассылка нежелательных сообщений", AttackVector = "Email, SMS, мессенджеры", Severity = "low", FirstDetectedYear = 1990 },
            
            // Технические атаки
            new Threat { Name = "SQL-инъекция", CategoryId = techCat.Id, ShortDescription = "Внедрение вредоносного SQL-кода", AttackVector = "Формы ввода, URL параметры", Severity = "critical", FirstDetectedYear = 1998 },
            new Threat { Name = "Брутфорс", CategoryId = techCat.Id, ShortDescription = "Подбор паролей перебором", AttackVector = "SSH, RDP, веб-формы", Severity = "medium", FirstDetectedYear = 1995 },
            new Threat { Name = "XSS (Межсайтовый скриптинг)", CategoryId = techCat.Id, ShortDescription = "Внедрение вредоносных скриптов на веб-страницы", AttackVector = "Комментарии, формы, параметры URL", Severity = "high", FirstDetectedYear = 2000 },
            new Threat { Name = "Zero-day эксплойт", CategoryId = techCat.Id, ShortDescription = "Атака на неизвестную уязвимость", AttackVector = "Любые векторы", Severity = "critical", FirstDetectedYear = 2005 }
        };
        
        db.Threats.AddRange(threats);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {threats.Count} угроз");
        
        // 3. Добавляем методы смягчения
        var mitigations = new List<MitigationMethod>
        {
            new MitigationMethod { Name = "Антивирусная защита", Type = "preventive", ShortDescription = "Обнаружение и блокировка вредоносного ПО" },
            new MitigationMethod { Name = "Резервное копирование", Type = "recovery", ShortDescription = "Регулярное создание бэкапов для восстановления" },
            new MitigationMethod { Name = "Обучение пользователей", Type = "administrative", ShortDescription = "Повышение осведомлённости о киберугрозах" },
            new MitigationMethod { Name = "Многофакторная аутентификация", Type = "preventive", ShortDescription = "Дополнительный уровень защиты аккаунтов" },
            new MitigationMethod { Name = "Шифрование данных", Type = "preventive", ShortDescription = "Защита данных при хранении и передаче" },
            new MitigationMethod { Name = "Web Application Firewall (WAF)", Type = "preventive", ShortDescription = "Защита веб-приложений" },
            new MitigationMethod { Name = "Регулярное обновление ПО", Type = "preventive", ShortDescription = "Установка патчей безопасности" },
            new MitigationMethod { Name = "Сложные пароли", Type = "preventive", ShortDescription = "Политика надёжных паролей" },
            new MitigationMethod { Name = "Анти-DDoS защита", Type = "preventive", ShortDescription = "Фильтрация вредоносного трафика" }
        };
        
        db.MitigationMethods.AddRange(mitigations);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {mitigations.Count} методов смягчения");
        
        // Получаем ID методов смягчения
        var antivirus = db.MitigationMethods.First(m => m.Name == "Антивирусная защита");
        var backup = db.MitigationMethods.First(m => m.Name == "Резервное копирование");
        var training = db.MitigationMethods.First(m => m.Name == "Обучение пользователей");
        var mfa = db.MitigationMethods.First(m => m.Name == "Многофакторная аутентификация");
        var encryption = db.MitigationMethods.First(m => m.Name == "Шифрование данных");
        var waf = db.MitigationMethods.First(m => m.Name == "Web Application Firewall (WAF)");
        var updates = db.MitigationMethods.First(m => m.Name == "Регулярное обновление ПО");
        var passwords = db.MitigationMethods.First(m => m.Name == "Сложные пароли");
        var antiDdos = db.MitigationMethods.First(m => m.Name == "Анти-DDoS защита");
        
        // Получаем ID угроз
        var ransomware = db.Threats.First(t => t.Name == "Ransomware");
        var trojan = db.Threats.First(t => t.Name == "Троян");
        var keylogger = db.Threats.First(t => t.Name == "Кейлоггер");
        var phishing = db.Threats.First(t => t.Name == "Фишинг");
        var skimming = db.Threats.First(t => t.Name == "Скимминг");
        var mitm = db.Threats.First(t => t.Name == "Man-in-the-Middle");
        var pretexting = db.Threats.First(t => t.Name == "Претекстинг");
        var quidProQuo = db.Threats.First(t => t.Name == "Кви про кво");
        var baiting = db.Threats.First(t => t.Name == "Бейтинг");
        var ddos = db.Threats.First(t => t.Name == "DDoS-атака");
        var spam = db.Threats.First(t => t.Name == "Спам");
        var sql = db.Threats.First(t => t.Name == "SQL-инъекция");
        var bruteforce = db.Threats.First(t => t.Name == "Брутфорс");
        var xss = db.Threats.First(t => t.Name == "XSS (Межсайтовый скриптинг)");
        var zeroDay = db.Threats.First(t => t.Name == "Zero-day эксплойт");
        
        // 4. Добавляем связи угроз с методами смягчения
        var threatMitigations = new List<ThreatMitigation>
        {
            // Ransomware
            new ThreatMitigation { ThreatId = ransomware.Id, MitigationId = antivirus.Id, Effectiveness = "high", Notes = "Обнаружение до шифрования" },
            new ThreatMitigation { ThreatId = ransomware.Id, MitigationId = backup.Id, Effectiveness = "critical", Notes = "Единственный способ восстановления" },
            
            // Троян и Кейлоггер
            new ThreatMitigation { ThreatId = trojan.Id, MitigationId = antivirus.Id, Effectiveness = "high", Notes = "Регулярное обновление баз" },
            new ThreatMitigation { ThreatId = keylogger.Id, MitigationId = antivirus.Id, Effectiveness = "medium", Notes = "Требует поведенческого анализа" },
            
            // Фишинг
            new ThreatMitigation { ThreatId = phishing.Id, MitigationId = training.Id, Effectiveness = "high", Notes = "Ключевая защита" },
            new ThreatMitigation { ThreatId = phishing.Id, MitigationId = mfa.Id, Effectiveness = "critical", Notes = "Кража пароля бесполезна" },
            
            // Скимминг и MitM
            new ThreatMitigation { ThreatId = skimming.Id, MitigationId = encryption.Id, Effectiveness = "critical", Notes = "Бессмысленность скимминга" },
            new ThreatMitigation { ThreatId = mitm.Id, MitigationId = encryption.Id, Effectiveness = "high", Notes = "TLS/SSL" },
            new ThreatMitigation { ThreatId = mitm.Id, MitigationId = mfa.Id, Effectiveness = "high", Notes = "Защита от перехвата" },
            
            // Социальная инженерия
            new ThreatMitigation { ThreatId = pretexting.Id, MitigationId = training.Id, Effectiveness = "high", Notes = "Критически важно" },
            new ThreatMitigation { ThreatId = quidProQuo.Id, MitigationId = training.Id, Effectiveness = "high", Notes = "Обучение распознаванию" },
            new ThreatMitigation { ThreatId = baiting.Id, MitigationId = training.Id, Effectiveness = "high", Notes = "Меры предосторожности" },
            
            // DDoS и Спам
            new ThreatMitigation { ThreatId = ddos.Id, MitigationId = antiDdos.Id, Effectiveness = "high", Notes = "Промышленные решения" },
            new ThreatMitigation { ThreatId = spam.Id, MitigationId = updates.Id, Effectiveness = "medium", Notes = "Антиспам-фильтры" },
            
            // Технические атаки
            new ThreatMitigation { ThreatId = sql.Id, MitigationId = waf.Id, Effectiveness = "high", Notes = "Экранирование ввода" },
            new ThreatMitigation { ThreatId = sql.Id, MitigationId = updates.Id, Effectiveness = "high", Notes = "Исправление уязвимостей" },
            new ThreatMitigation { ThreatId = bruteforce.Id, MitigationId = passwords.Id, Effectiveness = "critical", Notes = "Базовая защита" },
            new ThreatMitigation { ThreatId = bruteforce.Id, MitigationId = mfa.Id, Effectiveness = "critical", Notes = "Защита от подбора" },
            new ThreatMitigation { ThreatId = xss.Id, MitigationId = waf.Id, Effectiveness = "high", Notes = "Фильтрация скриптов" },
            new ThreatMitigation { ThreatId = zeroDay.Id, MitigationId = updates.Id, Effectiveness = "critical", Notes = "Своевременные обновления" }
        };
        
        db.ThreatMitigations.AddRange(threatMitigations);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {threatMitigations.Count} связей угроз с методами смягчения");
        
        // 5. Добавляем примеры атак
        var attackExamples = new List<AttackExample>
        {
            new AttackExample { Name = "WannaCry (2017)", ThreatId = ransomware.Id, Year = 2017, ImpactEstimate = "$4 млрд ущерба, 200 000+ устройств", UrlReference = "https://en.wikipedia.org/wiki/WannaCry_ransomware_attack" },
            new AttackExample { Name = "Emotet троян", ThreatId = trojan.Id, Year = 2018, ImpactEstimate = "Заражение сотен тысяч систем", UrlReference = "https://en.wikipedia.org/wiki/Emotet" },
            new AttackExample { Name = "Target утечка (2013)", ThreatId = skimming.Id, Year = 2013, ImpactEstimate = "40 млн карт, $18.5 млн штрафа", UrlReference = "https://en.wikipedia.org/wiki/Target_Corporation_data_breach" },
            new AttackExample { Name = "Dyn DDoS (2016)", ThreatId = ddos.Id, Year = 2016, ImpactEstimate = "Отключение Twitter, Netflix, Reddit", UrlReference = "https://en.wikipedia.org/wiki/2016_Dyn_cyberattack" },
            new AttackExample { Name = "Sony Pictures (2014)", ThreatId = pretexting.Id, Year = 2014, ImpactEstimate = "Утечка 100 ТБ данных", UrlReference = "https://en.wikipedia.org/wiki/Sony_Pictures_hack" },
            new AttackExample { Name = "SQL injection на TalkTalk (2015)", ThreatId = sql.Id, Year = 2015, ImpactEstimate = "Утечка данных 157 000 клиентов", UrlReference = "https://en.wikipedia.org/wiki/TalkTalk_data_breach" }
        };
        
        db.AttackExamples.AddRange(attackExamples);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {attackExamples.Count} примеров атак");
        
        // 6. Добавляем шаги смягчения
        var mitigationSteps = new List<MitigationStep>
        {
            // Антивирусная защита
            new MitigationStep { MitigationId = antivirus.Id, StepOrder = 1, Action = "Установить лицензионный антивирус на все устройства", ApplicableOs = "Windows, macOS, Linux", CommandExample = "apt install clamav" },
            new MitigationStep { MitigationId = antivirus.Id, StepOrder = 2, Action = "Настроить автоматическое обновление баз", ApplicableOs = "All", CommandExample = "freshclam" },
            
            // Резервное копирование
            new MitigationStep { MitigationId = backup.Id, StepOrder = 1, Action = "Определить критически важные данные для бэкапа", ApplicableOs = "All", CommandExample = "rsync -av /data /backup" },
            new MitigationStep { MitigationId = backup.Id, StepOrder = 2, Action = "Хранить бэкапы в изолированном месте", ApplicableOs = "All", CommandExample = "Оффлайн-носитель или облако" },
            
            // MFA
            new MitigationStep { MitigationId = mfa.Id, StepOrder = 1, Action = "Включить 2FA для всех сервисов", ApplicableOs = "All", CommandExample = "Google Authenticator" },
            new MitigationStep { MitigationId = mfa.Id, StepOrder = 2, Action = "Использовать TOTP или аппаратные ключи", ApplicableOs = "All", CommandExample = "YubiKey" },
            
            // Шифрование
            new MitigationStep { MitigationId = encryption.Id, StepOrder = 1, Action = "Включить BitLocker/LUKS для дисков", ApplicableOs = "Windows, Linux", CommandExample = "cryptsetup luksFormat" },
            new MitigationStep { MitigationId = encryption.Id, StepOrder = 2, Action = "Настроить TLS для всех сетевых соединений", ApplicableOs = "All", CommandExample = "Certbot для HTTPS" },
            
            // WAF
            new MitigationStep { MitigationId = waf.Id, StepOrder = 1, Action = "Установить ModSecurity", ApplicableOs = "Linux", CommandExample = "apt install libapache2-mod-security" },
            new MitigationStep { MitigationId = waf.Id, StepOrder = 2, Action = "Включить основные правила защиты", ApplicableOs = "Linux", CommandExample = "a2enmod security2" },
            
            // Обновления
            new MitigationStep { MitigationId = updates.Id, StepOrder = 1, Action = "Настроить автоматические обновления ОС", ApplicableOs = "Linux", CommandExample = "unattended-upgrades" },
            new MitigationStep { MitigationId = updates.Id, StepOrder = 2, Action = "Регулярно проверять обновления приложений", ApplicableOs = "All", CommandExample = "apt update && apt upgrade" },
            
            // Пароли
            new MitigationStep { MitigationId = passwords.Id, StepOrder = 1, Action = "Минимальная длина пароля 12 символов", ApplicableOs = "All", CommandExample = "passwd -n 12 user" },
            new MitigationStep { MitigationId = passwords.Id, StepOrder = 2, Action = "Использовать менеджеры паролей", ApplicableOs = "All", CommandExample = "Bitwarden, Keepass" },
            
            // Anti-DDoS
            new MitigationStep { MitigationId = antiDdos.Id, StepOrder = 1, Action = "Подключить Cloudflare или аналоги", ApplicableOs = "Linux", CommandExample = "Настройка DNS" },
            new MitigationStep { MitigationId = antiDdos.Id, StepOrder = 2, Action = "Настроить лимиты запросов в nginx", ApplicableOs = "Linux", CommandExample = "limit_req_zone $binary_remote_addr zone=one:10m rate=1r/s" }
        };
        
        db.MitigationSteps.AddRange(mitigationSteps);
        db.SaveChanges();
        Console.WriteLine($"- Добавлено {mitigationSteps.Count} шагов смягчения");
        
        Console.WriteLine("=== ЗАПОЛНЕНИЕ БАЗЫ ДАННЫХ УСПЕШНО ЗАВЕРШЕНО ===");
    }
    else
    {
        Console.WriteLine("База данных уже содержит данные, пропускаем инициализацию.");
        Console.WriteLine($"- Категорий: {db.ThreatCategories.Count()}");
        Console.WriteLine($"- Угроз: {db.Threats.Count()}");
        Console.WriteLine($"- Примеров атак: {db.AttackExamples.Count()}");
    }
}

// ============================================
// API ENDPOINTS
// ============================================

// ----- ОСНОВНЫЕ ЭНДПОИНТЫ ВАШЕГО API -----

// GET /api/threats - список всех угроз
app.MapGet("/api/threats", async (IThreatService service, IConfiguration config) =>
{
    var appName = config["AppSettings:AppName"];
    var version = config["AppSettings:Version"];
    var maxItems = int.Parse(config["AppSettings:MaxItems"]!);
    var items = await service.GetAllThreatsAsync(maxItems);
    
    return Results.Ok(new ThreatResponse(appName!, version!, items.Count(), items));
});

// GET /api/categories - список категорий
app.MapGet("/api/categories", async (IThreatService service) =>
{
    return Results.Ok(await service.GetCategoriesAsync());
});

// POST /api/categories - создание новой категории
app.MapPost("/api/categories", async (ThreatCategory category, IThreatService service) =>
{
    var created = await service.CreateCategoryAsync(category);
    return Results.Created($"/api/categories/{created.Id}", created);
});

// POST /api/threats - создание новой угрозы
app.MapPost("/api/threats", async (Threat threat, IThreatService service) =>
{
    var created = await service.CreateThreatAsync(threat);
    return Results.Created($"/api/threats/{created.Id}", created);
});

// GET /api/attacks - список примеров атак
app.MapGet("/api/attacks", async (IThreatService service) =>
{
    return Results.Ok(await service.GetAttackExamplesAsync());
});

// GET /api/mitigations - список методов смягчения
app.MapGet("/api/mitigations", async (IThreatService service) =>
{
    return Results.Ok(await service.GetMitigationsAsync());
});

// ============================================
// ЭНДПОИНТЫ ДЛЯ ЗАДАНИЯ ПЗ4 (контейнеризация)
// ============================================

// GET /api/products - список всех угроз (алиас /api/threats для задания)
app.MapGet("/api/products", async (IThreatService service, IConfiguration config) =>
{
    var maxItems = int.Parse(config["AppSettings:MaxItems"]!);
    var threats = await service.GetAllThreatsAsync(maxItems);
    
    return Results.Ok(new 
    { 
        timestamp = DateTime.UtcNow,
        status = "success",
        count = threats.Count(),
        items = threats 
    });
});

// GET /api/products/{id} - детальная информация об угрозе по ID
app.MapGet("/api/products/{id}", async (int id, ThreatsContext db) =>
{
    var threat = await db.Threats
        .Include(t => t.Category)
        .FirstOrDefaultAsync(t => t.Id == id);
    
    if (threat == null)
    {
        return Results.NotFound(new 
        { 
            status = "error", 
            message = $"Угроза с ID {id} не найдена",
            timestamp = DateTime.UtcNow
        });
    }
    
    // Получаем методы смягчения для этой угрозы
    var mitigations = await db.ThreatMitigations
        .Where(tm => tm.ThreatId == id)
        .Include(tm => tm.MitigationMethod)
        .Select(tm => new 
        { 
            name = tm.MitigationMethod.Name,
            type = tm.MitigationMethod.Type,
            effectiveness = tm.Effectiveness,
            notes = tm.Notes
        })
        .ToListAsync();
    
    // Получаем примеры атак для этой угрозы
    var attackExamples = await db.AttackExamples
        .Where(a => a.ThreatId == id)
        .Select(a => new 
        { 
            a.Name,
            a.Year,
            a.ImpactEstimate,
            a.UrlReference
        })
        .ToListAsync();
    
    return Results.Ok(new
    {
        status = "success",
        timestamp = DateTime.UtcNow,
        data = new
        {
            threat.Id,
            threat.Name,
            category = threat.Category.Name,
            categoryDescription = threat.Category.Description,
            threat.ShortDescription,
            threat.Severity,
            threat.AttackVector,
            threat.FirstDetectedYear,
            mitigationMethods = mitigations,
            attackExamples = attackExamples,
            recommendations = new[]
            {
                "Регулярно обновляйте программное обеспечение",
                "Используйте многофакторную аутентификацию",
                "Проводите обучение сотрудников по кибербезопасности",
                "Внедрите систему резервного копирования"
            }
        }
    });
});

// GET /api/config - конфигурация приложения
app.MapGet("/api/config", (IConfiguration config, IWebHostEnvironment env) =>
{
    return Results.Ok(new
    {
        status = "success",
        timestamp = DateTime.UtcNow,
        data = new
        {
            appName = config["AppSettings:AppName"],
            version = config["AppSettings:Version"],
            environment = env.EnvironmentName,
            maxItems = int.Parse(config["AppSettings:MaxItems"]!),
            apiVersion = "1.0",
            supportedEndpoints = new[]
            {
                "/api/products",
                "/api/products/{id}",
                "/api/config",
                "/api/threats",
                "/api/categories",
                "/api/attacks",
                "/api/mitigations",
                "/swagger"
            },
            database = new
            {
                provider = "SQLite",
                connectionString = config.GetConnectionString("DefaultConnection")?.Replace("threats.db", "***")
            }
        }
    });
});

app.Run();