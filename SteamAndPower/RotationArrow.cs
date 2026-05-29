using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

public class RotationArrow : IRenderer, IDisposable, ITexPositionSource
{
	private MultiTextureMeshRef whiteRectangleRef;

	private ICoreClientAPI capi;

	private BEBRotationSystem behavior;

	private Matrixf mvMatrix = new Matrixf();

	private ContainerTextureSource tmpTextureSource;

	private AssetLocation textureLocation;

	public double RenderOrder => 0.5;

	public int RenderRange => 10;

	public Size2i AtlasSize => capi.BlockTextureAtlas.Size;

	public TextureAtlasPosition this[string textureCode]
	{
		get
		{
			AssetLocation texturePath = textureLocation.Clone();
			IAsset texAsset = capi.Assets.TryGet(texturePath);
			if (texAsset != null)
			{
				BitmapRef bmp = texAsset.ToBitmap(capi);
				capi.BlockTextureAtlas.GetOrInsertTexture(texturePath, out var _, out var _, () => bmp);
			}
			else
			{
				TextureAtlasPosition texpos = capi.BlockTextureAtlas.UnknownTexturePosition;
			}
			return capi.BlockTextureAtlas.Positions[10];
		}
	}

	public RotationArrow(ICoreClientAPI api, BEBRotationSystem behavior)
	{
		capi = api;
		this.behavior = behavior;
		textureLocation = new AssetLocation("steamandpower:textures/misc/arrow-blue.png");
		Shape shape = Shape.TryGet(api, "steamandpower:shapes/misc/arrow.json");
		tmpTextureSource = new ContainerTextureSource(api, new CompositeTexture(textureLocation));
		capi.Tesselator.TesselateShape("arrow", shape, out var rectangle, tmpTextureSource, null, 0, 0, 0);
		whiteRectangleRef = api.Render.UploadMultiTextureMesh(rectangle);
	}

	public void OnRenderFrame(float deltaTime, EnumRenderStage stage)
	{
		IClientPlayer player = capi.World.Player;
		int key = Convert.ToInt32(player.Entity.Controls.ShiftKey) | (Convert.ToInt32(player.Entity.Controls.CtrlKey) << 1);
		if (whiteRectangleRef != null && !whiteRectangleRef.Disposed && key != 3 && behavior.IsSelected())
		{
			IRenderAPI rpi = capi.Render;
			Vec3d camPos = capi.World.Player.Entity.CameraPos;
			Vec3f rotate = Vec3f.Zero;
			Vec3f delta = Vec3f.Zero;
			float halfCube = 0.5f;
			switch (key)
			{
			case 0:
				rotate.Set(0f, 180f, 90f);
				delta.Set(halfCube, 0f, 0f - halfCube);
				break;
			case 1:
				rotate.Set(0f, 90f, 0f);
				delta.Set(0f - halfCube, 0f, halfCube);
				break;
			case 2:
				rotate.Set(90f, 0f, 0f);
				delta.Set(halfCube, 0f, 0f - halfCube);
				break;
			}
			rpi.GlDisableCullFace();
			rpi.GlToggleBlend(blend: true);
			BlockPos pos = behavior.Pos;
			IStandardShaderProgram standardShaderProgram = rpi.PreparedStandardShader(pos.X, pos.Y, pos.Z);
			standardShaderProgram.Tex2D = capi.ItemTextureAtlas.AtlasTextures[0].TextureId;
			standardShaderProgram.ExtraGlow = 30;
			standardShaderProgram.ModelMatrix = mvMatrix.Identity().Translate((double)pos.X - camPos.X, (double)pos.Y - camPos.Y, (double)pos.Z - camPos.Z).RotateDeg(rotate)
				.Translate(delta)
				.Values;
			standardShaderProgram.ViewMatrix = rpi.CameraMatrixOriginf;
			standardShaderProgram.ProjectionMatrix = rpi.CurrentProjectionMatrix;
			rpi.RenderMultiTextureMesh(whiteRectangleRef, "tex");
			standardShaderProgram.Stop();
		}
	}

	public void Dispose()
	{
		capi.Event.UnregisterRenderer(this, EnumRenderStage.Opaque);
		whiteRectangleRef.Dispose();
	}
}
