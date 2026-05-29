using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class WaterPipeParticles
{
	private static SimpleParticleProperties particles;

	static WaterPipeParticles()
	{
		particles = new SimpleParticleProperties(1f, 1f, -1, new Vec3d(), new Vec3d(), new Vec3f(-1.5f, 0f, -1.5f), new Vec3f(1.5f, 1.5f, 1.5f), 1f, 1f, 0.33f, 0.75f)
		{
			AddPos = new Vec3d(0.0625, 0.0, 0.0625),
			SizeEvolve = new EvolvingNatFloat(EnumTransformFunction.LINEAR, -1f),
			ClimateColorMap = "climateWaterTint",
			AddQuantity = 50f
		};
	}

	public static void SpawnParticles(ICoreAPI api, Vec3d pos)
	{
		particles.MinPos = pos.Add(-0.0625, 0.0625, -0.0625);
		api.World.SpawnParticles(particles);
	}
}
