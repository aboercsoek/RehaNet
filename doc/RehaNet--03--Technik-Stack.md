---
tags:
  - permanentNotiz
  - inBearbeitung
erstellungsdatum: 2025-08-05 08:29:30
---
[letzte-Änderung:: `=dateformat(this.file.mtime, "yyyy-MM-dd HH:mm:ss")`]
**Links**: [[]] : [[]]
# Technologie- & Tool-Stack (Für die Umsetzung mit Scrum)

Dieser Stack beschreibt die Systemarchitektur, die Technologien und die Werkzeuge für die Entwicklung, die Zusammenarbeit und den Betrieb der RehaNet-Plattform. Die Architektur ist modular aufgebaut, um eine schrittweise Erweiterung zu ermöglichen und eine moderne, wartbare Lösung zu gewährleisten.
## Architekturprinzipien & Design-Patterns
Die Anwendungsentwicklung folgt modernen und etablierten Architekturprinzipien, um eine hohe Code-Qualität, Wartbarkeit und Erweiterbarkeit sicherzustellen.
- **Domain-Driven Design (DDD)**: Die Struktur der Anwendung orientiert sich stark an DDD-Prinzipien.
    - **Bounded Contexts**: Die Software ist in klar abgegrenzte fachliche Bereiche (Bounded Contexts) wie **Benutzerverwaltung**, **Bibliothek** und **Whiteboard** aufgeteilt. Dies spiegelt reale Geschäftsbereiche wider und dient den Teilnehmern als praktisches Beispiel, wie moderne Software strukturiert wird.
    - **Projekt-Struktur**: Die Ordnerstruktur der Lösung folgt diesem Prinzip, mit einer klaren Trennung in Domain, Application, Infrastructure und Presentation.
- **Event-Driven Architecture (EDA)**: Das System nutzt eine ereignisgesteuerte Architektur, um eine lose Kopplung zwischen den einzelnen Modulen zu erreichen.
    - **Vorteil**: Dies macht das Gesamtsystem deutlich wartbarer und besser testbar. Änderungen in einem Modul haben keine direkten Auswirkungen auf andere, solange die Event-Verträge eingehalten werden.
- **N-Tier-Schichtenarchitektur**: Die grundlegende Struktur folgt einem klassischen Schichtenmodell, um Verantwortlichkeiten klar zu trennen.
```
┌─────────────────────────────────────┐
│           Presentation Layer       │  ← Blazor Server/WebAssembly
├─────────────────────────────────────┤
│           Application Layer        │  ← ASP.NET Core Web API
├─────────────────────────────────────┤
│            Business Layer          │  ← Domain Services & Logic
├─────────────────────────────────────┤
│         Data Access Layer          │  ← Entity Framework Core
├─────────────────────────────────────┤
│            Database Layer          │  ← MS SQL Server
└─────────────────────────────────────┘
```
## Technologie-Stack im Detail
### Frontend
- **Technologie**: Hybride Blazor-Strategie, die das Beste aus zwei Welten kombiniert:
    - **Blazor Server**: Wird für sichere Operationen und komplexe Geschäftslogik eingesetzt.
    - **Blazor WebAssembly**: Dient zur Umsetzung von hoch-interaktiven Komponenten wie dem digitalen Whiteboard für eine optimale Performance.
- **Echtzeit-Kommunikation**: SignalR ermöglicht die Live-Kollaboration, z. B. beim Whiteboard.
- **Design & Layout**: Bootstrap und/oder Tailwind CSS für responsive UI-Komponenten.
- **Barrierefreiheit**: Konformität zu WCAG 2.1 AA, um die Bedienbarkeit per Screen Reader und Tastatur zu gewährleisten.
### Backend
- **Framework**: ASP.NET Core 8.0+.
- **API-Design**:
    - **Web API Controller & Minimal APIs**: Einsatz von RESTful Endpoints für CRUD-Operationen und einfachen, performanten Endpunkten.
    - **Dokumentation**: Automatische Generierung via OpenAPI/Swagger.
- **Hintergrundprozesse**: Background Services für geplante Aufgaben (z. B. Erinnerungen).
### Datenbank
- **System**: Microsoft SQL Server (Express oder Standard je nach Bedarf).
- **Datenzugriff**: Entity Framework Core als ORM mit einem Code-First-Ansatz.
## Besonderheiten & Technische Highlights
- **Modularität als Lernwerkzeug**: Die erweiterbare Plugin-Architektur ermöglicht es, sukzessive neue Module und Lernbereiche hinzuzufügen, ohne bestehende Funktionalität zu beeinträchtigen.
- **Real-time Kollaboration**: Das Whiteboard-Modul demonstriert anhand von SignalR eindrucksvoll, wie Teams in der modernen digitalen Arbeitswelt zusammenarbeiten.
- **Umfassendes Sicherheitskonzept**: Ein mehrschichtiges, produktionsreifes Sicherheitskonzept schützt die Anwendung und die Daten.
    - **Authentifizierung**: Via ASP.NET Core Identity und JWT Tokens.
    - **Autorisierung**: Flexibel durch Policy-basierte, rollen- und anspruchsbasierte Ansätze.
    - **Datenschutz**: DSGVO-konforme Maßnahmen wie Datenverschlüsselung und Audit-Logs
## DevOps & Projektmanagement (Scrum-Toolchain)
- **Plattform:** Azure DevOps
    - _Rolle: Die zentrale Suite zur Steuerung des gesamten Entwicklungsprozesses._
- **Versionskontrolle:** Git (in Azure Repos)
    - _Rolle: Verwaltung des gesamten Quellcodes, ermöglicht paralleles Arbeiten und Nachverfolgung._
- **Prozess-Steuerung:** Azure Boards
    - _Rolle: Digitales Scrum-Board zur Verwaltung des Product Backlogs, der Sprints, User Stories und Tasks._
- **Automatisierung (CI/CD):** Azure Pipelines
    - _Rolle: Automatisches Bauen, Testen und Bereitstellen der Anwendung bei jeder Code-Änderung, um schnelle und zuverlässige Releases zu ermöglichen._
    - _Automatisierte Builds und Deployments über Azure DevOps oder GitHub Actions._
- **Deployment**: Container-basiertes Deployment mittels Docker.
- **Monitoring**: Umfassende Überwachung durch Application Insights, strukturiertes Logging mit Serilog und Health Checks.
## Zielplattformen & Hosting
- **Primär-Plattform:** Webbrowser (Desktop & Mobile)
    - _Hosting voraussichtlich auf Microsoft Azure App Service._
- **Zukünftige Erweiterung:** Native Apps (iOS/Android) mit .NET MAUI & Blazor Hybrid
    - _Rolle: Optionale Erweiterung, falls nativer Gerätezugriff (z.B. Push-Nachrichten) benötigt wird._
## Namenskonventionen für RehaNet Projekt
- [[RehaNet--03--Technik-Stack--Namenskonventionen]]
