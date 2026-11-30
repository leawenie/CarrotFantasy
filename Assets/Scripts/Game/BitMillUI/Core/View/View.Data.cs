using System;
using System.Collections.Generic;

/// <summary>
/// View.Data
/// </summary>
/// <typeparam name="TViewModel"></typeparam>
public abstract partial class View<TViewModel>
    where TViewModel : ViewModel
{
    private readonly List<Action> disconnectActions = new();

    protected void Connect<TModel, T>(
        Func<TModel, ObservableValue<T>> selectSource,
        Action<T, T> callback
    )
        where TModel : class
    {
        if (selectSource == null)
            throw new ArgumentNullException(nameof(selectSource));

        if (callback == null)
            throw new ArgumentNullException(nameof(callback));

        TModel model = ViewModel.GetModel<TModel>();

        ObservableValue<T> source = selectSource(model);
        if (source == null)
            throw new InvalidOperationException(
                $"{GetType().Name} 从 {typeof(TModel).FullName} 获取数据源时，选择器返回了 null。"
            );

        source.changed += callback;
        disconnectActions.Add(() => source.changed -= callback);
    }

    private void DisconnectAll()
    {
        foreach (Action disconnect in disconnectActions)
        {
            disconnect();
        }
        disconnectActions.Clear();
    }
}
