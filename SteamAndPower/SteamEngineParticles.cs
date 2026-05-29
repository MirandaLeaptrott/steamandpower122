using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class SteamEngineParticles
{
	private static SimpleParticleProperties particles;

	static SteamEngineParticles()
	{
		particles = new SimpleParticleProperties(1f, 1f, ColorUtil.ToRgba(150, 230, 230, 230), new Vec3d(), new Vec3d(1.0, 0.0, 1.0), new Vec3f(-1f / 32f, 1.1f, -1f / 32f), new Vec3f(1f / 32f, 0.1f, 1f / 32f), 2f, -1f / 160f, 0.2f, 1f, EnumParticleModel.Quad)
		{
			SizeEvolve = new EvolvingNatFloat(EnumTransformFunction.LINEAR, -0.25f),
			WindAffected = true,
			WindAffectednes = 1f
		};
		particles.AddPos.Set(1.0, 0.0, 1.0);
	}

	public static void SpawnParticles(ICoreAPI api, Vec3d pos)
	{
		particles.MinQuantity = 0.25f;
		particles.OpacityEvolve = EvolvingNatFloat.create(EnumTransformFunction.QUADRATIC, -15f);
		particles.AddQuantity = 10f;
		particles.MinPos.Set(pos.X, pos.Y + 0.5, pos.Z);
		particles.AddPos.Set(1.0, 0.0, 1.0);
		api.World.SpawnParticles(particles);
	}
}
