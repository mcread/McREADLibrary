using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;

namespace McREAD.Utilities.AuditTrail
{
    // This class is used to track changes to sensitive fields in a persistent object.
    // It stores the property name, original value, new value, timestamp, and user who made the change.
    public class ColumnChangeAudit
    {
        public string PropertyName { get; set; }
        public object OriginalValue { get; set; }
        public object NewValue { get; set; }
        public DateTime ChangeTimestamp { get; set; }
        public string ChangedBy { get; set; }
    }

    public static class AuditTrailHelper
    {
        private static Dictionary<string, HashSet<string>> _sensitiveFieldsCache;
        private static DateTime _lastCacheRefresh = DateTime.MinValue;

        public static List<ColumnChangeAudit> GetModifiedSensitiveProperties(
            Session session,
            PersistentBase persistentObject,
            string changedByUser,
            bool forceRefreshCache = false)
        {
            var changes = new List<ColumnChangeAudit>();

            if (persistentObject == null)// || !persistentObject.IsChanged)
                return changes;

            // Refresh sensitive fields cache if needed (e.g., every 5 minutes)
            if (forceRefreshCache || _sensitiveFieldsCache == null ||
                (DateTime.Now - _lastCacheRefresh).TotalMinutes > 5)
            {
                RefreshSensitiveFieldsCache(session);
            }

            // Get the class info and table name
            XPClassInfo classInfo = persistentObject.ClassInfo;
            string tableName = classInfo.TableName;

            // Get all sensitive fields for this specific table + global sensitive fields
            var sensitiveFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (_sensitiveFieldsCache.TryGetValue(tableName, out var tableSpecificFields))
            {
                sensitiveFields.UnionWith(tableSpecificFields);
            }

            if (_sensitiveFieldsCache.TryGetValue("*", out var globalFields))
            {
                sensitiveFields.UnionWith(globalFields);
            }

            if (sensitiveFields.Count == 0)
                return changes;

            // Track only sensitive modified properties
            foreach (XPMemberInfo member in classInfo.PersistentProperties)
            {
                if (member.IsPersistent && member.IsPublic && !member.IsReadOnly &&
                    sensitiveFields.Contains(member.Name))
                {
                    object originalValue = member.GetOldValue(persistentObject);
                    object currentValue = member.GetValue(persistentObject);

                    if (!Equals(originalValue, currentValue))
                    {
                        changes.Add(new ColumnChangeAudit
                        {
                            PropertyName = member.Name,
                            OriginalValue = originalValue,
                            NewValue = currentValue,
                            ChangeTimestamp = DateTime.UtcNow,
                            ChangedBy = changedByUser
                        });
                    }
                }
            }

            return changes;
        }

        private static void RefreshSensitiveFieldsCache(Session session)
        {
            _sensitiveFieldsCache = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            // Load all sensitivity configurations from database
            // Assuming you have a SensitiveFieldConfig persistent class
            var configs = new XPQuery<SensitiveFieldConfig>(session)
                .Where(c => c.IsActive)
                .ToList();

            foreach (var config in configs)
            {
                string key = string.IsNullOrEmpty(config.TableName) ? "*" : config.TableName;

                if (!_sensitiveFieldsCache.TryGetValue(key, out var fields))
                {
                    fields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    _sensitiveFieldsCache[key] = fields;
                }

                fields.Add(config.ColumnName);
            }

            _lastCacheRefresh = DateTime.Now;
        }

        public static void LogSensitiveChangesToDatabase(
            Session session,
            PersistentBase persistentObject,
            string changedByUser)
        {
            var changes = GetModifiedSensitiveProperties(session, persistentObject, changedByUser);

            if (changes.Count == 0)
                return;

            foreach (var change in changes)
            {
                AuditTrailEntry auditEntry = new AuditTrailEntry(session)
                {
                    ObjectType = persistentObject.GetType().Name,
                    ObjectKey = persistentObject.GetHashCode().ToString(),
                    PropertyName = change.PropertyName,
                    OldValue = change.OriginalValue?.ToString() ?? "null",
                    NewValue = change.NewValue?.ToString() ?? "null",
                    ChangedAt = change.ChangeTimestamp,
                    ChangedBy = change.ChangedBy,
                    Operation = "UPDATE",
                    IsSensitiveField = true
                };

                auditEntry.Save();
            }
        }
    }

    // Configuration persistent class
    public class SensitiveFieldConfig : XPObject
    {
        public SensitiveFieldConfig(Session session) : base(session) { }

        public string TableName { get; set; } // Null/empty means all tables
        public string ColumnName { get; set; }
        public bool IsActive { get; set; } = true;
        public string Description { get; set; }
    }

    // Enhanced Audit Trail Entry
    public class AuditTrailEntry : XPObject
    {
        public AuditTrailEntry(Session session) : base(session) { }

        public string ObjectType { get; set; }
        public string ObjectKey { get; set; }
        public string PropertyName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime ChangedAt { get; set; }
        public string ChangedBy { get; set; }
        public string Operation { get; set; }
        public bool IsSensitiveField { get; set; }
        public int TransactionId { get; set; } // Optional: for transaction-based auditing


    }

}