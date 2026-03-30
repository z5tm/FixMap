using HarmonyLib;
using MapGeneration;

namespace FixMap;

[HarmonyPatch(typeof(RoomUtils), nameof(RoomUtils.GetCurrentZone))]
public class ActualPatch
{
    static bool Prefix(ReferenceHub? hub, ref FacilityZone __result)    
    {
        if (hub == null)
        {
            __result = FacilityZone.None;
            return false;
        }
        return true;
    }
}