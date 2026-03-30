using System;
using HarmonyLib;
using MapGeneration;

namespace FixMap;

[HarmonyPatch(typeof(RoomLightController), nameof(RoomLightController.IsInDarkenedRoom),
    new Type[] { typeof(RoomIdentifier), typeof(UnityEngine.Vector3) })]
public class IsInDarkenedRoomPatch
{
    static bool Prefix(RoomIdentifier rid, ref bool __result)
    {
        if (rid == null || rid.LightControllers == null)
        {
            __result = false;
            return false;
        }
        return true;
    }
}