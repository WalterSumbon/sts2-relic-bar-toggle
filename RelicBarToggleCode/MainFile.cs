using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using System.Reflection;

namespace RelicBarToggle.RelicBarToggleCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "RelicBarToggle";
    public const string ToggleActionName = "relic_bar_toggle";

    public static readonly StringName ToggleAction = new(ToggleActionName);

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static bool IsRelicBarHidden { get; private set; }

    public static void Initialize()
    {
        RegisterDefaultToggleAction();

        Harmony harmony = new(ModId);

        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public static void ToggleRelicBar(MegaCrit.Sts2.Core.Nodes.Relics.NRelicInventory inventory)
    {
        IsRelicBarHidden = !IsRelicBarHidden;

        if (IsRelicBarHidden)
        {
            inventory.AnimHide();
            return;
        }

        inventory.AnimShow();
    }

    private static void RegisterDefaultToggleAction()
    {
        if (!InputMap.HasAction(ToggleAction))
        {
            InputMap.AddAction(ToggleAction);
        }

        foreach (InputEvent inputEvent in InputMap.ActionGetEvents(ToggleAction))
        {
            if (inputEvent is InputEventKey { Keycode: Key.T })
            {
                return;
            }
        }

        InputMap.ActionAddEvent(ToggleAction, new InputEventKey
        {
            Keycode = Key.T,
            PhysicalKeycode = Key.T,
        });
    }
}
