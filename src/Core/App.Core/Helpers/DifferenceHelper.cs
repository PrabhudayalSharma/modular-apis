using App.Core.Models.Common;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace App.Core.Helpers
{
    public static class DifferenceHelper
    {
        private static string[] skipProperties = typeof(AuditableEntity)
            .GetProperties()
            .Select(x => x.Name)
            .ToArray();

        public static IEnumerable<PropertyDifferenceDto> GetDifference<TModel>(TModel model1, TModel model2)
            where TModel : class
        {
            if (model1 == null || model2 == null)
                yield break;

            var histBatchId = Guid.NewGuid().ToString();
            var tableName = string.Empty;
            int? tablePkId = null;

            var customAttributeData = typeof(TModel)
                .CustomAttributes
                .FirstOrDefault(x => x.AttributeType == typeof(TableAttribute));

            if (customAttributeData != null)
            {
                var tableAttribute = AttributeHelper.CreateAttribute<TableAttribute>(customAttributeData);
                tableName = $"[{tableAttribute.Schema ?? "dbo"}].[{tableAttribute.Name}]";
            }

            var allProperties = typeof(TModel)
                .GetProperties()
                .Where(x => !skipProperties.Any(y => string.Equals(x.Name, y, StringComparison.InvariantCultureIgnoreCase)))
                .ToList();

            foreach (var property in allProperties)
            {
                var propertyName = property.Name;
                var oldValue = Convert.ToString(property.GetValue(model1));
                var newValue = Convert.ToString(property.GetValue(model2));

                if (property.CustomAttributes.Any(x => x.AttributeType == typeof(KeyAttribute))
                    && !string.IsNullOrWhiteSpace(oldValue))
                    tablePkId = Convert.ToInt32(oldValue);

                if (!string.Equals(oldValue, newValue))
                    yield return new PropertyDifferenceDto
                    {
                        TablePkId = tablePkId,
                        TableName = tableName,
                        PropertyName = propertyName,
                        OldValue = oldValue,
                        NewValue = newValue,
                        HistBatchId = histBatchId
                    };
            }
        }
    }
}
