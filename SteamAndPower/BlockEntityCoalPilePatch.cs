using HarmonyLib;
using Vintagestory.GameContent;

namespace SteamAndPower;

[HarmonyPatch(typeof(BlockEntityCoalPile))]
[HarmonyPatch("updateBurningState")]
public class BlockEntityCoalPilePatch
{
	public static void Postfix(ref BlockEntityCoalPile __instance)
	{
		if (__instance.IsBurning)
		{
			__instance.Api.World.BlockAccessor.GetBlockEntity<BoilerBlockEntity>(__instance.Pos.UpCopy())?.RegisterBoilEvent();
		}
	}
}
