using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;

namespace ShopApp.Extentions
{
    public static class TempDataExtentions
    {
        public static void Put<TEntity>(this ITempDataDictionary tempData, string key, TEntity value) where TEntity : class
        {
            tempData[key] = JsonConvert.SerializeObject(value);
        }
        public static TEntity Get<TEntity>(this ITempDataDictionary tempData, string key) where TEntity : class
        {
            tempData.TryGetValue(key, out object o);

            return o == null ? null : JsonConvert.DeserializeObject<TEntity>((string)o);
        }
    }
}
