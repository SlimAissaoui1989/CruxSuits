namespace CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;

public static class CountryNameCatalogCacheOptions
{
    public const string RedisCountryNameKey = "cruxsuits:refdata:v1:country-names";
    public const string Endpoint = "api/v1/CountryNames";
    public static readonly TimeSpan LocalCacheTtl = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan RedisCacheTtl = TimeSpan.FromDays(1);
}
