using System;
using System.Collections.Generic;
using UnityEngine;

public class ObservableValue<T>
{
    private T _value;

    public ObservableValue(T initialValue)
    {
        _value = initialValue;
    }

    public event Action<T, T> changed;

    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;
            T oldValue = _value;
            _value = value;
            changed?.Invoke(_value, oldValue);
        }
    }
}
