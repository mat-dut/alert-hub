INSERT INTO public."Incidents"
("Title", "Description", "Category","Priority",  "ImpactLevel", "AffectedSystems", "Status", "ReportedById", "CreatedAt", "UpdatedAt")
VALUES
-- IT
('Wykrycie malware na komputerze użytkownika',
 'Program antywirusowy zgłosił wykrycie złośliwego oprogramowania podczas skanowania systemu.',
 0, 2, 2, 'PC-IT-023', 0, 5, NOW(), NOW()),

('Problem z dostępem do VPN',
 'Brak możliwości połączenia z firmowym VPN od godziny 9:15.',
 6, 2, 3, 'VPN-Gateway-01', 0, 5, NOW(), NOW()),

-- HR
('Podejrzenie nieautoryzowanego dostępu do akt',
 'Zauważono próbę dostępu do akt pracowniczych przez konto bez odpowiednich uprawnień.',
 3, 2, 3, 'HR-System', 0, 2, NOW(), NOW()),

('Nieprawidłowe dane w systemie HR',
 'System kadrowy wyświetla nieaktualne dane osobowe części pracowników.',
 7, 1, 2, 'HR-System', 0, 2, NOW(), NOW()),

-- Sprzedaż
('CRM niedostępny dla zespołu sprzedaży',
 'System CRM nie odpowiada podczas próby logowania.',
 6, 2, 3, 'CRM-System', 0, 3, NOW(), NOW()),

('Brak danych kontaktowych klienta',
 'Z systemu CRM zniknęły dane kontaktowe jednego z klientów.',
 8, 1, 2, 'CRM-System', 0, 3, NOW(), NOW()),

-- BOK
('Podejrzany e-mail od klienta',
 'Klient przesłał e-mail zawierający podejrzany załącznik.',
 1, 1, 1, 'Mail-Server-01', 0, 4, NOW(), NOW()),

('Problem z obsługą zgłoszeń klientów',
 'System zgłoszeń działa wolno i opóźnia obsługę klientów.',
 9, 0, 1, 'Ticket-System', 0, 4, NOW(), NOW());5

