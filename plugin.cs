using BepInEx;
using UnityEngine;

namespace SilkHUD
{
    [BepInPlugin(
        "org.silkhud.togglehud",
        "SilkHUD",
        "0.1.0"
    )]

    public class Plugin : BaseUnityPlugin
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Joystick1Button8))
            {
                HudGlobalHide.IsHidden = !HudGlobalHide.IsHidden;
            }
        }
    }
}