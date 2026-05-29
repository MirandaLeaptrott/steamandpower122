namespace SteamAndPower;

public interface IEntityLiquidSystem
{
	void OnSystemConnected(LiquidSystem LSystem);

	void OnSystemDisConnected(LiquidSystem LSystem);

	void OnRemove(LiquidSystem LSystem);

	void OnSystemTopologyChange(LiquidSystem LSystem)
	{
	}
}
