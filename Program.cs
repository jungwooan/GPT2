using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ParkingWasm;
using ParkingWasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 서비스 등록
builder.Services.AddScoped<ILocalStorage, LocalStorage>();
builder.Services.AddScoped<Store>();

var app = builder.Build();

// 첫 로딩 시 DB 초기화
var store = app.Services.GetRequiredService<Store>();
await store.InitAsync();

await app.RunAsync();
