using System;
using UnityEngine;

public class BitMillModuleInstance
{
    public string ModuleId { get; private set; }

    private Action[] unbindActions;

    public BitMillModuleInstance(params Action[] unbindActions)
    {
        this.unbindActions = unbindActions;
    }

    public void Unbind()
    {
        Action[] actions = unbindActions;
        unbindActions = null;

        if (actions == null)
            return;

        for (int index = actions.Length - 1; index >= 0; index--)
        {
            try
            {
                actions[index]();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
