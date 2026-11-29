using System;
using UnityEngine;

public class ModuleInstance
{
    public string ModuleId { get; private set; }

    private Action[] unbindActions;

    public ModuleInstance(params Action[] unbindActions)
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
