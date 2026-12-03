using System;
using Post.Query.Domain.Entities;
using Post.Query.Domain.Repositories;
using Post.Query.Infrastructure.DataAccess;

namespace Post.Query.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly DatabaseContextFactory _contextFactory;

    public CommentRepository(DatabaseContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }
    public async Task CreateAsync(CommentEntity comment)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Comments.Add(comment);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid commentId)
    {
        using var context = _contextFactory.CreateDbContext();
        var comment = context.Comments.Find(commentId);
        if (comment != null)
        {
            context.Comments.Remove(comment);
            await context.SaveChangesAsync();
        }
    }

    public async Task<CommentEntity> GetByIdAsync(Guid commentId)
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Comments.FindAsync(commentId);
    }

    public async Task UpdateAsync(CommentEntity comment)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Comments.Update(comment);
        await context.SaveChangesAsync();
    }
}
