using Microsoft.Extensions.Caching.Memory;

namespace SimpleClinic.Extnations
{
    public class CacheOptionsFactory
    {
        public static MemoryCacheEntryOptions GetDefaultOptions()
        {
            return new MemoryCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5), // مدة صلاحية
                SlidingExpiration = TimeSpan.FromMinutes(2),               // تجديد المدة إذا تم الوصول
                Priority = CacheItemPriority.Normal
            };
        }
    }
}
