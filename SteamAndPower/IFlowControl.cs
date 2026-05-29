using Vintagestory.API.MathTools;

namespace SteamAndPower;

public interface IFlowControl
{
	BlockFacing[] CheckFlowControl(BlockFacing[] allFaces);
}
