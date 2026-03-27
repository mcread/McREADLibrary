using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using DevExpress.Xpo;

namespace Enterprise.Types.Generated.XPO
{
    public static class GenericMapper<TEntity, TDTO>
        where TEntity : XPObject
        where TDTO : class, new()
    {
        private static readonly PropertyInfo[] _entityProperties = typeof(TEntity).GetProperties();
        private static readonly PropertyInfo[] _dtoProperties = typeof(TDTO).GetProperties();
        private static readonly PropertyInfo[] _entityKeyProperties = GetKeyProperties(typeof(TEntity));
        private static readonly PropertyInfo[] _dtoKeyProperties = GetKeyProperties(typeof(TDTO));

        public static TDTO MapToDTO(TEntity persistentObject)
        {
            if (persistentObject == null) return null;

            var dto = new TDTO();

            // Map all properties including keys
            foreach (var dtoProp in _dtoProperties)
            {
                var entityProp = _entityProperties.FirstOrDefault(p =>
                    p.Name == dtoProp.Name &&
                    IsCompatibleType(p.PropertyType, dtoProp.PropertyType));

                if (entityProp != null)
                {
                    var value = entityProp.GetValue(persistentObject);
                    dtoProp.SetValue(dto, value);
                }
            }

            return dto;
        }

        public static TEntity MapToEntity(TDTO dto, Session session)
        {
            if (dto == null) return null;

            // Get key values from DTO
            var keyValues = GetKeyValues(dto);
            TEntity entity = null;

            // Try to find existing entity if we have key values
            if (keyValues != null && keyValues.Length > 0)
            {
                if (keyValues.Length == 1)
                {
                    entity = session.GetObjectByKey<TEntity>(keyValues[0]);
                }
                else
                {
                    // For composite keys, we need to query
                    var query = session.GetClassInfo<TEntity>().CreateQuery(session);
                    for (int i = 0; i < keyValues.Length; i++)
                    {
                        query = query.Where(_entityKeyProperties[i].Name, keyValues[i]);
                    }
                    entity = query.FirstOrDefault<TEntity>();
                }
            }

            // Create new instance if not found
            entity ??= (TEntity)Activator.CreateInstance(typeof(TEntity), session);

            // Map all properties
            foreach (var entityProp in _entityProperties)
            {
                // Skip key properties for existing entities to prevent update of key fields
                if (entity.IsLoaded && _entityKeyProperties.Contains(entityProp))
                    continue;

                var dtoProp = _dtoProperties.FirstOrDefault(p =>
                    p.Name == entityProp.Name &&
                    IsCompatibleType(dtoProp.PropertyType, entityProp.PropertyType));

                if (dtoProp != null && dtoProp.CanRead && entityProp.CanWrite)
                {
                    var value = dtoProp.GetValue(dto);
                    entityProp.SetValue(entity, value);
                }
            }

            return entity;
        }

        private static PropertyInfo[] GetKeyProperties(Type type)
        {
            // First look for explicit [Key] attributes
            var keyProps = type.GetProperties()
                .Where(p => p.GetCustomAttribute<KeyAttribute>() != null)
                .OrderBy(p => p.Name)
                .ToArray();

            if (keyProps.Length == 0)
            {
                // Fallback to conventional key names
                keyProps = type.GetProperties()
                    .Where(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                                p.Name.Equals("Oid", StringComparison.OrdinalIgnoreCase) ||
                                p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p.Name)
                    .ToArray();
            }

            return keyProps;
        }

        private static object[] GetKeyValues(TDTO dto)
        {
            return _dtoKeyProperties.Select(p => p.GetValue(dto)).ToArray();
        }

        private static bool IsCompatibleType(Type sourceType, Type targetType)
        {
            // Handle nullable types
            var underlyingSource = Nullable.GetUnderlyingType(sourceType) ?? sourceType;
            var underlyingTarget = Nullable.GetUnderlyingType(targetType) ?? targetType;

            return underlyingSource == underlyingTarget;
        }
    }
}
