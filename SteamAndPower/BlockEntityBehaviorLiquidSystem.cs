using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class BlockEntityBehaviorLiquidSystem : BlockEntityBehavior, IRotationSource
{
	private class ConfigurationProperties
	{
		public float volume { get; set; }

		public float surfaceSize { get; set; }
	}

	private bool isDeleting;

	private LiquidSystem LiquidSystem;

	public float volume;

	public float surfaceSize;

	private string[] _connectionFaces;

	public string[] ConnectionFaces
	{
		get
		{
			if (_connectionFaces == null)
			{
				return base.Block.Attributes["connectFaces"].AsArray(new string[0], null);
			}
			return _connectionFaces;
		}
		set
		{
			_connectionFaces = value;
		}
	}

	public BlockEntityBehaviorLiquidSystem(BlockEntity blockentity)
		: base(blockentity)
	{
	}

	public override void Initialize(ICoreAPI api, JsonObject properties)
	{
		base.Initialize(api, properties);
		volume = properties.AsObject<ConfigurationProperties>().volume;
		surfaceSize = properties.AsObject<ConfigurationProperties>().surfaceSize;
	}

	public LiquidSystem GetLiquidSystem()
	{
		return LiquidSystem;
	}

	public bool HaveLiquidSystem()
	{
		return LiquidSystem != null;
	}

	public void LiquidSystemTopologyChange(ref LiquidSystem system)
	{
		if (Api.Side == EnumAppSide.Server && Blockentity is IEntityLiquidSystem EntityLiquid)
		{
			EntityLiquid.OnSystemTopologyChange(LiquidSystem);
		}
	}

	public void SetLiquidSystem(ref LiquidSystem system)
	{
		LiquidSystem = system;
		if (Api.Side == EnumAppSide.Server && Blockentity is IEntityLiquidSystem EntityLiquid)
		{
			EntityLiquid.OnSystemConnected(LiquidSystem);
		}
	}

	public void ClearLiquidSystem()
	{
		if (Api.Side == EnumAppSide.Server && Blockentity is IEntityLiquidSystem EntityLiquid)
		{
			EntityLiquid.OnSystemDisConnected(LiquidSystem);
		}
		LiquidSystem = null;
	}

	public override void OnBlockPlaced(ItemStack byItemStack = null)
	{
		base.OnBlockPlaced(byItemStack);
		LiquidSystem[] systems = FindNearSystems();
		if (systems.Length != 0)
		{
			systems[0].BoilerController.ConnectLiquidSystem();
		}
	}

	public override void OnBlockBroken(IPlayer byPlayer = null)
	{
		base.OnBlockBroken(byPlayer);
		isDeleting = true;
		if (Api.Side == EnumAppSide.Server && Blockentity is IEntityLiquidSystem EntityLiquid && HaveLiquidSystem())
		{
			EntityLiquid.OnRemove(LiquidSystem);
		}
		RemoveFromLiquidSystem();
	}

	public void RemoveFromLiquidSystem()
	{
		if (LiquidSystem != null)
		{
			LiquidSystem.BoilerController.ConnectLiquidSystem();
		}
	}

	public Dictionary<int, BlockEntity> FindNearestSameSystem()
	{
		return new Dictionary<int, BlockEntity>();
	}

	public Dictionary<int, BlockEntityBehaviorLiquidSystem> FindNear(bool skipLeaks = false)
	{
		BlockFacing[] Faces = GetConnectFaces();
		Dictionary<int, BlockEntityBehaviorLiquidSystem> allSystems = new Dictionary<int, BlockEntityBehaviorLiquidSystem>();
		List<BlockFacing> LeakFaces = new List<BlockFacing>();
		for (int i = 0; i < Faces.Length; i++)
		{
			BlockPos pos = base.Pos.AddCopy(Faces[i]);
			BlockEntity entity = Api.World.BlockAccessor.GetBlockEntity(pos);
			if (entity != null)
			{
				BlockEntityBehaviorLiquidSystem behaivor = entity.GetBehavior<BlockEntityBehaviorLiquidSystem>();
				if (behaivor != null && !behaivor.isDeleting && behaivor.HaveConnector(Faces[i].Opposite))
				{
					allSystems.TryAdd(behaivor.GetHashCode(), behaivor);
				}
				else
				{
					LeakFaces.Add(Faces[i]);
				}
			}
			else
			{
				LeakFaces.Add(Faces[i]);
			}
		}
		if (Blockentity is ILeakeable Leakableentity && !skipLeaks)
		{
			Leakableentity.SetLeakedFaces(LeakFaces.ToArray());
		}
		return allSystems;
	}

	public LiquidSystem[] FindNearSystems()
	{
		return (from x in FindNear(skipLeaks: true)
			select x.Value.LiquidSystem into x
			where x != null
			select x).ToArray();
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		if (LiquidSystem != null)
		{
			dsc.AppendLine(Lang.Get("system-connected"));
		}
		else
		{
			dsc.AppendLine(Lang.Get("system-not-connected"));
		}
		if (Api is ICoreClientAPI && (Api as ICoreClientAPI).Settings.Bool.Get("developerMode", defaultValue: false))
		{
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, dsc);
			handler.AppendLiteral("Faces ");
			handler.AppendFormatted(string.Join(",", ConnectionFaces));
			dsc.AppendLine(ref handler);
		}
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
	{
		base.FromTreeAttributes(tree, worldAccessForResolve);
		byte[] savedConnectFaces = tree.GetBytes("connectFaces");
		if (savedConnectFaces != null)
		{
			ConnectionFaces = SerializerUtil.Deserialize<string[]>(savedConnectFaces);
		}
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		base.ToTreeAttributes(tree);
		tree.SetBytes("connectFaces", SerializerUtil.Serialize(ConnectionFaces));
	}

	public BlockFacing[] GetConnectFaces(bool skipFlowControlCheck = false)
	{
		Block block = Api.World.BlockAccessor.GetBlock(Blockentity.Pos);
		IFlowControl entity = Api.World.BlockAccessor.GetBlockEntity(Blockentity.Pos) as IFlowControl;
		block.GetAttributes(Api.World.BlockAccessor, Blockentity.Pos);
		BlockFacing[] FacesList = ConnectionFaces.Select(BlockFacing.FromFirstLetter).ToArray();
		if (entity != null && !skipFlowControlCheck)
		{
			FacesList = entity.CheckFlowControl(FacesList);
		}
		return FacesList;
	}

	public bool HaveConnector(BlockFacing face)
	{
		return GetConnectFaces(skipFlowControlCheck: true).Contains(face);
	}

	public void OnRotate(Vec3f rotation)
	{
		ConnectionFaces = (from x in base.Block.Attributes["connectFaces"].AsArray(new string[0], null)
			select BlockFacing.FromFirstLetter(x).FaceWhenRotatedBy(rotation.X, rotation.Y, rotation.Z).Code[0].ToString()).ToArray();
		if (LiquidSystem != null)
		{
			LiquidSystem.BoilerController.ConnectLiquidSystem();
			return;
		}
		LiquidSystem[] systems = FindNearSystems();
		if (systems.Length != 0)
		{
			systems[0].BoilerController.ConnectLiquidSystem();
		}
	}
}
