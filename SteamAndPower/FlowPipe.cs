using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class FlowPipe : Pipe
{
	private static List<ItemStack> wrenchItems = new List<ItemStack>();

	public override void OnLoaded(ICoreAPI api)
	{
		base.OnLoaded(api);
		if (wrenchItems.Count == 0)
		{
			Item[] array = api.World.SearchItems(new AssetLocation("steamandpower:gaswrench-*"));
			foreach (Item item in array)
			{
				wrenchItems.Add(new ItemStack(item));
			}
		}
	}

	public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer)
	{
		return new WorldInteraction[1]
		{
			new WorldInteraction
			{
				ActionLangCode = "blockhelp-valve-rightclick",
				MouseButton = EnumMouseButton.Right
			}
		}.Append(base.GetPlacedBlockInteractionHelp(world, selection, forPlayer));
	}

	public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
	{
		if (blockSel != null && !world.Claims.TryAccess(byPlayer, blockSel.Position, EnumBlockAccessFlags.Use))
		{
			return false;
		}
		if (byPlayer.InventoryManager.ActiveHotbarSlot.Empty || !wrenchItems.Any((ItemStack item) => item.Id == byPlayer.InventoryManager.ActiveHotbarSlot.Itemstack.Id))
		{
			BlockPos pos = blockSel.Position;
			if (Variant["state"] == "close")
			{
				world.BlockAccessor.ExchangeBlock(world.GetBlock(CodeWithVariant("state", "open")).Id, pos);
				world.PlaySoundAt(new AssetLocation("sounds/block/cokeovendoor-open"), (double)pos.X + 0.5, (double)pos.Y + 0.5, (double)pos.Z + 0.5, byPlayer);
			}
			else
			{
				world.BlockAccessor.ExchangeBlock(world.GetBlock(CodeWithVariant("state", "close")).Id, pos);
				world.PlaySoundAt(new AssetLocation("sounds/block/cokeovendoor-close"), (double)pos.X + 0.5, (double)pos.Y + 0.5, (double)pos.Z + 0.5, byPlayer);
			}
			return true;
		}
		return base.OnBlockInteractStart(world, byPlayer, blockSel);
	}
}
