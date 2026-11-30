using System;
using System.Collections.Generic;
using UnityEngine;

public class DualParamMap<T>
{
    public Dictionary<Action<T, T>, ObservableValue<T>> map;
}
