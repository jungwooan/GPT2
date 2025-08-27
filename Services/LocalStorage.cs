using Microsoft.JSInterop;

namespace ParkingWasm.Services;

public interface ILocalStorage
{
    ValueTask SetAsync(string key, string json);
    ValueTask<string?> GetAsync(string key);
    ValueTask RemoveAsync(string key);
}

public class LocalStorage : ILocalStorage
{
    private readonly IJSRuntime _js;
    public LocalStorage(IJSRuntime js) => _js = js;

    public ValueTask SetAsync(string key, string json)
        => _js.InvokeVoidAsync("localStorage.setItem", key, json);

    public ValueTask<string?> GetAsync(string key)
        => _js.InvokeAsync<string?>("localStorage.getItem", key);

    public ValueTask RemoveAsync(string key)
        => _js.InvokeVoidAsync("localStorage.removeItem", key);
}
