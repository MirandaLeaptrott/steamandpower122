using HarmonyLib;
using Vintagestory.API.Common;

namespace SteamAndPower;

public class SteamAndPowerModSystem : ModSystem
{
	public Harmony harmony;

	public override void Start(ICoreAPI api)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		base.Start(api);
		if (!Harmony.HasAnyPatches(base.Mod.Info.ModID))
		{
			harmony = new Harmony(base.Mod.Info.ModID);
			harmony.PatchAll();
		}
		api.RegisterBlockClass("boiler", typeof(Boiler));
		api.RegisterBlockClass("Pipe", typeof(Pipe));
		api.RegisterBlockClass("FlowPipe", typeof(FlowPipe));
		api.RegisterBlockClass("BoilerController", typeof(BoilerController));
		api.RegisterBlockClass("BlockSteamEngineWheal", typeof(BlockSteamEngineWheal));
		api.RegisterBlockClass("WaterLoader", typeof(WaterLoader));
		api.RegisterBlockClass("SteamEngine", typeof(SteamEngine));
		api.RegisterBlockEntityClass("boilerEntity", typeof(BoilerBlockEntity));
		api.RegisterBlockEntityClass("BEBoilerController", typeof(BEBoilerController));
		api.RegisterBlockEntityClass("BEPipe", typeof(BEPipe));
		api.RegisterBlockEntityClass("BEFlowControlPipe", typeof(BEFlowControlPipe));
		api.RegisterBlockEntityClass("BESafetyValve", typeof(BESafetyValve));
		api.RegisterBlockEntityClass("BEFake", typeof(BlockEntityFake));
		api.RegisterBlockEntityClass("BESteamEngine", typeof(BlockEntitySteamEngine));
		api.RegisterBlockEntityClass("BEWaterLoader", typeof(BEWaterLoader));
		api.RegisterBlockEntityBehaviorClass("LiquidSystem", typeof(BlockEntityBehaviorLiquidSystem));
		api.RegisterBlockEntityBehaviorClass("SteamEngineWheal", typeof(BlockEntityBehaviorSteamEngineWheal));
		api.RegisterBlockEntityBehaviorClass("BEBCoalPileHeatSource", typeof(BEBCoalPileHeatSource));
		api.RegisterBlockEntityBehaviorClass("BEBFirePitHeatSource", typeof(BEBFirePitHeatSource));
		api.RegisterBlockEntityBehaviorClass("BEBGroundStorageHeatSource", typeof(BEBGroundStorageHeatSource));
		api.RegisterBlockEntityBehaviorClass("BEBRotationSystem", typeof(BEBRotationSystem));
		api.RegisterBlockBehaviorClass("BBRotationSystem", typeof(BBRotationSystem));
		api.RegisterItemClass("ItemGasWrench", typeof(ItemGasWrench));
	}

	public override void Dispose()
	{
		Harmony obj = harmony;
		if (obj != null)
		{
			obj.UnpatchAll(base.Mod.Info.ModID);
		}
	}
}
