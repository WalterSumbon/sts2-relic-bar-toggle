using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Relics;

namespace RelicBarToggle.RelicBarToggleCode.Patches;

[HarmonyPatch(typeof(NRelicInventory))]
internal static class RelicInventoryInputPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(NRelicInventory._Ready))]
    private static void ReadyPostfix(NRelicInventory __instance)
    {
        if (MainFile.IsRelicBarHidden)
        {
            __instance.HideImmediately();
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NRelicInventory._Input))]
    private static bool InputPrefix(NRelicInventory __instance, InputEvent inputEvent)
    {
        if (!inputEvent.IsActionPressed(MainFile.ToggleAction, allowEcho: false) || ShouldIgnoreInput(__instance, inputEvent))
        {
            return true;
        }

        MainFile.ToggleRelicBar(__instance);
        __instance.GetViewport().SetInputAsHandled();
        return false;
    }

    private static bool ShouldIgnoreInput(NRelicInventory inventory, InputEvent inputEvent)
    {
        if (inputEvent is InputEventKey { CtrlPressed: true } or InputEventKey { AltPressed: true } or InputEventKey { MetaPressed: true })
        {
            return true;
        }

        Control? focusedControl = inventory.GetViewport().GuiGetFocusOwner();
        return focusedControl is LineEdit or TextEdit;
    }
}
