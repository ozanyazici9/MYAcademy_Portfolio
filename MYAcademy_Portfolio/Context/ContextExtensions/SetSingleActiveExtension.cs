using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Entities;
using System.Linq.Expressions;

namespace MYAcademy_Portfolio.Context.ContextExtensions;

public static class SetSingleActiveExtension
{
    public static void SetSingleActive<T>(this DbContext context, T entity,
       Expression<Func<T, bool>> exceptCurrent)
       where T : class, IActivatable
    {
        if (!entity.IsActive) return;

        var others = context.Set<T>()
            .Where(e => e.IsActive)
            .Where(exceptCurrent)
            .ToList();

        foreach (var item in others)
            item.IsActive = false;

        context.SaveChanges();
    }
}
