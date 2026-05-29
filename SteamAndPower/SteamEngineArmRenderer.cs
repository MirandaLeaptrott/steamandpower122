using System;
using Vintagestory.API.Client;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class SteamEngineArmRenderer : BaseSteamEngineWheal, IRenderer, IDisposable
{
	public SteamEngineArmRenderer(ICoreClientAPI api, BlockPos pos, MeshData mesh, BlockEntityBehaviorSteamEngineWheal flywheel)
		: base(api, pos, mesh, flywheel)
	{
	}

	public new void OnRenderFrame(float deltaTime, EnumRenderStage stage)
	{
		if (meshRef != null && ShouldRender())
		{
			IRenderAPI rpi = api.Render;
			Vec3d camPos = api.World.Player.Entity.CameraPos;
			rpi.GlDisableCullFace();
			rpi.GlToggleBlend(blend: true);
			IStandardShaderProgram standardShaderProgram = rpi.PreparedStandardShader(pos.X, pos.Y, pos.Z);
			standardShaderProgram.Tex2D = api.ItemTextureAtlas.AtlasTextures[0].TextureId;
			float delta = 0.0625f;
			double num = delta * 6f;
			double translateCos = num * Math.Cos(engineWheal.AngleRad);
			double yTranslate = num * Math.Sin(engineWheal.AngleRad) * (double)base.AngelModifiers[1];
			standardShaderProgram.ModelMatrix = ModelMat.Identity().Translate((double)pos.X - camPos.X, (double)pos.Y - camPos.Y, (double)pos.Z - camPos.Z).RotateYDeg(base.SideRotationModifier)
				.Translate(base.OrientationModifiers[0] * (double)delta, 0.0, base.OrientationModifiers[1] * (double)delta)
				.Translate(delta * 8f, delta * 8f, (0f - delta) * 7.5f)
				.Translate(translateCos * (double)base.AngelModifiers[0], yTranslate, 0.0)
				.RotateZ((float)Math.Asin(yTranslate / (double)(delta * 14f)))
				.Values;
			standardShaderProgram.ViewMatrix = rpi.CameraMatrixOriginf;
			standardShaderProgram.ProjectionMatrix = rpi.CurrentProjectionMatrix;
			rpi.RenderMesh(meshRef);
			standardShaderProgram.Stop();
		}
	}
}
