using System;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;
using Vintagestory.GameContent.Mechanics;

namespace SteamAndPower;

public class BlockEntityBehaviorSteamEngineWheal : BEBehaviorMPRotor
{
	private SteamEngineArmRenderer rendererArm;

	private SteamEnginePistonRenderer rendererPiston;

	private AssetLocation sound;

	private float EnginePower;

	protected override AssetLocation Sound => null;

	protected override float Resistance => 0.3f;

	protected override double AccelerationFactor => 1.0;

	protected override float TargetSpeed => 1.5f * EnginePower;

	protected override float TorqueFactor => 1.1f * EnginePower;

	public EngineConnectionSide connectionSide { get; set; } = EngineConnectionSide.NotConnected;

	public override float AngleRad
	{
		get
		{
			if (sound != null)
			{
				MechanicalNetwork mechanicalNetwork = network;
				if (IsEngineConnected() && mechanicalNetwork != null && mechanicalNetwork.Speed > 0f && (double)Api.World.ElapsedMilliseconds - lastMsAngle > (double)(500f / network.Speed) && Api.Side == EnumAppSide.Client && base.AngleRad <= 0.2f)
				{
					Api.World.PlaySoundAt(sound, (double)Position.X + 0.5, (double)Position.Y + 0.5, (double)Position.Z + 0.5, null, randomizePitch: true, 16f, 0.05f);
					int index = (int)(ownFacing.Index + connectionSide) % 4;
					SteamEngineParticles.SpawnParticles(Api, base.Pos.AddCopy(BlockFacing.HORIZONTALS[index], 2).ToVec3d());
					lastMsAngle = Api.World.ElapsedMilliseconds;
				}
			}
			return base.AngleRad;
		}
	}

	public BlockEntityBehaviorSteamEngineWheal(BlockEntity blockentity)
		: base(blockentity)
	{
		OutFacingForNetworkDiscovery = ownFacing;
		EnginePower = 0f;
	}

	public override void Initialize(ICoreAPI api, JsonObject properties)
	{
		base.Initialize(api, properties);
		sound = new AssetLocation("steamandpower:sounds/effect/steam/engine1");
		if (api.Side == EnumAppSide.Client)
		{
			rendererArm = new SteamEngineArmRenderer(api as ICoreClientAPI, Blockentity.Pos, GetArmMesh(), this);
			(api as ICoreClientAPI).Event.RegisterRenderer(rendererArm, EnumRenderStage.Opaque, "stemengarm");
			rendererPiston = new SteamEnginePistonRenderer(api as ICoreClientAPI, Blockentity.Pos, GetPistonMesh(), this);
			(api as ICoreClientAPI).Event.RegisterRenderer(rendererPiston, EnumRenderStage.Opaque, "stemengpiston");
		}
	}

	public void SetEnginePower(float power)
	{
		EnginePower = power;
	}

	private MeshData GetArmMesh()
	{
		string variant = base.Block.Variant.Get("metal", "copper");
		Item item = Api.World.GetItem(new AssetLocation("steamandpower:steamenginearm-" + variant));
		if (item.ItemId == 0)
		{
			return null;
		}
		((ICoreClientAPI)Api).Tesselator.TesselateShape(item, Vintagestory.API.Common.Shape.TryGet(Api, "steamandpower:shapes/block/steam-engine-piston-part.json"), out var mesh, new Vec3f(0f, 90f, 0f));
		return mesh;
	}

	private MeshData GetPistonMesh()
	{
		string variant = base.Block.Variant.Get("metal", "copper");
		Item item = Api.World.GetItem(new AssetLocation("steamandpower:steamenginepiston-" + variant));
		if (item.ItemId == 0)
		{
			return null;
		}
		((ICoreClientAPI)Api).Tesselator.TesselateShape(item, Vintagestory.API.Common.Shape.TryGet(Api, "steamandpower:shapes/block/steam-engine-piston.json"), out var mesh, new Vec3f(0f, 90f, 0f));
		return mesh;
	}

	public void SetAttachedFace(BlockFacing face = null)
	{
		if (face != null)
		{
			connectionSide = GetConnectionSideByFace(face);
		}
		else
		{
			connectionSide = EngineConnectionSide.NotConnected;
		}
		Blockentity.MarkDirty(redrawOnClient: true);
	}

	public EngineConnectionSide GetConnectionSideByFace(BlockFacing face)
	{
		string leftFace = Blockentity.Block.Attributes["engineLeftFacing"].AsString();
		if (face.Code == leftFace)
		{
			return EngineConnectionSide.Left;
		}
		return EngineConnectionSide.Right;
	}

	public bool IsEngineConnected()
	{
		return connectionSide != EngineConnectionSide.NotConnected;
	}

	public bool IsEngineConnected(BlockFacing face)
	{
		if (connectionSide != EngineConnectionSide.NotConnected)
		{
			return connectionSide != GetConnectionSideByFace(face);
		}
		return false;
	}

	public override void OnBlockRemoved()
	{
		UnloadRenders();
		base.OnBlockRemoved();
	}

	public override void OnBlockUnloaded()
	{
		UnloadRenders();
		base.OnBlockUnloaded();
	}

	public void UnloadRenders()
	{
		rendererArm?.Dispose();
		rendererArm = null;
		rendererPiston?.Dispose();
		rendererPiston = null;
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		base.ToTreeAttributes(tree);
		tree.SetFloat("EnginePower", EnginePower);
		tree.SetInt("connectionSide", (int)connectionSide);
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
	{
		base.FromTreeAttributes(tree, worldAccessForResolve);
		EnginePower = tree.GetFloat("EnginePower");
		int enumVal = tree.GetInt("connectionSide", -1);
		if (Enum.IsDefined(typeof(EngineConnectionSide), enumVal))
		{
			connectionSide = (EngineConnectionSide)enumVal;
		}
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder sb)
	{
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, sb);
		handler.AppendLiteral("Engine Power: ");
		handler.AppendFormatted(EnginePower);
		sb.AppendLine(ref handler);
		sb.AppendLine(string.Join(", ", base.Block.Variant.Values.Select((string i) => i.ToString()).ToArray()));
	}
}
