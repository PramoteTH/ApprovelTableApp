# การเชื่อมต่อ PostgreSQL + Model + Repository Pattern

## โครงสร้างโปรเจกต์

```
backend/
├── Controller/
│   └── ApprovalAppController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── ApprovalForm/
│       └── ApprovalForm.cs          ← สร้างใหม่
├── Repository/
│   ├── IApprovalFormRepository.cs   ← สร้างใหม่
│   └── ApprovalFormRepository.cs    ← สร้างใหม่
├── Service/
│   ├── IApprovalFormService.cs      ← สร้างใหม่
│   └── ApprovalFormService.cs       ← สร้างใหม่
├── appsettings.json
└── Program.cs
```

---

## สิ่งที่มีอยู่แล้ว

Package ใน `.csproj` ครบแล้ว ไม่ต้อง install เพิ่ม:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.5" />
<PackageReference Include="Npgsql" Version="10.0.2" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.1" />
```

---

## ขั้นตอนที่ 1 — เพิ่ม Connection String

**`appsettings.Development.json`** (ใส่ที่นี่เพื่อไม่ให้ password ไป production):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=approve_app_db;Username=postgres;Password=your_password"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## ขั้นตอนที่ 2 — สร้าง Model

**`Models/ApprovalForm/ApprovalForm.cs`**

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApproveAppForm.Models;

[Table("approval_forms")]          // กำหนดชื่อ table ใน DB (ถ้าไม่ใส่ = ชื่อ class)
public class ApprovalForm
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]               // → VARCHAR(200) ถ้าไม่ใส่จะเป็น TEXT
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "text")]    // กำหนด type ตรงๆ
    public string Description { get; set; } = string.Empty;

    [MaxLength(20)]                // "Pending" | "Approved" | "Rejected"
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
```

**EF Core Convention (ไม่ต้องใส่ annotation ก็ได้ถ้าพอใจกับ default):**

| Property | Default ที่ได้อัตโนมัติ |
|----------|------------------------|
| `Id` | Primary Key, auto-increment |
| `string` | TEXT (ไม่จำกัดความยาว) |
| `DateTime` | TIMESTAMP |
| `DateTime?` | TIMESTAMP NULL |

**Annotation ที่แนะนำให้ใส่:**
- `[MaxLength(n)]` — สำคัญมาก เพราะ string โดย default เป็น TEXT ซึ่งกิน storage กว่า VARCHAR
- `[Required]` — บังคับ NOT NULL + validation ฝั่ง API
- `[Table("name")]` / `[Column("name")]` — ใส่เฉพาะเมื่ออยากให้ชื่อใน DB ต่างจากชื่อ property

---

## ขั้นตอนที่ 3 — เพิ่ม DbSet ใน AppDbContext

**`Data/AppDbContext.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using ApproveAppForm.Models;

namespace ApproveAppForm.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ApprovalForm> ApprovalForms { get; set; }
}
```

> เพิ่ม `DbSet<>` ทุกครั้งที่สร้าง Model ใหม่

---

## ขั้นตอนที่ 4 — สร้าง Repository

Repository ทำหน้าที่คุย กับ Database โดยตรง ผ่าน AppDbContext

**`Repository/IApprovalFormRepository.cs`** (Interface)

```csharp
using ApproveAppForm.Models;

namespace ApproveAppForm.Repository;

public interface IApprovalFormRepository
{
    Task<List<ApprovalForm>> GetAllAsync();
    Task<ApprovalForm?> GetByIdAsync(int id);
    Task<ApprovalForm> CreateAsync(ApprovalForm form);
    Task<ApprovalForm?> UpdateAsync(int id, ApprovalForm form);
    Task<bool> DeleteAsync(int id);
}
```

**`Repository/ApprovalFormRepository.cs`** (Implementation)

```csharp
using ApproveAppForm.Data;
using ApproveAppForm.Models;
using Microsoft.EntityFrameworkCore;

namespace ApproveAppForm.Repository;

public class ApprovalFormRepository : IApprovalFormRepository
{
    private readonly AppDbContext _db;

    public ApprovalFormRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ApprovalForm>> GetAllAsync()
    {
        return await _db.ApprovalForms.ToListAsync();
    }

    public async Task<ApprovalForm?> GetByIdAsync(int id)
    {
        return await _db.ApprovalForms.FindAsync(id);
    }

    public async Task<ApprovalForm> CreateAsync(ApprovalForm form)
    {
        _db.ApprovalForms.Add(form);
        await _db.SaveChangesAsync();
        return form;
    }

    public async Task<ApprovalForm?> UpdateAsync(int id, ApprovalForm updated)
    {
        var existing = await _db.ApprovalForms.FindAsync(id);
        if (existing is null) return null;

        existing.Title = updated.Title;
        existing.Description = updated.Description;
        existing.Status = updated.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.ApprovalForms.FindAsync(id);
        if (existing is null) return false;

        _db.ApprovalForms.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
```

---

## ขั้นตอนที่ 5 — สร้าง Service (optional แต่แนะนำ)

Service ทำหน้าที่เป็น Business Logic ตรงกลาง ระหว่าง Controller กับ Repository

**`Service/IApprovalFormService.cs`**

```csharp
using ApproveAppForm.Models;

namespace ApproveAppForm.Service;

public interface IApprovalFormService
{
    Task<List<ApprovalForm>> GetAllAsync();
    Task<ApprovalForm?> GetByIdAsync(int id);
    Task<ApprovalForm> CreateAsync(ApprovalForm form);
    Task<ApprovalForm?> UpdateAsync(int id, ApprovalForm form);
    Task<bool> DeleteAsync(int id);
}
```

**`Service/ApprovalFormService.cs`**

```csharp
using ApproveAppForm.Models;
using ApproveAppForm.Repository;

namespace ApproveAppForm.Service;

public class ApprovalFormService : IApprovalFormService
{
    private readonly IApprovalFormRepository _repo;

    public ApprovalFormService(IApprovalFormRepository repo)
    {
        _repo = repo;
    }

    public Task<List<ApprovalForm>> GetAllAsync() => _repo.GetAllAsync();

    public Task<ApprovalForm?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public Task<ApprovalForm> CreateAsync(ApprovalForm form) => _repo.CreateAsync(form);

    public Task<ApprovalForm?> UpdateAsync(int id, ApprovalForm form) => _repo.UpdateAsync(id, form);

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}
```

---

## ขั้นตอนที่ 6 — Register ทุกอย่างใน Program.cs

**`Program.cs`** (ฉบับสมบูรณ์)

```csharp
using ApproveAppForm.Data;
using ApproveAppForm.Repository;
using ApproveAppForm.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository & Service (Scoped = 1 instance ต่อ 1 request)
builder.Services.AddScoped<IApprovalFormRepository, ApprovalFormRepository>();
builder.Services.AddScoped<IApprovalFormService, ApprovalFormService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// สร้าง table อัตโนมัติถ้ายังไม่มี
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();

public partial class Program { }
```

---

## ขั้นตอนที่ 7 — ใช้ใน Controller

**`Controller/ApprovalAppController.cs`**

```csharp
using ApproveAppForm.Models;
using ApproveAppForm.Service;
using Microsoft.AspNetCore.Mvc;

namespace ApproveAppForm.Controller;

[ApiController]
[Route("api/[controller]")]
public class ApprovalAppController : ControllerBase
{
    private readonly IApprovalFormService _service;

    public ApprovalAppController(IApprovalFormService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ApprovalForm form)
    {
        var result = await _service.CreateAsync(form);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ApprovalForm form)
    {
        var result = await _service.UpdateAsync(id, form);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
```

---

## สรุป Data Flow

```
Request → Controller → Service → Repository → AppDbContext → PostgreSQL
```

| Layer | ไฟล์ | หน้าที่ |
|-------|------|---------|
| Controller | `Controller/ApprovalAppController.cs` | รับ HTTP request, ส่ง response |
| Service | `Service/ApprovalFormService.cs` | Business logic |
| Repository | `Repository/ApprovalFormRepository.cs` | คุยกับ Database |
| DbContext | `Data/AppDbContext.cs` | EF Core connection |
| Model | `Models/ApprovalForm/ApprovalForm.cs` | โครงสร้าง Table |

---

## Migration (แนะนำแทน EnsureCreated สำหรับ Production)

```bash
# install EF CLI (ครั้งแรกครั้งเดียว)
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design

# สร้าง migration
dotnet ef migrations add InitialCreate

# apply ไปที่ database
dotnet ef database update
```
