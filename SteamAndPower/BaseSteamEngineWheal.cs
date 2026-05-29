using System;
using Vintagestory.API.Client;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal abstract class BaseSteamEngineWheal : IRenderer, IDisposable
{
	protected Matrixf ModelMat = new Matrixf();

	protected ICoreClientAPI api;

	protected BlockPos pos;

	protected MeshRef meshRef;

	protected BlockEntityBehaviorSteamEngineWheal engineWheal;

	protected int[] _angelModifiers = new int[2];

	protected double[] _orientationModifiers = new double[2];

	private float _sideRotationModifier;

	protected int[] AngelModifiers
	{
		get
		{
			if (engineWheal.connectionSide == EngineConnectionSide.Right)
			{
				return new int[2]
				{
					_angelModifiers[0] * -1,
					_angelModifiers[1]
				};
			}
			return _angelModifiers;
		}
		set
		{
			_angelModifiers = value;
		}
	}

	protected double[] OrientationModifiers
	{
		get
		{
			if (engineWheal.connectionSide == EngineConnectionSide.Right)
			{
				return new double[2]
				{
					Math.Abs(_orientationModifiers[0]) - 16.0,
					Math.Abs(_orientationModifiers[1]) - 16.0
				};
			}
			return _orientationModifiers;
		}
		set
		{
			_orientationModifiers = value;
		}
	}

	protected float SideRotationModifier
	{
		get
		{
			if (engineWheal.connectionSide == EngineConnectionSide.Right)
			{
				return (_sideRotationModifier + 180f) % 360f;
			}
			return _sideRotationModifier;
		}
		set
		{
			_sideRotationModifier = value;
		}
	}

	public double RenderOrder => 0.5;

	public int RenderRange => 24;

	public BaseSteamEngineWheal(ICoreClientAPI api, BlockPos pos, MeshData mesh, BlockEntityBehaviorSteamEngineWheal engineWheal)
	{
		this.api = api;
		this.pos = pos;
		this.engineWheal = engineWheal;
		meshRef = api.Render.UploadMesh(mesh);
		switch (api.World.BlockAccessor.GetBlock(pos).Variant["side"])
		{
		case "north":
			AngelModifiers = new int[2] { 1, -1 };
			OrientationModifiers = new double[2];
			break;
		case "south":
			AngelModifiers = new int[2] { 1, 1 };
			SideRotationModifier = 180f;
			OrientationModifiers = new double[2] { -16.0, -16.0 };
			break;
		case "west":
			AngelModifiers = new int[2] { 1, -1 };
			SideRotationModifier = 90f;
			OrientationModifiers = new double[2] { -16.0, 0.0 };
			break;
		case "east":
			AngelModifiers = new int[2] { 1, 1 };
			SideRotationModifier = 270f;
			OrientationModifiers = new double[2] { 0.0, -16.0 };
			break;
		}
	}

	public void Dispose()
	{
		api.Event.UnregisterRenderer(this, EnumRenderStage.Opaque);
		meshRef.Dispose();
	}

	public virtual void OnRenderFrame(float deltaTime, EnumRenderStage stage)
	{
	}

	public bool ShouldRender()
	{
		return engineWheal.IsEngineConnected();
	}
}
