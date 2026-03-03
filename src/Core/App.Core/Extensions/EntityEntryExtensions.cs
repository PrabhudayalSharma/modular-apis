using App.Core.Helpers;
using App.Core.Models.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace App.Core.Extensions
{
    public static class EntityEntryExtensions
    {
        private static HashSet<string> _SkipProperties = typeof(AuditableEntity)
           .GetProperties()
           .Select(p => p.Name)
           .ToHashSet();

        public static (string tableName, int? tablePrimaryKeyId, int? tableClientId) GetTableNameAndPrimaryKeyId(this EntityEntry entry)
        {
            var tableName = string.Empty;
            int? tablePrimaryKeyId = null;
            int tablePkId = 0;

            int? tableClientId = null;
            int tableClId = 0;

            var customAttributeData = entry.Entity
                .GetType()
                .CustomAttributes
                .FirstOrDefault(x => x.AttributeType == typeof(TableAttribute));

            if (customAttributeData != null)
            {
                var tableAttribute = AttributeHelper.CreateAttribute<TableAttribute>(customAttributeData);
                tableName = $"[{tableAttribute.Schema ?? "dbo"}].[{tableAttribute.Name}]";
            }

            var primaryProperty = entry
                .OriginalValues
                .Properties
                .FirstOrDefault(x => x.IsPrimaryKey());

            if (primaryProperty != null)
            {
                var current = Convert.ToString(entry.CurrentValues[primaryProperty]);

                if (!string.IsNullOrWhiteSpace(current)
                    && int.TryParse(current, out tablePkId))
                    tablePrimaryKeyId = tablePkId;
            }

            var clientidentry = entry
             .OriginalValues
             .Properties
             .FirstOrDefault(x => x.PropertyInfo.Name.ToLower() == "clientid");

            if (clientidentry != null)
            {

                var currentcl = Convert.ToString(entry.CurrentValues["ClientId"]);

                if (!string.IsNullOrWhiteSpace(currentcl)
                    && int.TryParse(currentcl, out tableClId))
                    tableClientId = tableClId;
            }

            return (tableName, tablePrimaryKeyId, tableClientId);
        }

        public static IEnumerable<PropertyDifferenceDto> GetColumnDifferences(this EntityEntry entry)
        {
            var histBatchId = Guid.NewGuid().ToString();
            (string tableName, int? tablePrimaryKeyId, int? tableClientId) = entry.GetTableNameAndPrimaryKeyId();



            foreach (var property in entry.OriginalValues.Properties)
            {
                if (_SkipProperties.Contains(property.Name))
                    continue;

                var propertyName = property.Name;

                if (entry.State == EntityState.Added)
                {
                    var original = "";
                    var current = Convert.ToString(entry.CurrentValues[property]);

                    if (!string.Equals(original, current))
                        yield return new PropertyDifferenceDto
                        {
                            TablePkId = tablePrimaryKeyId,
                            TableName = tableName,
                            PropertyName = propertyName,
                            OldValue = original,
                            NewValue = current,
                            HistBatchId = histBatchId,
                            Mode = EntityState.Added.ToString(),
                            ClientId = tableClientId
                        };
                }
                else
                {
                    var original = Convert.ToString(entry.OriginalValues[property]);
                    var current = Convert.ToString(entry.CurrentValues[property]);



                    if (!string.Equals(original, current))
                        yield return new PropertyDifferenceDto
                        {
                            TablePkId = tablePrimaryKeyId,
                            TableName = tableName,
                            PropertyName = propertyName,
                            OldValue = original,
                            NewValue = current,
                            HistBatchId = histBatchId,
                            Mode = EntityState.Modified.ToString(),
                            ClientId = tableClientId
                        };
                }

            }
        }
    }
}
