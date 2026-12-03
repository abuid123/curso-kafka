using System;
using Microsoft.EntityFrameworkCore;
using Post.Query.Domain.Entities;
using Post.Query.Domain.Repositories;
using Post.Query.Infrastructure.DataAccess;
using System.Linq;

namespace Post.Query.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly DatabaseContextFactory _contextFactory;

    public PostRepository(DatabaseContextFactory databaseContextFactory)
    {
        _contextFactory = databaseContextFactory;
    }
    public async Task CreateAsync(PostEntity post)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Posts.Add(post);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid postId)
    {
        using var context = _contextFactory.CreateDbContext();
        var post = context.Posts.Find(postId);
        if (post != null)
        {
            context.Posts.Remove(post);
            await context.SaveChangesAsync();
        }
    }

    public async Task<PostEntity> GetByIdAsync(Guid postId)
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Posts
        .Include(p => p.Comments)
        .FirstOrDefaultAsync(p => p.PostId == postId);
    }

    public async Task<List<PostEntity>> ListAllAsync()
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Posts.AsNoTracking().Include(p => p.Comments).AsNoTracking()
        .ToListAsync();
    }

    public async Task<List<PostEntity>> ListByAuthorAsync(string author)
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Posts.AsNoTracking()
        .Include(p => p.Comments).AsNoTracking()
        .Where(x => x.Author.Contains(author))
        .ToListAsync();
    }

    public async Task<List<PostEntity>> ListWithCommentsAsync()
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Posts.AsNoTracking()
        .Include(p => p.Comments).AsNoTracking()
        .Where(x => x.Comments.Any() && x.Comments != null)
        .ToListAsync();
    }

    public async Task<List<PostEntity>> ListWithLikesAsync(int numerOfLikes)
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Posts.AsNoTracking()
        .Include(p => p.Comments).AsNoTracking()
        .Where(x => x.Likes >= numerOfLikes)
        .ToListAsync();
    }

    public async Task UpdateAsync(PostEntity post)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Posts.Update(post);
        await context.SaveChangesAsync();
    }
}
