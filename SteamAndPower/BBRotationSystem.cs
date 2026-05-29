using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace SteamAndPower;

public class BBRotationSystem : StrongBlockBehavior
{
	private static List<ItemStack> wrenchItems = new List<ItemStack>();

	public BBRotationSystem(Block block)
		: base(block)
	{
	}

	public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer, ref EnumHandling handling)
	{
		handling = EnumHandling.PassThrough;
		if (wrenchItems.Count == 0)
		{
			Item[] array = world.SearchItems(new AssetLocation("steamandpower:gaswrench-*"));
			foreach (Item item in array)
			{
				wrenchItems.Add(new ItemStack(item));
			}
		}
		bool flag = true;
		if (world.Claims != null && world is IClientWorldAccessor { Player: { } player } clientWorldAccessor && player.WorldData.CurrentGameMode == EnumGameMode.Survival && world.Claims.TestAccess(clientWorldAccessor.Player, selection.Position, EnumBlockAccessFlags.BuildOrBreak) != EnumWorldAccessResponse.Granted)
		{
			flag = false;
		}
		if (wrenchItems.Count > 0 && flag)
		{
			return new WorldInteraction[3]
			{
				new WorldInteraction
				{
					ActionLangCode = "Rotate-x",
					Itemstacks = wrenchItems.ToArray(),
					MouseButton = EnumMouseButton.Right
				},
				new WorldInteraction
				{
					ActionLangCode = "Rotate-y",
					Itemstacks = wrenchItems.ToArray(),
					MouseButton = EnumMouseButton.Right,
					HotKeyCode = "shift"
				},
				new WorldInteraction
				{
					ActionLangCode = "Rotate-z",
					Itemstacks = wrenchItems.ToArray(),
					MouseButton = EnumMouseButton.Right,
					HotKeyCode = "ctrl"
				}
			};
		}
		return new WorldInteraction[0];
	}
}
