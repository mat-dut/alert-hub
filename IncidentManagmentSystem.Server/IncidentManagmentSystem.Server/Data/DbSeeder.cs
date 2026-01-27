using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        // Zastosuj migracje
        await context.Database.MigrateAsync();

        await SeedUsersAsync(userManager, logger);
        await SeedIncidentsAsync(context, logger);
        await SeedIncidentUpdatesAsync(context, logger);
        await SeedNotificationsAsync(context, logger);
    }

    private static async Task SeedUsersAsync(UserManager<User> userManager, ILogger logger)
    {
        var users = new List<(User User, string Password)>
        {
            (new User
            {
                UserName = "admin@alerthub.local",
                Email = "admin@alerthub.local",
                FirstName = "Adam",
                LastName = "Kowalski",
                Role = UserRole.Administrator,
                Department = "IT",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-90),
                EmailConfirmed = true
            }, "Admin123!"),

            (new User
            {
                UserName = "operator1@alerthub.local",
                Email = "operator1@alerthub.local",
                FirstName = "Maria",
                LastName = "Nowak",
                Role = UserRole.Operator,
                Department = "IT",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-60),
                EmailConfirmed = true
            }, "Operator123!"),

            (new User
            {
                UserName = "operator2@alerthub.local",
                Email = "operator2@alerthub.local",
                FirstName = "Piotr",
                LastName = "Wiśniewski",
                Role = UserRole.Operator,
                Department = "IT",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-45),
                EmailConfirmed = true
            }, "Operator123!"),

            (new User
            {
                UserName = "jan.zielinski@alerthub.local",
                Email = "jan.zielinski@alerthub.local",
                FirstName = "Jan",
                LastName = "Zieliński",
                Role = UserRole.User,
                Department = "HR",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                EmailConfirmed = true
            }, "User123!"),

            (new User
            {
                UserName = "anna.wojcik@alerthub.local",
                Email = "anna.wojcik@alerthub.local",
                FirstName = "Anna",
                LastName = "Wójcik",
                Role = UserRole.User,
                Department = "Finanse",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                EmailConfirmed = true
            }, "User123!"),

            (new User
            {
                UserName = "tomasz.lewandowski@alerthub.local",
                Email = "tomasz.lewandowski@alerthub.local",
                FirstName = "Tomasz",
                LastName = "Lewandowski",
                Role = UserRole.User,
                Department = "Sprzedaż",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                EmailConfirmed = true
            }, "User123!"),

            (new User
            {
                UserName = "katarzyna.kaminska@alerthub.local",
                Email = "katarzyna.kaminska@alerthub.local",
                FirstName = "Katarzyna",
                LastName = "Kamińska",
                Role = UserRole.User,
                Department = "BOK",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                EmailConfirmed = true
            }, "User123!")
        };

        foreach (var (user, password) in users)
        {
            var existingUser = await userManager.FindByEmailAsync(user.Email!);
            if (existingUser == null)
            {
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    logger.LogInformation("Utworzono użytkownika: {Email}", user.Email);
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    logger.LogError("Błąd tworzenia użytkownika {Email}: {Errors}", user.Email, errors);
                }
            }
        }

        logger.LogInformation("===========================================");
        logger.LogInformation("DANE LOGOWANIA TESTOWYCH UŻYTKOWNIKÓW:");
        logger.LogInformation("Admin: admin@alerthub.local / Admin123!");
        logger.LogInformation("Operator: operator1@alerthub.local / Operator123!");
        logger.LogInformation("Użytkownik: jan.zielinski@alerthub.local / User123!");
        logger.LogInformation("===========================================");
    }

    private static async Task SeedIncidentsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Incidents.AnyAsync())
        {
            return;
        }

        var users = await context.Users.ToListAsync();
        var admin = users.First(u => u.Role == UserRole.Administrator);
        var operators = users.Where(u => u.Role == UserRole.Operator).ToList();
        var regularUsers = users.Where(u => u.Role == UserRole.User).ToList();

        var incidents = new List<Incident>
        {
            // Incydent krytyczny - w trakcie
            new Incident
            {
                Title = "Wykrycie ransomware na serwerze plików",
                Description = "Oprogramowanie antywirusowe wykryło aktywność ransomware na serwerze FILE-SRV-01. Część plików została zaszyfrowana. Wymagana natychmiastowa reakcja zespołu IT.",
                Category = Category.Malware,
                Priority = Priority.Critical,
                ImpactLevel = ImpactLevel.Critical,
                Status = IncidentStatus.InProgress,
                AffectedSystems = "FILE-SRV-01, Backup-NAS",
                ReportedById = regularUsers[0].Id,
                AssignedToId = operators[0].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-4),
                UpdatedAt = DateTime.UtcNow.AddHours(-1)
            },

            // Phishing - nowy
            new Incident
            {
                Title = "Kampania phishingowa wymierzona w pracowników",
                Description = "Wielu pracowników otrzymało podejrzane e-maile z fałszywym formularzem logowania Microsoft 365. Przynajmniej 3 osoby kliknęły w link.",
                Category = Category.PhishingAttempt,
                Priority = Priority.High,
                ImpactLevel = ImpactLevel.Severe,
                Status = IncidentStatus.New,
                AffectedSystems = "Exchange Online, Azure AD",
                ReportedById = regularUsers[1].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-2),
                UpdatedAt = DateTime.UtcNow.AddHours(-2)
            },

            // Problem z VPN - rozwiązany
            new Incident
            {
                Title = "Awaria koncentratora VPN",
                Description = "Pracownicy zdalni nie mogą połączyć się z siecią firmową przez VPN. Błąd połączenia pojawia się przy próbie uwierzytelnienia.",
                Category = Category.Availability,
                Priority = Priority.High,
                ImpactLevel = ImpactLevel.Severe,
                Status = IncidentStatus.Resolved,
                AffectedSystems = "VPN-Gateway-01, VPN-Gateway-02",
                ReportedById = regularUsers[2].Id,
                AssignedToId = operators[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                ResolvedAt = DateTime.UtcNow.AddDays(-1)
            },

            // Nieautoryzowany dostęp - zamknięty
            new Incident
            {
                Title = "Próba nieautoryzowanego dostępu do systemu HR",
                Description = "Wykryto wielokrotne próby logowania do systemu kadrowego z nieznanego adresu IP. Konto zostało tymczasowo zablokowane.",
                Category = Category.UnauthorizedAccess,
                Priority = Priority.High,
                ImpactLevel = ImpactLevel.Moderate,
                Status = IncidentStatus.Closed,
                AffectedSystems = "HR-System, Active Directory",
                ReportedById = regularUsers[0].Id,
                AssignedToId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
                ResolvedAt = DateTime.UtcNow.AddDays(-6),
                ClosedAt = DateTime.UtcNow.AddDays(-5)
            },

            // Problem wydajności - w trakcie
            new Incident
            {
                Title = "Spowolnienie systemu CRM",
                Description = "System CRM działa bardzo wolno od godziny 8:00. Czas odpowiedzi przekracza 10 sekund. Wpływa na pracę działu sprzedaży.",
                Category = Category.Performance,
                Priority = Priority.Medium,
                ImpactLevel = ImpactLevel.Moderate,
                Status = IncidentStatus.InProgress,
                AffectedSystems = "CRM-App-01, CRM-DB-01",
                ReportedById = regularUsers[2].Id,
                AssignedToId = operators[0].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-6),
                UpdatedAt = DateTime.UtcNow.AddHours(-3)
            },

            // Utrata danych - nowy
            new Incident
            {
                Title = "Brak danych w raporcie miesięcznym",
                Description = "W systemie finansowym brakuje danych transakcyjnych z ostatnich 3 dni. Dane nie pojawiają się w raportach ani w eksportach.",
                Category = Category.DataLoss,
                Priority = Priority.High,
                ImpactLevel = ImpactLevel.Severe,
                Status = IncidentStatus.New,
                AffectedSystems = "Finance-ERP, Data-Warehouse",
                ReportedById = regularUsers[1].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-1)
            },

            // Luka w oprogramowaniu - w trakcie
            new Incident
            {
                Title = "Krytyczna luka w Apache Log4j",
                Description = "Wykryto podatność CVE-2021-44228 w aplikacjach wykorzystujących Log4j. Wymagana pilna aktualizacja wszystkich systemów Java.",
                Category = Category.VulnerabilitySoftware,
                Priority = Priority.Critical,
                ImpactLevel = ImpactLevel.Critical,
                Status = IncidentStatus.InProgress,
                AffectedSystems = "App-Server-01, App-Server-02, Jenkins",
                ReportedById = admin.Id,
                AssignedToId = operators[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-5)
            },

            // Problem integralności danych - odrzucony
            new Incident
            {
                Title = "Nieprawidłowe sumy kontrolne w bazie",
                Description = "System zgłasza błędy sum kontrolnych dla niektórych rekordów. Po weryfikacji okazało się, że to fałszywy alarm - problem z konfiguracją monitoringu.",
                Category = Category.DataIntegrity,
                Priority = Priority.Medium,
                ImpactLevel = ImpactLevel.Minor,
                Status = IncidentStatus.Rejected,
                AffectedSystems = "DB-Monitor",
                ReportedById = regularUsers[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },

            // DDoS - rozwiązany
            new Incident
            {
                Title = "Atak DDoS na stronę internetową",
                Description = "Strona firmowa była niedostępna przez 2 godziny z powodu ataku DDoS. Ruch został przekierowany przez usługę anty-DDoS.",
                Category = Category.DDoS,
                Priority = Priority.Critical,
                ImpactLevel = ImpactLevel.Severe,
                Status = IncidentStatus.Resolved,
                AffectedSystems = "Web-Server-01, Load-Balancer, CDN",
                ReportedById = operators[0].Id,
                AssignedToId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-4),
                ResolvedAt = DateTime.UtcNow.AddDays(-4)
            },

            // Inny - nowy (niski priorytet)
            new Incident
            {
                Title = "Prośba o przegląd uprawnień użytkowników",
                Description = "Dział HR prosi o przegląd uprawnień wszystkich użytkowników w systemach firmowych w związku z audytem rocznym.",
                Category = Category.Other,
                Priority = Priority.Low,
                ImpactLevel = ImpactLevel.None,
                Status = IncidentStatus.New,
                AffectedSystems = "Active Directory, All Systems",
                ReportedById = regularUsers[0].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-8),
                UpdatedAt = DateTime.UtcNow.AddHours(-8)
            }
        };

        context.Incidents.AddRange(incidents);
        await context.SaveChangesAsync();
        logger.LogInformation("Dodano {Count} przykładowych incydentów", incidents.Count);
    }

    private static async Task SeedIncidentUpdatesAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.IncidentUpdates.AnyAsync())
        {
            return;
        }

        var incidents = await context.Incidents.ToListAsync();
        var users = await context.Users.ToListAsync();
        var operators = users.Where(u => u.Role == UserRole.Operator).ToList();
        var admin = users.First(u => u.Role == UserRole.Administrator);

        var updates = new List<IncidentUpdate>();

        // Aktualizacje dla incydentu ransomware (pierwszy)
        var ransomwareIncident = incidents.FirstOrDefault(i => i.Title.Contains("ransomware"));
        if (ransomwareIncident != null)
        {
            updates.Add(new IncidentUpdate
            {
                IncidentId = ransomwareIncident.Id,
                UserId = operators[0].Id,
                Message = "Rozpoczęto analizę incydentu. Izoluję zainfekowany serwer od sieci.",
                OldStatus = IncidentStatus.New,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            });
            updates.Add(new IncidentUpdate
            {
                IncidentId = ransomwareIncident.Id,
                UserId = operators[0].Id,
                Message = "Potwierdzono infekcję ransomware LockBit. Przywracam dane z backupu z wczoraj. Szacowane straty: pliki z ostatnich 24h.",
                OldStatus = IncidentStatus.InProgress,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            });
        }

        // Aktualizacje dla VPN (rozwiązany)
        var vpnIncident = incidents.FirstOrDefault(i => i.Title.Contains("VPN"));
        if (vpnIncident != null)
        {
            updates.Add(new IncidentUpdate
            {
                IncidentId = vpnIncident.Id,
                UserId = operators[1].Id,
                Message = "Zidentyfikowano problem - wygasły certyfikaty SSL na bramie VPN.",
                OldStatus = IncidentStatus.New,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddDays(-2).AddHours(2)
            });
            updates.Add(new IncidentUpdate
            {
                IncidentId = vpnIncident.Id,
                UserId = operators[1].Id,
                Message = "Odnowiono certyfikaty i zrestartowano usługę VPN. Połączenia działają prawidłowo.",
                OldStatus = IncidentStatus.InProgress,
                NewStatus = IncidentStatus.Resolved,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });
        }

        // Aktualizacje dla Log4j
        var log4jIncident = incidents.FirstOrDefault(i => i.Title.Contains("Log4j"));
        if (log4jIncident != null)
        {
            updates.Add(new IncidentUpdate
            {
                IncidentId = log4jIncident.Id,
                UserId = operators[1].Id,
                Message = "Zidentyfikowano 5 aplikacji podatnych na CVE-2021-44228. Rozpoczynam proces aktualizacji.",
                OldStatus = IncidentStatus.New,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddHours(-20)
            });
            updates.Add(new IncidentUpdate
            {
                IncidentId = log4jIncident.Id,
                UserId = operators[1].Id,
                Message = "Zaktualizowano 3 z 5 aplikacji. Pozostałe 2 wymagają testów przed wdrożeniem.",
                OldStatus = IncidentStatus.InProgress,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddHours(-5)
            });
        }

        // Aktualizacje dla CRM
        var crmIncident = incidents.FirstOrDefault(i => i.Title.Contains("CRM"));
        if (crmIncident != null)
        {
            updates.Add(new IncidentUpdate
            {
                IncidentId = crmIncident.Id,
                UserId = operators[0].Id,
                Message = "Zdiagnozowano problem - baza danych wymaga optymalizacji indeksów. Planuję prace na wieczór.",
                OldStatus = IncidentStatus.New,
                NewStatus = IncidentStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            });
        }

        if (updates.Any())
        {
            context.IncidentUpdates.AddRange(updates);
            await context.SaveChangesAsync();
            logger.LogInformation("Dodano {Count} aktualizacji incydentów", updates.Count);
        }
    }

    private static async Task SeedNotificationsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Notifications.AnyAsync())
        {
            return;
        }

        var users = await context.Users.ToListAsync();
        var incidents = await context.Incidents.ToListAsync();
        var operators = users.Where(u => u.Role == UserRole.Operator).ToList();
        var admin = users.First(u => u.Role == UserRole.Administrator);

        var notifications = new List<Notification>();

        // Powiadomienia dla operatorów o przypisanych incydentach
        var ransomwareIncident = incidents.FirstOrDefault(i => i.Title.Contains("ransomware"));
        if (ransomwareIncident != null)
        {
            notifications.Add(new Notification
            {
                UserId = operators[0].Id,
                Title = "Przypisano nowy incydent",
                Message = $"Przypisano Ci incydent: {ransomwareIncident.Title}",
                Type = NotificationType.TicketAssigned,
                IsRead = true,
                RelatedIncidentId = ransomwareIncident.Id,
                CreatedAt = DateTime.UtcNow.AddHours(-4)
            });
        }

        var log4jIncident = incidents.FirstOrDefault(i => i.Title.Contains("Log4j"));
        if (log4jIncident != null)
        {
            notifications.Add(new Notification
            {
                UserId = operators[1].Id,
                Title = "Przypisano nowy incydent",
                Message = $"Przypisano Ci incydent: {log4jIncident.Title}",
                Type = NotificationType.TicketAssigned,
                IsRead = true,
                RelatedIncidentId = log4jIncident.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });
        }

        // Powiadomienia o zmianie statusu dla zgłaszających
        var vpnIncident = incidents.FirstOrDefault(i => i.Title.Contains("VPN"));
        if (vpnIncident != null)
        {
            var reporter = users.FirstOrDefault(u => u.Id == vpnIncident.ReportedById);
            if (reporter != null)
            {
                notifications.Add(new Notification
                {
                    UserId = reporter.Id,
                    Title = "Zmiana statusu incydentu",
                    Message = $"Incydent '{vpnIncident.Title}' został rozwiązany",
                    Type = NotificationType.TicketStatusChanged,
                    IsRead = false,
                    RelatedIncidentId = vpnIncident.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                });
            }
        }

        // Nieprzeczytane powiadomienia
        var crmIncident = incidents.FirstOrDefault(i => i.Title.Contains("CRM"));
        if (crmIncident != null)
        {
            notifications.Add(new Notification
            {
                UserId = operators[0].Id,
                Title = "Przypisano nowy incydent",
                Message = $"Przypisano Ci incydent: {crmIncident.Title}",
                Type = NotificationType.TicketAssigned,
                IsRead = false,
                RelatedIncidentId = crmIncident.Id,
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            });
        }

        if (notifications.Any())
        {
            context.Notifications.AddRange(notifications);
            await context.SaveChangesAsync();
            logger.LogInformation("Dodano {Count} powiadomień", notifications.Count);
        }
    }
}
