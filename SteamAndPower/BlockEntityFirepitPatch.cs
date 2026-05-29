using HarmonyLib;
using Vintagestory.GameContent;

namespace SteamAndPower;

[HarmonyPatch(typeof(BlockEntityFirepit))]
[HarmonyPatch("setBlockState")]
public class BlockEntityFirepitPatch
{
	public static void Postfix(ref BlockEntityFirepit __instance)
	{
		if (__instance.IsBurning)
		{
			__instance.Api.World.BlockAccessor.GetBlockEntity<BoilerBlockEntity>(__instance.Pos.UpCopy())?.RegisterBoilEvent();
		}
	}
}
