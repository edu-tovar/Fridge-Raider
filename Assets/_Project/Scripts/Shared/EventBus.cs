using System;
using System.Collections.Generic;

namespace FridgeRaider.Shared
{
    /// <summary>
    /// Delivers each event to whoever subscribed to its type, so publishers do not know who reacts.
    /// Components subscribe in OnEnable and unsubscribe in OnDisable; game states, in Enter and Exit.
    /// </summary>
    public sealed class EventBus
    {
        private readonly Dictionary<Type, Delegate> handlers = new Dictionary<Type, Delegate>();

        public void Subscribe<T>(Action<T> handler)
        {
            handlers.TryGetValue(typeof(T), out Delegate current);
            handlers[typeof(T)] = Delegate.Combine(current, handler);
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            if (!handlers.TryGetValue(typeof(T), out Delegate current))
            {
                return;
            }

            Delegate remaining = Delegate.Remove(current, handler);
            if (remaining == null)
            {
                handlers.Remove(typeof(T));
            }
            else
            {
                handlers[typeof(T)] = remaining;
            }
        }

        /// <summary>
        /// Handlers may subscribe or unsubscribe while the event is being delivered: the change
        /// applies from the next Publish.
        /// </summary>
        public void Publish<T>(T message)
        {
            if (handlers.TryGetValue(typeof(T), out Delegate current))
            {
                ((Action<T>)current).Invoke(message);
            }
        }
    }
}
