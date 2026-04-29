using System;
using System.Threading.Tasks;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Cache service interface for distributed caching
    /// </summary>
    public interface ICacheService
    {
        Task<T> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
        Task RemoveAsync(string key);
        Task RemoveByPatternAsync(string pattern);
    }
}
