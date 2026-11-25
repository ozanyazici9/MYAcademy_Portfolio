using Microsoft.EntityFrameworkCore;

namespace MYAcademy_Portfolio.Context.ContextExtensions;

public static class ChangeIsActiveStateExtensions
{
    public static bool ChangeIsActiveState(
     this DbContext context,
     int id,
     Type entityType, bool singleActive = false)
    {
        var entity = context.Find(entityType, id);

        if (entity == null)
            return false;

        var property = entityType.GetProperty("IsActive");

        if (property == null)
            return false;

        var currentValue = (bool)property.GetValue(entity)!;

        property.SetValue(entity, !currentValue);

        context.SaveChanges();

        return true;
    }
}
