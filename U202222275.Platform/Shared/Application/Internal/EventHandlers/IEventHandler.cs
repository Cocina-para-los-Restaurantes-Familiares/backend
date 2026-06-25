using Cortex.Mediator.Notifications;
using U202222275.Platform.Shared.Domain.Model.Events;

namespace U202222275.Platform.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}