using System;
using System.Windows.Input;
using CQRS.Core.Handlers;
using Post.Cmd.Domain.Aggregates;

namespace Post.Cmd.Api.Commands;

public class CommandHandler : ICommandHandler
{
  private readonly IEventSourcingHandler<PostAggregate> _eventSourcingHandler;

  public CommandHandler(IEventSourcingHandler<PostAggregate> eventSourcingHandler)
  {
    _eventSourcingHandler = eventSourcingHandler;
  }

  public async Task HandleAsync(NewPostCommand command)
  {
    var aggregate = new PostAggregate(command.Id, command.Author, command.Message);
    await _eventSourcingHandler.SaveAsync(aggregate);
  }

  public Task HandleAsync(EditMessageCommand command)
  {
    throw new NotImplementedException();
  }

  public Task HandleAsync(LikePostCommand command)
  {
    throw new NotImplementedException();
  }

  public Task HandleAsync(DeletePostCommand command)
  {
    throw new NotImplementedException();
  }

  public Task HandleAsync(RemoveCommentCommand command)
  {
    throw new NotImplementedException();
  }

  public Task HandleAsync(EditCommentCommand command)
  {
    throw new NotImplementedException();
  }

  public Task HandleAsync(AddCommentCommand command)
  {
    throw new NotImplementedException();
  }
}
