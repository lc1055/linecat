using LineCat.Core;
using LineCat.Core.Packs;
using LineCat.Infrastructure.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.CreateLineCatBuilder()
            .AddPack<WebHost.HostDb.HostDbContextPack>()
            ;


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    defaults: new { controller = "home", action = "index" },
    pattern: "{controller}/{action}/{id?}");


_IocPack[] packs = app.Services.GetAllPacks();
Console.WriteLine($"共有 {packs.Length} 个Pack模块需要初始化");
foreach (_IocPack pack in packs)
{
    Type packType = pack.GetType();
    var packFullName = packType.GetDescription();
    Console.WriteLine($"正在初始化模块“{packFullName}”");
    pack.UsePack(app);
    Console.WriteLine($"模块“{packFullName}”初始化完成\n");
}

app.Run();
