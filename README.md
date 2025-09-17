# 🎯 EF Core Lazy Loading Playground

A hands-on demonstration of Entity Framework Core's lazy loading mechanism using dynamic proxy classes. Learn how the `virtual` keyword enables automatic data loading and understand the performance trade-offs between lazy and eager loading strategies.

## 🚀 What You'll Learn

- **Dynamic Proxy Classes**: How EF Core creates proxy classes at runtime using Castle.Core
- **Virtual Keyword Magic**: Why navigation properties need to be `virtual` for lazy loading
- **Lazy vs Eager Loading**: Performance implications and when to use each approach
- **N+1 Query Problem**: Understanding and identifying performance bottlenecks
- **EF Core Migrations**: Setting up and managing database schema changes

## 🏗️ Project Structure

```
EFCorePlayground/
├── 📁 EFCorePlayground.Data/          # Class library with models and DbContext
│   ├── Models/
│   │   ├── Issue.cs                   # Main entity with virtual Comments property
│   │   └── Comment.cs                 # Related entity with virtual Issue property
│   ├── AppDbContext.cs               # DbContext with lazy loading configuration
│   └── Migrations/                   # EF Core migration files
├── 📁 EFCorePlayground.Console/       # Console app demonstrating concepts
│   └── Program.cs                    # Interactive demonstration
├── docker-compose.yml               # PostgreSQL database setup
└── README.md                        # This file
```

## 🔧 Prerequisites

- .NET 9.0 SDK
- Docker and Docker Compose
- Basic understanding of Entity Framework Core

## ⚡ Quick Start

1. **Clone and navigate to the project:**
   ```bash
   git clone <your-repo-url>
   cd EFCorePlayground
   ```

2. **Start PostgreSQL database:**
   ```bash
   docker-compose up -d
   ```

3. **Run database migrations:**
   ```bash
   dotnet ef database update --project EFCorePlayground.Data --startup-project EFCorePlayground.Console
   ```

4. **Run the demonstration:**
   ```bash
   cd EFCorePlayground.Console
   dotnet run
   ```

## 📚 Key Concepts Demonstrated

### 🎭 Dynamic Proxy Classes

EF Core uses **Castle.Core** to generate proxy classes at runtime that inherit from your entity classes:

```csharp
// Your original class
public class Issue
{
    public virtual ICollection<Comment> Comments { get; set; }  // 👈 VIRTUAL is key!
}

// EF Core generates at runtime (conceptually):
public class IssueProxy : Issue
{
    public override ICollection<Comment> Comments
    {
        get
        {
            if (!_commentsLoaded)
            {
                // Load from database automatically!
                base.Comments = _context.Comments.Where(c => c.IssueId == this.Id).ToList();
                _commentsLoaded = true;
            }
            return base.Comments;
        }
    }
}
```

### ⚖️ Lazy vs Eager Loading Comparison

| Aspect | 🐌 Lazy Loading | 🚀 Eager Loading |
|--------|----------------|------------------|
| **Code Simplicity** | ✅ Simple - no `.Include()` needed | ❌ Explicit `.Include()` required |
| **Performance** | ❌ N+1 queries (multiple DB calls) | ✅ Single query with JOINs |
| **Memory Usage** | ✅ Loads only when accessed | ❌ Loads all data upfront |
| **DbContext Lifetime** | ❌ Requires active DbContext | ✅ Works with detached entities |
| **Best For** | Development, uncertain data needs | Production, known data requirements |

### 🔍 The Virtual Keyword Explained

```csharp
// ❌ Without virtual - Lazy loading DISABLED
public ICollection<Comment> Comments { get; set; }

// ✅ With virtual - Lazy loading ENABLED
public virtual ICollection<Comment> Comments { get; set; }
```

**Why virtual is required:**
- EF Core needs to **override** navigation properties in proxy classes
- Without `virtual`, properties cannot be overridden
- No override = no way to inject lazy loading logic

## 🎯 Demonstration Highlights

The console application shows:

1. **Proxy Class Detection**: Compare regular objects vs EF Core proxies
2. **Lazy Loading in Action**: Watch SQL queries execute automatically
3. **Performance Comparison**: Timing differences between approaches
4. **N+1 Problem**: See how lazy loading can create performance issues
5. **Best Practices**: Guidelines for production usage

## 🛠️ Technologies Used

- **Entity Framework Core 9.0** - ORM with lazy loading support
- **Npgsql** - PostgreSQL provider for EF Core
- **Castle.Core** - Dynamic proxy generation (included with EF.Proxies)
- **PostgreSQL** - Database running in Docker
- **.NET 9.0** - Runtime and SDK

## 📊 Database Schema

The demonstration uses a simple Issue Tracking system:

```sql
Issues Table:
- Id (Primary Key)
- Title (max 25 chars)
- Description
- CreatedAt
- IsResolved
- Category (enum)

Comments Table:
- Id (Primary Key)
- Content (max 500 chars)
- Author
- CreatedAt
- IssueId (Foreign Key → Issues.Id)
```

## 🎓 Learning Outcomes

After running this demo, you'll understand:

- ✅ How Entity Framework Core implements lazy loading using proxy classes
- ✅ Why the `virtual` keyword is essential for navigation properties
- ✅ The performance trade-offs between lazy and eager loading
- ✅ How to identify and avoid the N+1 query problem
- ✅ When to choose lazy loading vs eager loading in real applications
- ✅ How Castle.Core enables runtime proxy generation

## 🔧 Configuration Details

### Lazy Loading Setup
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder
        .UseNpgsql(connectionString)
        .UseLazyLoadingProxies();  // 👈 Enables proxy generation
}
```

### Required NuGet Packages
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.Design`
- `Microsoft.EntityFrameworkCore.Proxies` 👈 **Essential for lazy loading**
- `Npgsql.EntityFrameworkCore.PostgreSQL`

## 🎯 Best Practices Learned

1. **Development**: Use lazy loading for rapid prototyping
2. **Production**: Profile your queries and use eager loading where appropriate
3. **Hybrid Approach**: Disable lazy loading globally, enable selectively
4. **Monitoring**: Always monitor SQL queries in production
5. **Optimization**: Use `.AsNoTracking()` for read-only scenarios

## 🤝 Contributing

This is a learning project! Feel free to:
- Add more demonstration scenarios
- Improve the console output formatting
- Add additional entity relationships
- Create performance benchmarks
- Add unit tests

## 📝 License

This project is for educational purposes. Feel free to use and modify as needed for learning Entity Framework Core concepts.

---

*"The best way to understand lazy loading is to see it in action!"* 🚀