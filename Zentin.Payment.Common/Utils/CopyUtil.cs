using System.ComponentModel;
using System.Text.Json;
using AutoMapper;
using EmitMapper.MappingConfiguration;

namespace Zentin.Payment.Common.Utils
{
    public static class CopyUtil
    {
        /// <summary>
        /// Deep-clone an object
        /// </summary>
        /// <param name="obj">the object to clone (must be serializable)</param>
        /// <returns>the cloned new object</returns>
        public static T DeepClone<T>(T obj) where T : class
        {
            if (obj == null) return default(T);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var jsonString = JsonSerializer.Serialize(obj, options);
            var newObj = JsonSerializer.Deserialize<T>(jsonString, options);
            return newObj;
        }

        /// <summary>
        /// Deep-clone an object
        /// </summary>
        /// <param name="obj">the object to clone (must be serializable)</param>
        /// <returns>the cloned new object</returns>
        public static T DeepCloneByEmit<T>(T obj) where T : class
        {
            try
            {
                return EmitMapper.ObjectMapperManager.DefaultInstance.GetMapper<T, T>(new DefaultMapConfig().DeepMap()).Map(obj);
            }
            catch (Exception e)
            {
                LogUtil<GmUtil>.Error($"Deep-clone method failed, error: {e.Message}", e);
                return default(T);
            }
        }

        /// <summary>
        /// Copy an object and convert it to the specified type
        /// </summary>
        /// <typeparam name="TSource">the source entity type</typeparam>
        /// <typeparam name="TResult">the converted entity type</typeparam>
        /// <param name="source">the data source</param>
        /// <returns></returns>
        public static TResult CopyFrom<TSource, TResult>(TSource source) where TResult : class, new()
        {
            if (source == null)
            {
                return null;
            }

            TResult rs = new TResult();
            return CopyFrom<TSource, TResult>(source, rs);
        }

        /// <summary>
        /// Copy an object from the specified source type
        /// </summary>
        /// <typeparam name="TSource">the source entity type</typeparam>
        /// <typeparam name="TResult">the converted entity type</typeparam>
        /// <param name="source">the data source</param>
        /// <param name="result">the target entity</param>
        /// <returns></returns>
        public static TResult CopyFrom<TSource, TResult>(TSource source, TResult result) where TResult : class
        {
            if (result == null)
            {
                return null;
            }
            //result = TinyMapper.Map<TSource,TResult>(source, result);

            //return result;
            EmitMapper.ObjectMapperManager.DefaultInstance.GetMapper<TSource, TResult>().Map(source, result);
            return result;
        }

        public static void CopyProperties<T, TU>(T source, TU dest)
        {
            var sourceProps = typeof(T).GetProperties().Where(x => x.CanRead).ToList();
            var destProps = typeof(TU).GetProperties()
                    .Where(x => x.CanWrite)
                    .ToList();

            foreach (var sourceProp in sourceProps)
            {
                if (destProps.Any(x => x.Name == sourceProp.Name))
                {
                    var p = destProps.First(x => x.Name == sourceProp.Name);
                    if (p.CanWrite)
                    {
                        // check if the property can be set or no.
                        p.SetValue(dest, sourceProp.GetValue(source, null), null);
                    }
                }
            }
        }

     

        public static TConvert ConvertTo<TConvert>(this object entity) where TConvert : new()
        {
            var convertProperties = TypeDescriptor.GetProperties(typeof(TConvert)).Cast<PropertyDescriptor>();
            var entityProperties = TypeDescriptor.GetProperties(entity).Cast<PropertyDescriptor>();

            var convert = new TConvert();

            foreach (var entityProperty in entityProperties)
            {
                var property = entityProperty;
                var convertProperty = convertProperties.FirstOrDefault(prop => prop.Name == property.Name);
                if (convertProperty != null)
                {
                    convertProperty.SetValue(convert, Convert.ChangeType(entityProperty.GetValue(entity), convertProperty.PropertyType));
                }
            }

            return convert;
        }
    }
}
