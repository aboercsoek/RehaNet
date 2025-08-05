---
tags:
  - permanentNotiz
  - inBearbeitung
erstellungsdatum: 2025-08-05 08:29:30
---
[letzte-Änderung:: `=dateformat(this.file.mtime, "yyyy-MM-dd HH:mm:ss")`]
**Links**: [[]] : [[]]
# Namenskonventionen für RehaNet Projekt

## Überblick
Einheitliche Namenskonventionen sind das Fundament für wartbaren und verständlichen Code. Sie fungieren wie eine gemeinsame Sprache im Entwicklungsteam und erleichtern sowohl das Lesen als auch die Wartung des Codes erheblich.
## 1. Allgemeine Prinzipien
### Sprachverwendung
- **Code und Kommentare**: Englisch für alle Code-Elemente (Klassen, Methoden, Variablen)
- **Fachdomäne**: Deutsche Begriffe in Strings und Benutzeroberfläche
- **Dokumentation**: Deutsch für Benutzer-Dokumentation, Englisch für Entwickler-Dokumentation
### Grundsätze
- **Aussagekräftig**: Namen sollen den Zweck eindeutig beschreiben
- **Konsistent**: Gleiche Konzepte verwenden gleiche Namensstrukturen
- **Aussprechbar**: Namen sollen in Diskussionen verwendbar sein
- **Suchbar**: Vermeidung von Ein-Buchstaben-Variablen (außer in Schleifen)

```csharp
// ✅ Gut: Aussagekräftig und verständlich
public class UserRegistrationService
{
    private readonly IEmailNotificationService _emailNotificationService;
    
    public async Task<UserRegistrationResult> RegisterUserAsync(UserRegistrationRequest request)
    {
        // Implementation
    }
}

// ❌ Schlecht: Unverständliche Abkürzungen
public class UsrRegSvc
{
    private readonly IEmailNotSvc _emailSvc;
    
    public async Task<UsrRegRes> RegUsrAsync(UsrRegReq req)
    {
        // Implementation
    }
}
```
## 2. Projekt- und Solution-Struktur
### Solution-Naming
```
Format: [Firma].[Produktname].sln
Beispiel: RehaNet.sln
```
### Projekt-Naming
```
Format: [SolutionName].[Schicht].[Modul?]
Beispiele:
├── RehaNet.Domain
├── RehaNet.Application  
├── RehaNet.Infrastructure.Persistence
├── RehaNet.Infrastructure.Identity
├── RehaNet.WebApi
├── RehaNet.BlazorApp
├── RehaNet.Shared
└── RehaNet.Tests.Unit
```
### Namespace-Konventionen
```csharp
// Basis-Namespace entspricht Projekt-Namen
namespace RehaNet.Domain.Entities
namespace RehaNet.Application.Commands.Users
namespace RehaNet.Infrastructure.Persistence.Repositories
namespace RehaNet.WebApi.Controllers
namespace RehaNet.BlazorApp.Components.UserManagement
```
## 3. Datei- und Ordnerstruktur
### Ordner-Naming
- **PascalCase** für alle Ordner
- **Plural** für Container-Ordner (Entities, Services, Controllers)
- **Singular** für spezifische Feature-Ordner (UserManagement, LibrarySystem)

```
src/
├── Domain/
│   ├── Entities/          # Plural für Entity-Container
│   ├── ValueObjects/      # Plural für Value Object-Container
│   ├── Events/            # Plural für Event-Container
│   └── Services/          # Plural für Service-Container
├── Application/
│   ├── Commands/
│   │   ├── CreateUser/    # Singular für spezifischen Command
│   │   └── UpdateUser/    # Singular für spezifischen Command
│   ├── Queries/
│   └── Services/
└── Infrastructure/
    ├── Persistence/
    │   ├── Configurations/
    │   └── Repositories/
    └── ExternalServices/
```
### Datei-Naming
- **Eine Klasse pro Datei**: Dateiname = Klassenname
- **Suffixe für spezielle Typen**: Controller, Service, Repository, etc.

```csharp
// Datei: User.cs
public class User : BaseEntity { }

// Datei: UserController.cs  
public class UserController : ControllerBase { }

// Datei: IUserRepository.cs
public interface IUserRepository { }

// Datei: UserRepository.cs
public class UserRepository : IUserRepository { }

// Datei: CreateUserCommand.cs
public class CreateUserCommand : IRequest<CreateUserResponse> { }

// Datei: CreateUserCommandHandler.cs
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResponse> { }
```
## 4. Klassen und Interfaces
### Klassen-Naming
- **PascalCase** für alle öffentlichen Klassen
- **Substantive** oder **Substantiv-Phrasen**
- **Beschreibende Suffixe** für spezielle Klassen

```csharp
// Domain Entities
public class User { }
public class BookLoan { }
public class WhiteboardSession { }

// Value Objects
public class Email { }
public class FullName { }
public class ISBN { }

// Services
public class UserPermissionService { }
public class EmailNotificationService { }
public class BookAvailabilityService { }

// Controllers
public class UsersController { }
public class LibraryController { }
public class WhiteboardController { }

// Commands & Queries
public class CreateUserCommand { }
public class GetUserByIdQuery { }
public class UpdateBookStatusCommand { }

// Event Handlers
public class UserCreatedEventHandler { }
public class BookReturnedEventHandler { }

// Repositories
public class UserRepository { }
public class BookRepository { }

// DTOs
public class UserDto { }
public class CreateUserRequest { }
public class BookSearchResponse { }
```
### Interface-Naming
- **"I" Präfix** für alle Interfaces
- **Gleicher Name wie Implementierung** (ohne "I")

```csharp
// Service Interfaces
public interface IUserService
public interface IEmailNotificationService
public interface IBookLoanService

// Repository Interfaces  
public interface IUserRepository
public interface IBookRepository
public interface IWhiteboardSessionRepository

// External Service Interfaces
public interface IExternalLibraryClient
public interface ISmtpEmailService
```
### Abstract Classes
- **Kein spezieller Präfix**
- **"Base" Präfix** für Basis-Klassen

```csharp
public abstract class BaseEntity
public abstract class BaseController
public abstract class BaseRepository<T>
public abstract class DomainEvent
```
## 5. Methoden und Properties
### Methoden-Naming
- **PascalCase** für öffentliche Methoden
- **Verben** oder **Verb-Phrasen**
- **Async-Suffix** für asynchrone Methoden

```csharp
public class UserService
{
    // CRUD-Operationen
    public User CreateUser(CreateUserRequest request) { }
    public User GetUserById(int id) { }
    public void UpdateUser(User user) { }
    public void DeleteUser(int id) { }
    
    // Asynchrone Methoden mit Async-Suffix
    public async Task<User> CreateUserAsync(CreateUserRequest request) { }
    public async Task<User> GetUserByIdAsync(int id) { }
    public async Task UpdateUserAsync(User user) { }
    public async Task DeleteUserAsync(int id) { }
    
    // Business Logic Methoden
    public bool CanUserAccessResource(int userId, string resource) { }
    public void ActivateUser(int userId) { }
    public void AssignUserToGroup(int userId, int groupId) { }
    
    // Validierung
    public bool IsValidEmail(string email) { }
    public ValidationResult ValidateUserData(User user) { }
    
    // Berechnungen
    public decimal CalculateLateFee(BookLoan loan) { }
    public int CountActiveUsers() { }
}
```
### Properties-Naming
- **PascalCase** für öffentliche Properties
- **Substantive** oder **Substantiv-Phrasen**
- **Keine Verben** (außer bei bool-Properties)

```csharp
public class User
{
    // Basis-Properties
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Boolean Properties mit "Is", "Has", "Can"
    public bool IsActive { get; set; }
    public bool HasPermission { get; set; }
    public bool CanLogin { get; set; }
    
    // Navigation Properties
    public List<UserGroup> UserGroups { get; set; }
    public Group PrimaryGroup { get; set; }
    
    // Calculated Properties
    public string FullName => $"{FirstName} {LastName}";
    public bool IsAdult => Age >= 18;
    public int TotalLoans => BookLoans?.Count ?? 0;
}
```

## 6. Variablen und Parameter
### Lokale Variablen
- **camelCase** für alle lokalen Variablen
- **Aussagekräftige Namen** auch für temporäre Variablen

```csharp
public async Task<User> CreateUserAsync(CreateUserRequest request)
{
    // Lokale Variablen
    var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
    var newUser = new User(request.Username, request.Email);
    var validationResult = await ValidateUserAsync(newUser);
    
    // Schleifenvariablen (Ausnahme: i, j, k sind akzeptabel)
    for (int i = 0; i < users.Count; i++)
    {
        var currentUser = users[i];
        ProcessUser(currentUser);
    }
    
    // LINQ-Variablen
    var activeUsers = users.Where(u => u.IsActive).ToList();
    var usersByGroup = users.GroupBy(u => u.GroupId).ToDictionary(g => g.Key, g => g.ToList());
}
```
### Parameter-Naming
- **camelCase** für alle Parameter
- **Beschreibende Namen**

```csharp
public class UserService
{
    public User CreateUser(string username, string email, string firstName, string lastName)
    {
        // Implementation
    }
    
    public void AssignUserToGroup(int userId, int groupId, DateTime assignedDate)
    {
        // Implementation
    }
    
    public List<User> SearchUsers(string searchTerm, UserStatus? status, int pageIndex, int pageSize)
    {
        // Implementation
    }
}
```
### Private Fields
- **camelCase mit Unterstrich-Präfix** für private Fields
- **Readonly** wo möglich

```csharp
public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    private readonly UserPermissionService _permissionService;
    
    // Collections
    private readonly List<string> _reservedUsernames;
    private readonly Dictionary<int, User> _userCache;
    
    // Configuration
    private readonly TimeSpan _sessionTimeout;
    private readonly int _maxLoginAttempts;
    
    public UserService(
        IUserRepository userRepository, 
        ILogger<UserService> logger,
        UserPermissionService permissionService)
    {
        _userRepository = userRepository;
        _logger = logger;
        _permissionService = permissionService;
        _reservedUsernames = new List<string> { "admin", "system", "root" };
        _sessionTimeout = TimeSpan.FromMinutes(30);
        _maxLoginAttempts = 3;
    }
}
```
## 7. Konstanten und Enums
### Konstanten
- **PascalCase** für öffentliche Konstanten
- **SCREAMING_SNAKE_CASE** für private Konstanten (optional)

```csharp
public static class ApplicationConstants
{
    // Öffentliche Konstanten
    public const int MaxUsernameLength = 50;
    public const int MinPasswordLength = 8;
    public const string DefaultUserRole = "Participant";
    
    // Configuration Keys
    public const string DatabaseConnectionKey = "DefaultConnection";
    public const string JwtSecretKey = "JwtSettings:SecretKey";
    
    // Business Rules
    public const int MaxBooksPerUser = 5;
    public const int LoanPeriodDays = 14;
}

public class UserValidator
{
    // Private Konstanten (optional SCREAMING_SNAKE_CASE)
    private const int MIN_USERNAME_LENGTH = 3;
    private const int MAX_LOGIN_ATTEMPTS = 3;
    private const string EMAIL_REGEX_PATTERN = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
}
```
### Enumerationen
- **PascalCase** für Enum-Namen und -Werte
- **Singular** für Enum-Namen (außer bei Flags)

```csharp
// Status Enumerationen
public enum UserStatus
{
    Inactive = 0,    // Explizite Werte für Datenbankkompatibilität
    Active = 1,
    Blocked = 2,
    Deleted = 3
}

public enum BookStatus
{
    Available,
    OnLoan,
    Reserved,
    Maintenance,
    Lost
}

public enum GroupType
{
    Participant,
    Instructor,
    Admin,
    Support
}

// Flags Enumerationen (Plural)
[Flags]
public enum UserPermissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    Admin = Read | Write | Delete
}
```
## 8. DTOs und Request/Response Modelle
### Data Transfer Objects
- **"Dto" Suffix** für alle DTOs
- **Request/Response Suffixe** für API-Modelle
- **Records bevorzugt** für immutable DTOs (C# 9.0+)
- **Classes nur** wenn Mutability erforderlich ist

```csharp
// DTOs für interne Datenübertragung (Records - Immutable)
public record UserDto(
    int Id,
    string Username,
    string Email,
    string FullName,
    List<GroupDto> Groups
);

public record GroupDto(
    int Id,
    string Name,
    string Description,
    string Type,
    bool IsActive,
    int MemberCount,
    List<PermissionDto> Permissions
);

public record BookDto(
    int Id,
    string Title,
    string Author,
    string ISBN,
    string Category,
    int TotalCopies,
    int AvailableCopies,
    bool IsAvailable
);

public record PermissionDto(
    int Id,
    string Name,
    string Resource,
    string Action,
    string Description,
    string FullIdentifier
);

// API Request Models (Records - Immutable Input)
public record CreateUserRequest(
    string Username,
    string Email,
    string FirstName,
    string LastName,
    List<int> GroupIds
);

public record UpdateUserRequest(
    string Email,
    string FirstName,
    string LastName
);

public record UserSearchRequest(
    string SearchTerm = null,
    UserStatus? Status = null,
    int? GroupId = null,
    int PageIndex = 0,
    int PageSize = 20
);

public record LoanBookRequest(
    int BookId,
    int UserId,
    DateTime? DueDate = null
);

public record GrantPermissionRequest(
    int PermissionId
);

// API Response Models (Records - Immutable Output)
public record CreateUserResponse(
    int UserId,
    string Username,
    string Status,
    DateTime CreatedAt
);

public record UserSearchResponse(
    List<UserDto> Users,
    int TotalCount,
    int PageIndex,
    int PageSize
);

public record BookLoanResponse(
    int LoanId,
    string BookTitle,
    string UserName,
    DateTime LoanDate,
    DateTime DueDate,
    string Status
);

// Generic Response Models (Records mit berechneten Properties)
public record ApiResponse<T>(
    bool Success,
    T Data,
    string Message = null,
    List<string> Errors = null
);

public record PagedResponse<T>(
    List<T> Data,
    int TotalCount,
    int PageIndex,
    int PageSize
)
{
    // Berechnete Properties als Expression-bodied Members
    public bool HasNextPage => PageIndex < TotalPages - 1;
    public bool HasPreviousPage => PageIndex > 0;
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

// Ausnahme: Mutable Classes nur wenn notwendig (z.B. für Model Binding)
public class MutableUserRequest
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<int> GroupIds { get; set; } = new();
    
    // Konstruktor für Records-ähnliche Initialisierung
    public MutableUserRequest() { }
    
    public MutableUserRequest(string username, string email, string firstName, string lastName)
    {
        Username = username;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }
}

// Advanced: Records mit Validation (FluentValidation kompatibel)
public record CreateBookRequest(
    string Title,
    string Author,
    string ISBN,
    string Category,
    int TotalCopies,
    string Description = null
)
{
    // Custom validation logic in Records
    public bool IsValid => 
        !string.IsNullOrWhiteSpace(Title) &&
        !string.IsNullOrWhiteSpace(Author) &&
        !string.IsNullOrWhiteSpace(ISBN) &&
        TotalCopies > 0;
}

// Records mit Custom ToString für Logging
public record ErrorDto(
    string Code,
    string Message,
    string Details = null,
    DateTime Timestamp = default
)
{
    public ErrorDto(string code, string message, string details = null) 
        : this(code, message, details, DateTime.UtcNow) { }
    
    public override string ToString() => $"[{Code}] {Message} at {Timestamp:yyyy-MM-dd HH:mm:ss}";
}

// Nested Records für komplexe Strukturen
public record WhiteboardSessionDto(
    int Id,
    string Name,
    string Description,
    SessionStatus Status,
    DateTime CreatedAt,
    UserDto CreatedBy,
    List<ParticipantDto> Participants,
    List<DrawingElementDto> Elements
);

public record ParticipantDto(
    int UserId,
    string Username,
    string FullName,
    ParticipantRole Role,
    DateTime JoinedAt,
    bool IsActive
);

public record DrawingElementDto(
    int Id,
    ElementType Type,
    string Data,
    int ZIndex,
    DateTime CreatedAt,
    string CreatedByUsername
);
```
## 9. Blazor-spezifische Konventionen
### Razor Components
- **PascalCase** für Component-Namen
- **".razor" Extension** für Components
- **Beschreibende Namen** ohne "Component" Suffix

```
Components/
├── UserManagement/
│   ├── UserList.razor           # Liste aller Benutzer
│   ├── UserCard.razor           # Einzelner Benutzer-Card
│   ├── CreateUserDialog.razor   # Dialog für Benutzer-Erstellung
│   └── UserPermissionsPanel.razor # Berechtigungen-Panel
├── Library/
│   ├── BookCatalog.razor
│   ├── BookDetails.razor
│   └── LoanHistory.razor
└── Shared/
    ├── NavigationMenu.razor
    ├── LoadingSpinner.razor
    └── ConfirmationDialog.razor
```
### Component Parameters und Events
- **PascalCase** für Parameter
- **EventCallback** für Event-Parameter

```csharp
@code {
    // Component Parameters
    [Parameter] public UserDto User { get; set; }
    [Parameter] public List<GroupDto> AvailableGroups { get; set; }
    [Parameter] public bool IsReadOnly { get; set; } = false;
    
    // Event Callbacks
    [Parameter] public EventCallback<UserDto> OnUserSelected { get; set; }
    [Parameter] public EventCallback<int> OnUserDeleted { get; set; }
    [Parameter] public EventCallback OnCancelled { get; set; }
    
    // Cascading Parameters
    [CascadingParameter] public Task<AuthenticationState> AuthenticationStateTask { get; set; }
    [CascadingParameter] public IModalService ModalService { get; set; }
}
```

## 10. Test-Konventionen
### Test-Klassen
- **"Tests" Suffix** für Test-Klassen
- **Gleicher Namespace** wie getestete Klasse + ".Tests"

```csharp
// Getestete Klasse
namespace RehaNet.Domain.Entities
{
    public class User { }
}

// Test-Klasse
namespace RehaNet.Domain.Entities.Tests
{
    public class UserTests
    {
        [Fact]
        public void CreateUser_WithValidData_ShouldCreateUserSuccessfully() { }
        
        [Fact]
        public void Activate_WhenUserIsInactive_ShouldSetStatusToActive() { }
        
        [Fact]
        public void AddToGroup_WithNullGroup_ShouldThrowArgumentNullException() { }
    }
}
```
### Test-Methoden
- **Descriptive Naming**: MethodName_Scenario_ExpectedResult
- **Given_When_Then** alternative für komplexere Tests

```csharp
public class UserServiceTests
{
    // Standard Pattern: MethodName_Scenario_ExpectedResult
    [Fact]
    public void CreateUser_WithValidRequest_ShouldReturnCreatedUser() { }
    
    [Fact]
    public void CreateUser_WithDuplicateUsername_ShouldThrowBusinessRuleViolationException() { }
    
    [Fact]
    public void GetUserById_WithNonExistentId_ShouldReturnNull() { }
    
    // Alternative für komplexere Szenarien
    [Fact]  
    public void Given_InactiveUser_When_ActivatingUser_Then_ShouldSetStatusToActive() { }
    
    // Integration Tests
    [Fact]
    public void Integration_CreateUser_EndToEnd_ShouldPersistToDatabase() { }
}
```
## 11. Konfiguration und Settings
### Configuration Keys
- **Hierarchische Struktur** mit Doppelpunkt-Trennung
- **PascalCase** für jeden Level

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "...",
    "LoggingConnection": "..."
  },
  "JwtSettings": {
    "SecretKey": "...",
    "Issuer": "RehaNet",
    "Audience": "RehaNet-Users",
    "ExpirationMinutes": 60
  },
  "EmailSettings": {
    "SmtpHost": "smtp.company.com",
    "SmtpPort": 587,
    "FromAddress": "noreply@reha-intranet.com",
    "FromName": "Reha Intranet System"
  },
  "LibrarySettings": {
    "MaxLoansPerUser": 5,
    "DefaultLoanPeriodDays": 14,
    "ReminderDaysBefore": 3,
    "LateFeePerDay": 0.50
  },
  "WhiteboardSettings": {
    "MaxSessionParticipants": 20,
    "SessionTimeoutMinutes": 120,
    "AutoSaveIntervalSeconds": 30
  }
}
```
### Configuration Classes
- **"Settings" oder "Options" Suffix**
- **Properties entsprechen JSON-Struktur**

```csharp
public class JwtSettings
{
    public const string SectionName = "JwtSettings";
    
    public string SecretKey { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int ExpirationMinutes { get; set; }
}

public class LibrarySettings
{
    public const string SectionName = "LibrarySettings";
    
    public int MaxLoansPerUser { get; set; }
    public int DefaultLoanPeriodDays { get; set; }
    public int ReminderDaysBefore { get; set; }
    public decimal LateFeePerDay { get; set; }
}

// Verwendung in Startup/Program.cs
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));
    
builder.Services.Configure<LibrarySettings>(
    builder.Configuration.GetSection(LibrarySettings.SectionName));
```
## 12. Datenbank-Konventionen
### Tabellennamen
- **PascalCase** für Tabellennamen
- **Plural** für Entity-Tabellen
- **Verbindungstabellen** mit beiden Entity-Namen

```sql
-- Entity Tabellen (Plural)
Users
Groups  
Books
BookLoans
WhiteboardSessions
Permissions

-- Verbindungstabellen (Many-to-Many)
UserGroups
GroupPermissions
UserPermissions
BookCategories

-- Lookup/Reference Tabellen
UserStatuses
BookCategories
GroupTypes
```
### Spaltennamen
- **PascalCase** für Spaltennamen
- **Eindeutige Namen** über Tabellen hinweg

```sql
-- Users Tabelle
CREATE TABLE Users (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Username nvarchar(50) NOT NULL,
    Email nvarchar(255) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    Status int NOT NULL,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NULL,
    LastLoginAt datetime2 NULL,
    IsDeleted bit NOT NULL DEFAULT 0
);

-- Foreign Key Konventionen
CREATE TABLE BookLoans (
    Id int IDENTITY(1,1) PRIMARY KEY,
    BookId int NOT NULL,           -- Referenz zu Books.Id
    UserId int NOT NULL,           -- Referenz zu Users.Id
    LoanDate datetime2 NOT NULL,
    DueDate datetime2 NOT NULL,
    ReturnDate datetime2 NULL,
    Status int NOT NULL,
    
    CONSTRAINT FK_BookLoans_Books FOREIGN KEY (BookId) REFERENCES Books(Id),
    CONSTRAINT FK_BookLoans_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```
## 13. API-Konventionen
### Endpoint-Naming
- **REST-konforme URLs**
- **Plural** für Ressourcen-Collections
- **Hierarchische Struktur** für Beziehungen

```csharp
[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    // GET /api/v1/users
    [HttpGet]
    public async Task<IActionResult> GetUsers() { }
    
    // GET /api/v1/users/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id) { }
    
    // POST /api/v1/users
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request) { }
    
    // PUT /api/v1/users/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request) { }
    
    // DELETE /api/v1/users/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id) { }
    
    // Nested Resources
    // GET /api/v1/users/{id}/groups
    [HttpGet("{id}/groups")]
    public async Task<IActionResult> GetUserGroups(int id) { }
    
    // POST /api/v1/users/{id}/groups
    [HttpPost("{id}/groups")]
    public async Task<IActionResult> AssignUserToGroups(int id, [FromBody] AssignGroupsRequest request) { }
    
    // GET /api/v1/users/{id}/permissions
    [HttpGet("{id}/permissions")]
    public async Task<IActionResult> GetUserPermissions(int id) { }
}
```
## 14. Praktische Checkliste
### Code Review Checkliste für Namenskonventionen
```markdown
## Naming Conventions Checklist

### Klassen und Interfaces
- [ ] Klassen verwenden PascalCase
- [ ] Interfaces haben "I" Präfix
- [ ] Beschreibende Namen ohne Abkürzungen
- [ ] Suffixe für spezielle Klassen (Controller, Service, Repository)

### Methoden und Properties
- [ ] Methoden verwenden PascalCase und Verben
- [ ] Properties verwenden PascalCase und Substantive
- [ ] Async-Methoden haben "Async" Suffix
- [ ] Bool-Properties beginnen mit "Is", "Has", "Can"

### Variablen und Parameter
- [ ] Lokale Variablen verwenden camelCase
- [ ] Private Fields haben "_" Präfix
- [ ] Parameter verwenden camelCase
- [ ] Keine Ein-Buchstaben-Variablen (außer Schleifen)

### Dateien und Ordner
- [ ] Eine Klasse pro Datei
- [ ] Dateiname entspricht Klassenname
- [ ] Ordner verwenden PascalCase
- [ ] Logische Gruppierung der Dateien

### Datenbank
- [ ] Tabellen verwenden PascalCase Plural
- [ ] Spalten verwenden PascalCase
- [ ] Foreign Keys folgen Namenskonvention
- [ ] Indexes haben beschreibende Namen

### Tests
- [ ] Test-Klassen haben "Tests" Suffix
- [ ] Test-Methoden verwenden descriptive Naming
- [ ] MethodName_Scenario_ExpectedResult Pattern
```

Diese Namenskonventionen bilden das Fundament für ein professionelles und wartbares Softwareprojekt. Sie helfen Ihren Teilnehmern, von Anfang an saubere Programmiergewohnheiten zu entwickeln und erleichtern die Zusammenarbeit im Team erheblich.