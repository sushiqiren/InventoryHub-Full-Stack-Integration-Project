// ======================================================================
// ServerApp - Minimal API for InventoryHub
// ======================================================================
// Copilot Contribution: Helped structure the entire Minimal API setup
// and ensured best practices for ASP.NET Core development
// ======================================================================

var builder = WebApplication.CreateBuilder(args);

// ======================================================================
// Performance Optimization: Response Caching
// ======================================================================
// Copilot Performance Optimization: Added response caching to minimize
// server load and improve response times. Cache-Control headers reduce
// redundant processing for frequently accessed product data.
// ======================================================================
builder.Services.AddResponseCaching();

// ======================================================================
// CORS Service Registration
// ======================================================================
// Copilot Fix: Must register CORS services before using middleware
// ======================================================================
builder.Services.AddCors();

var app = builder.Build();

// ======================================================================
// CORS Configuration
// ======================================================================
// Copilot Contribution: Suggested AllowAnyOrigin() policy to resolve
// cross-origin request issues between front-end (port 5226) and 
// back-end (port 5163). This optimization eliminated CORS errors and
// improved development efficiency by allowing any origin during development.
// Note: In production, replace with specific allowed origins.
// ======================================================================
app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// ======================================================================
// Performance Optimization: Enable Response Caching Middleware
// ======================================================================
// Copilot Optimization: Middleware positioned after CORS to ensure
// caching works correctly with cross-origin requests
// ======================================================================
app.UseResponseCaching();

// ======================================================================
// Performance Optimization: Static Product Data
// ======================================================================
// Copilot Optimization: Moved product data outside endpoint to avoid
// recreating array on every request. This reduces memory allocations
// and improves response time.
// ======================================================================
var productData = new[]
{
    new
    {
        Id = 1,
        Name = "Laptop",
        Price = 1200.50,
        Stock = 25,
        Category = new { Id = 101, Name = "Electronics" }
    },
    new
    {
        Id = 2,
        Name = "Headphones",
        Price = 50.00,
        Stock = 100,
        Category = new { Id = 102, Name = "Accessories" }
    },
    new
    {
        Id = 3,
        Name = "Wireless Mouse",
        Price = 25.99,
        Stock = 150,
        Category = new { Id = 102, Name = "Accessories" }
    },
    new
    {
        Id = 4,
        Name = "4K Monitor",
        Price = 399.99,
        Stock = 45,
        Category = new { Id = 101, Name = "Electronics" }
    }
};

// ======================================================================
// API Endpoint: /api/productlist
// ======================================================================
// Copilot Contribution: 
// 1. Updated route from /api/products to /api/productlist for consistency
// 2. Suggested nested JSON structure with Category object following 
//    industry standards and REST API best practices
// 3. Optimized data structure for better organization and scalability
// 4. Ensured proper typing and naming conventions
// ======================================================================
// Performance Optimizations:
// - CacheOutput: Caches responses for 60 seconds to reduce server load
// - Static data: Eliminates redundant array creation on each request
// - HTTP Cache-Control: Enables browser and intermediate caching
// ======================================================================
// Expected JSON Response:
// [
//   {
//     "id": 1,
//     "name": "Laptop",
//     "price": 1200.5,
//     "stock": 25,
//     "category": { "id": 101, "name": "Electronics" }
//   },
//   ...
// ]
// ======================================================================
app.MapGet("/api/productlist", (HttpContext context) =>
{
    // Copilot Performance Optimization: Set cache headers to enable
    // client-side and proxy caching for 60 seconds
    context.Response.Headers.CacheControl = "public, max-age=60";
    context.Response.Headers.ETag = "\"productlist-v1\"";
    
    return Results.Ok(productData);
});

app.Run();