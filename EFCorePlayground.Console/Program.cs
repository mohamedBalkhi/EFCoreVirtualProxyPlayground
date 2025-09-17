using EFCorePlayground.Data;
using Microsoft.EntityFrameworkCore;
using EFCorePlayground.Data.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

Console.WriteLine("🎯 EF Core Lazy Loading vs Eager Loading Demo");
Console.WriteLine("=============================================\n");

// Setup: Create context with lazy loading enabled
using var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
    .UseNpgsql("Host=localhost;Database=efcoreplayground;Username=dev;Password=devpass")
    .UseLazyLoadingProxies()
    .EnableSensitiveDataLogging() // Shows actual SQL queries
    .LogTo(Console.WriteLine, LogLevel.Information)
    .Options);

await SetupTestData(context);

Console.WriteLine("\n" + "=".PadRight(60, '='));
Console.WriteLine("📚 DEMONSTRATION 1: PROXY CLASSES");
Console.WriteLine("=".PadRight(60, '='));

await DemonstrateProxyClasses();

Console.WriteLine("\n" + "=".PadRight(60, '='));
Console.WriteLine("⚡ DEMONSTRATION 2: LAZY vs EAGER LOADING");
Console.WriteLine("=".PadRight(60, '='));

await CompareLazyVsEagerLoading();

Console.WriteLine("\n" + "=".PadRight(60, '='));
Console.WriteLine("🎓 KEY TAKEAWAYS");
Console.WriteLine("=".PadRight(60, '='));
PrintKeyTakeaways();

// ===============================
// METHODS
// ===============================

async Task SetupTestData(AppDbContext ctx)
{
    Console.WriteLine("🔄 Setting up test data...");

    // Clear existing data
    ctx.Issues.RemoveRange(ctx.Issues);
    ctx.Comments.RemoveRange(ctx.Comments);
    await ctx.SaveChangesAsync();

    // Create sample data
    var issues = new List<Issue>
    {
        new Issue
        {
            Title = "Login Bug",
            Description = "Users can't login",
            CreatedAt = DateTime.UtcNow,
            Category = IssueCategory.Bug
        },
        new Issue
        {
            Title = "Feature Request",
            Description = "Add dark mode",
            CreatedAt = DateTime.UtcNow,
            Category = IssueCategory.FeatureRequest
        }
    };

    ctx.Issues.AddRange(issues);
    await ctx.SaveChangesAsync();

    // Add comments
    var comments = new List<Comment>
    {
        new Comment { IssueId = issues[0].Id, Content = "I can reproduce this bug", Author = "User1" },
        new Comment { IssueId = issues[0].Id, Content = "Same issue here", Author = "User2" },
        new Comment { IssueId = issues[1].Id, Content = "Great idea!", Author = "User3" },
    };

    ctx.Comments.AddRange(comments);
    await ctx.SaveChangesAsync();

    Console.WriteLine("✅ Test data created: 2 Issues, 3 Comments\n");
}

async Task DemonstrateProxyClasses()
{
    // Fresh context to ensure proxy creation
    using var freshContext = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql("Host=localhost;Database=efcoreplayground;Username=dev;Password=devpass")
        .UseLazyLoadingProxies()
        .Options);

    Console.WriteLine("🔍 1. Regular object (not from EF Core):");
    var regularIssue = new Issue { Title = "Regular Issue" };
    Console.WriteLine($"   Type: {regularIssue.GetType().Name}");
    Console.WriteLine($"   Is Proxy: {IsProxy(regularIssue)}");

    Console.WriteLine("\n🔍 2. EF Core entity with lazy loading:");
    var dbIssue = await freshContext.Issues.FirstAsync();
    Console.WriteLine($"   Type: {dbIssue.GetType().Name}");
    Console.WriteLine($"   Full Type: {dbIssue.GetType().FullName}");
    Console.WriteLine($"   Is Proxy: {IsProxy(dbIssue)}");
    Console.WriteLine($"   Base Type: {dbIssue.GetType().BaseType?.Name}");

    Console.WriteLine("\n💡 WHY PROXIES?");
    Console.WriteLine("   • EF Core creates proxy classes at runtime");
    Console.WriteLine("   • Proxies inherit from your original class");
    Console.WriteLine("   • They override 'virtual' navigation properties");
    Console.WriteLine("   • This enables automatic lazy loading of related data");
}

async Task CompareLazyVsEagerLoading()
{
    Console.WriteLine("🐌 LAZY LOADING (Default with proxies):");
    var sw = Stopwatch.StartNew();

    using (var lazyContext = CreateContext())
    {
        Console.WriteLine("   📥 Loading issues...");
        var issues = await lazyContext.Issues.ToListAsync();

        Console.WriteLine("   📊 Accessing comments (triggers additional queries):");
        foreach (var issue in issues)
        {
            Console.WriteLine($"      • {issue.Title}: {issue.Comments.Count} comments");
        }
    }

    sw.Stop();
    Console.WriteLine($"   ⏱️  Total Time: {sw.ElapsedMilliseconds}ms");
    Console.WriteLine($"   📈 SQL Queries: Multiple (1 for issues + 1 per issue for comments)");

    Console.WriteLine("\n🚀 EAGER LOADING (Explicit .Include()):");
    sw.Restart();

    using (var eagerContext = CreateContext())
    {
        Console.WriteLine("   📥 Loading issues with comments in one query...");
        var issuesWithComments = await eagerContext.Issues
            .Include(i => i.Comments)
            .ToListAsync();

        Console.WriteLine("   📊 Accessing comments (already loaded):");
        foreach (var issue in issuesWithComments)
        {
            Console.WriteLine($"      • {issue.Title}: {issue.Comments.Count} comments");
        }
    }

    sw.Stop();
    Console.WriteLine($"   ⏱️  Total Time: {sw.ElapsedMilliseconds}ms");
    Console.WriteLine($"   📈 SQL Queries: Single JOIN query");

    Console.WriteLine("\n🎯 WHEN TO USE EACH:");
    Console.WriteLine("   LAZY LOADING:");
    Console.WriteLine("   ✅ You might not need all related data");
    Console.WriteLine("   ✅ Simpler code (no .Include() needed)");
    Console.WriteLine("   ❌ N+1 query problem (performance risk)");
    Console.WriteLine("   ❌ Requires active DbContext");

    Console.WriteLine("\n   EAGER LOADING:");
    Console.WriteLine("   ✅ Better performance (fewer database round trips)");
    Console.WriteLine("   ✅ Works with detached entities");
    Console.WriteLine("   ❌ Loads data you might not need");
    Console.WriteLine("   ❌ More complex queries");
}

void PrintKeyTakeaways()
{
    Console.WriteLine("1. 🏗️  VIRTUAL KEYWORD:");
    Console.WriteLine("   • Enables EF Core to create proxy classes");
    Console.WriteLine("   • Proxies override navigation properties");
    Console.WriteLine("   • This makes lazy loading possible");

    Console.WriteLine("\n2. 🎭 PROXY CLASSES:");
    Console.WriteLine("   • Generated at runtime by Castle.Core");
    Console.WriteLine("   • Inherit from your original entity classes");
    Console.WriteLine("   • Automatically load related data when accessed");

    Console.WriteLine("\n3. ⚖️  LAZY vs EAGER:");
    Console.WriteLine("   • Lazy: Convenient but potential N+1 problems");
    Console.WriteLine("   • Eager: More efficient but explicit .Include() needed");
    Console.WriteLine("   • Choose based on your access patterns");

    Console.WriteLine("\n4. 🛠️  BEST PRACTICES:");
    Console.WriteLine("   • Use lazy loading for development/prototyping");
    Console.WriteLine("   • Profile and optimize with eager loading in production");
    Console.WriteLine("   • Consider split queries for complex includes");
}

AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
    .UseNpgsql("Host=localhost;Database=efcoreplayground;Username=dev;Password=devpass")
    .UseLazyLoadingProxies()
    .Options);

bool IsProxy(object entity) => entity.GetType().FullName?.Contains("Proxy") == true;