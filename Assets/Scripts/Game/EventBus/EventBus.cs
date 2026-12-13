using System;
using System.Collections.Generic;

public static class BattleEventNames
{
    public const string Settle = "Battle.Settle";
    public const string NextLevel = "Battle.NextLevel";
    public const string GoHome = "Battle.GoHome";
    public const string RetryCurrentLevel = "Battle.RetryCurrentLevel";
    public const string InteractionBuild = "Battle.InteractionBuild";
    public const string UpgradeTurret = "Battle.UpgradeTurret";
    public const string DemolishTurret = "Battle.DemolishTurret";
    public const string BuildTurret = "Battle.BuildTurret";
    public const string FocusedFire = "Battle.FocusedFire";
    public const string UnitKilled = "Battle.UnitKilled";
    public const string RetryCurrentLevelSuc = "Battle.RetryCurrentLevelSuc";
    public const string NextLevelSuc = "Battle.NextLevelSuc";
}

public sealed class EventBus
{
    public static EventBus Global { get; } = new EventBus();

    private readonly Dictionary<string, Delegate> handlers = new();

    public IDisposable Subscribe<TEvent>(string eventName, Action<TEvent> handler)
    {
        if (string.IsNullOrWhiteSpace(eventName))
            throw new InvalidOperationException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        Action<TEvent> subscription = message => handler(message);

        handlers.TryGetValue(eventName, out Delegate current);
        handlers[eventName] = Delegate.Combine(current, subscription);

        return new Subscription(() => Unsubscribe(eventName, subscription));
    }

    public IDisposable Subscribe(string eventName, Action handler)
    {
        if (string.IsNullOrWhiteSpace(eventName))
            throw new InvalidOperationException(nameof(eventName));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        Action subscription = () => handler();

        handlers.TryGetValue(eventName, out Delegate current);
        handlers[eventName] = Delegate.Combine(current, subscription);

        return new Subscription(() => Unsubscribe(eventName, subscription));
    }

    public void Publish<TEvent>(string eventName, TEvent message)
    {
        if (handlers.TryGetValue(eventName, out Delegate current))
            ((Action<TEvent>)current).Invoke(message);
    }

    public void Publish(string eventName)
    {
        if (handlers.TryGetValue(eventName, out Delegate current))
            ((Action)current).Invoke();
    }

    private void Unsubscribe<TEvent>(string eventName, Action<TEvent> subscription)
    {
        if (!handlers.TryGetValue(eventName, out Delegate current))
            return;

        Delegate remaining = Delegate.Remove(current, subscription);

        if (remaining == null)
            handlers.Remove(eventName);
        else
            handlers[eventName] = remaining;
    }

    private void Unsubscribe(string eventName, Action subscription)
    {
        if (!handlers.TryGetValue(eventName, out Delegate current))
            return;

        Delegate remaining = Delegate.Remove(current, subscription);

        if (remaining == null)
            handlers.Remove(eventName);
        else
            handlers[eventName] = remaining;
    }

    private sealed class Subscription : IDisposable
    {
        private Action unsubscribe;

        public Subscription(Action unsubscribe)
        {
            this.unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            Action cleanup = unsubscribe;
            unsubscribe = null;
            cleanup?.Invoke();
        }
    }
}
