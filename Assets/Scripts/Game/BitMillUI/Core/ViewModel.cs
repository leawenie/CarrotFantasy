using System;
using System.Collections.Generic;

public abstract class ViewModel
{
    private Dictionary<Type, object> models;

    public void BindModels(params object[] instances)
    {
        if (models != null)
            throw new InvalidOperationException("此 ViewModel 已绑定 Model。");

        var modelsByType = new Dictionary<Type, object>();

        foreach (object instance in instances)
            modelsByType.Add(instance.GetType(), instance);

        models = modelsByType;
        OnBound();
    }

    public TModel GetModel<TModel>()
        where TModel : class
    {
        if (models != null && models.TryGetValue(typeof(TModel), out object model))
            return (TModel)model;

        throw new InvalidOperationException(
            $"{GetType().Name} 未绑定 Model '{typeof(TModel).FullName}'。"
        );
    }

    public bool HasModel<TModel>()
        where TModel : class
    {
        if (models != null)
            return models.ContainsKey(typeof(TModel));
        return false;
    }

    protected virtual void OnBound() { }

    protected virtual void OnUnbound() { }
}
