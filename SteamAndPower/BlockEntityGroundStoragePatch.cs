using HarmonyLib;
using Vintagestory.GameContent;

namespace SteamAndPower;

[HarmonyPatch(typeof(BlockEntityGroundStorage))]
[HarmonyPatch("UpdateBurningState")]
public class BlockEntityGroundStoragePatch
{
	public static void Postfix(ref BlockEntityGroundStorage __instance)
	{
		if (__instance.IsBurning)
		{
			__instance.Api.World.BlockAccessor.GetBlockEntity<BoilerBlockEntity>(__instance.Pos.UpCopy())?.RegisterBoilEvent();
		}
	}
}
