using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Utils
{
    public static class ModelBuilderExtensions
    {
        public static void UseSnakeCaseNamingConvention(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Convert table names to snake_case
                entity.SetTableName(entity.GetTableName()!.ToSnakeCase());

                // Convert column names to snake_case
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToSnakeCase());
                }

                // Convert foreign key constraint names to snake_case
                foreach (var foreignKey in entity.GetForeignKeys())
                {
                    foreignKey.SetConstraintName(foreignKey.GetConstraintName()!.ToSnakeCase());
                }

                // Convert index names to snake_case
                foreach (var index in entity.GetIndexes())
                {
                    index.SetDatabaseName(index.GetDatabaseName()!.ToSnakeCase());
                }
            }
        }

        private static string ToSnakeCase(this string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1]))
                    builder.Append('_');

                builder.Append(char.ToLowerInvariant(name[i]));
            }
            return builder.ToString();
        }
    }
}
