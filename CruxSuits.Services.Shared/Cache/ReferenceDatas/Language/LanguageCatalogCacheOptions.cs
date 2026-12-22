namespace CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;

public static class LanguageCatalogCacheOptions
{
    public const string RedisLanguageKey = "cruxsuits:refdata:v1:languages";
    public const string Endpoint = "api/v1/Languages";
    public static readonly TimeSpan LocalCacheTtl = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan RedisCacheTtl = TimeSpan.FromDays(1);
    public static readonly TimeSpan ReconciliationInterval = TimeSpan.FromMinutes(2);
}
