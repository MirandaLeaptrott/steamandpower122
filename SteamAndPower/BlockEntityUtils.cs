using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;

namespace SteamAndPower;

public static class BlockEntityUtils
{
	public static List<T> GetBehaviors<T>(BlockEntity blockEntity)
	{
		return blockEntity.Behaviors.Where((BlockEntityBehavior x) => x is T).Cast<T>().ToList();
	}
}
