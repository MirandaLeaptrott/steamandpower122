namespace SteamAndPower;

public interface IBoilerHeatSource
{
	float GetTemperature();

	bool IsBurning();
}
