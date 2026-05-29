using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class PipeLeakParticles
{
	private static SimpleParticleProperties particles;

	static PipeLeakParticles()
	{
		particles = new SimpleParticleProperties(1f, 1f, ColorUtil.ToRgba(150, 230, 230, 230), new Vec3d(), new Vec3d(), new Vec3f(-1f / 32f, 1.1f, -1f / 32f), new Vec3f(1f / 32f, 0.1f, 1f / 32f), 2f, -1f / 160f, 0.2f, 1f, EnumParticleModel.Quad)
		{
			SizeEvolve = new EvolvingNatFloat(EnumTransformFunction.LINEAR, -0.25f),
			OpacityEvolve = EvolvingNatFloat.create(EnumTransformFunction.QUADRATIC, -15f),
			MinQuantity = 1f,
			AddQuantity = 3f
		};
	}

	public static void SpawnParticles(ICoreAPI api, Vec3d pos)
	{
		particles.MinPos.Set(pos.AddCopy(-0.125, -0.125, -0.125));
		particles.AddPos.Set(0.25, 0.25, 0.25);
		api.World.SpawnParticles(particles);
	}
}
