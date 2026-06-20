using FAQSearchEx.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<FaqSearchService>();
var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();
