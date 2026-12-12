using System;
using Post.Common.Events;
using System.Threading.Tasks;
using Post.Query.Infrastructure.Handlers;
using Post.Query.Domain.Repositories;
using Post.Query.Domain.Entities;
namespace Post.Query.Infrastructure.Handlers;

public class EventHandler : IEventHandler
{
    private readonly IPostRepository _postRepository;
    private readonly ICommentRepository _commentRepository;

    public EventHandler(IPostRepository postRepository, ICommentRepository commentRepository)
    {
        _postRepository = postRepository;
        _commentRepository = commentRepository;
    }

    // Se creó un post -> insertamos una fila nueva en la tabla Posts
    public async Task On(PostCreatedEvent @event)
    {
        var post = new PostEntity
        {
            PostId = @event.Id,
            Author = @event.Author,
            Message = @event.Message,
            DatePosted = @event.DatePosted
        };

        await _postRepository.CreateAsync(post);
    }

    // Se borró un post -> lo eliminamos de la base de lectura
    public async Task On(PostRemovedEvent @event)
    {
        await _postRepository.DeleteAsync(@event.Id);
    }

    // Le dieron like -> buscamos el post y sumamos 1
    public async Task On(PostLikedEvent @event)
    {
        var post = await _postRepository.GetByIdAsync(@event.Id);

        if (post == null) return;

        post.Likes++;
        await _postRepository.UpdateAsync(post);
    }

    // Se editó el mensaje del post -> actualizamos el texto
    public async Task On(MessageUpdatedEvent @event)
    {
        var post = await _postRepository.GetByIdAsync(@event.Id);

        if (post == null) return;

        post.Message = @event.Message;
        await _postRepository.UpdateAsync(post);
    }

    // Se agregó un comentario -> insertamos fila en Comments.
    // Ojo: en los eventos de comentario, @event.Id es el ID del POST (el aggregate),
    // y @event.CommentId es el ID del comentario.
    public async Task On(CommentAddedEvent @event)
    {
        var comment = new CommentEntity
        {
            PostId = @event.Id,
            CommentId = @event.CommentId,
            CommentDate = @event.Date,
            Comment = @event.Comment,
            Username = @event.Username,
            Edited = false
        };

        await _commentRepository.CreateAsync(comment);
    }

    // Se editó un comentario -> actualizamos texto, fecha y lo marcamos como editado
    public async Task On(CommentUpdatedEvent @event)
    {
        var comment = await _commentRepository.GetByIdAsync(@event.CommentId);

        if (comment == null) return;

        comment.Comment = @event.Comment;
        comment.Edited = true;
        comment.CommentDate = @event.EditDate;

        await _commentRepository.UpdateAsync(comment);
    }

    // Se borró un comentario -> lo eliminamos
    public async Task On(CommentRemovedEvent @event)
    {
        await _commentRepository.DeleteAsync(@event.CommentId);
    }
}
