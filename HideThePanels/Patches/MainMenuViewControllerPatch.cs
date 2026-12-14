using System.Collections.Generic;
using HarmonyLib;
using HideThePanels.Configuration;
using UnityEngine;

namespace HideThePanels.Patches;

[HarmonyPatch]
internal static class MainMenuViewControllerPatch
{
    private static PluginConfig Config => PluginConfig.Instance;
    private static readonly HashSet<GameObject> HiddenByUs = new();
    
    [HarmonyPatch(typeof(MainMenuViewController), "DidActivate")]
    [HarmonyPriority(Priority.First)]
    // ReSharper disable once InconsistentNaming
    internal static void Postfix(MainMenuViewController __instance)
    {
        HiddenByUs.RemoveWhere(go => go == null);

        SetShown(__instance._musicPackPromoBanner.gameObject, Config.MusicPackPromoBanner);
        SetShown(__instance._multiplayerButton.gameObject, Config.OnlineButton);
        SetShown(__instance._campaignButton.gameObject, Config.CampaignButton);
        SetShown(__instance._partyButton.gameObject, Config.PartyButton);
        SetShown(__instance._howToPlayButton.gameObject, Config.HelpButton);
        SetShown(__instance._beatmapEditorButton.gameObject, Config.EditorButton);
    }

    private static void SetShown(GameObject go, bool shown)
    {
        if (!shown)
        {
            if (!go.activeSelf)
            {
                return;
            }

            go.SetActive(false);
            HiddenByUs.Add(go);
        }
        else if (HiddenByUs.Remove(go))
        {
            go.SetActive(true);
        }
    }
}