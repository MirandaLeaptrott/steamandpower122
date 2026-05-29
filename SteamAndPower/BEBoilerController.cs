using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace SteamAndPower;

public class BEBoilerController : BlockEntity
{
	public float temperature;

	public float liquidContains;

	public float gasContains;

	private LiquidSystem LiquidSystem;

	public double? drainLastHours;

	public BEBoilerController()
	{
		LiquidSystem = new LiquidSystem(this);
		temperature = 0f;
		liquidContains = 0f;
		gasContains = 0f;
	}

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		RegisterDelayedCallback(delegate
		{
			ConnectLiquidSystem();
			LiquidSystem.UpdateState(liquidContains, temperature, gasContains);
			if (api.Side == EnumAppSide.Server)
			{
				RegisterGameTickListener(OnGameTick, 1000);
			}
			MarkDirty();
		}, (api.Side == EnumAppSide.Server) ? 100 : 300);
	}

	private void OnGameTick(float dt)
	{
		double currentHours = Api.World.Calendar.TotalHours;
		if (drainLastHours.HasValue)
		{
			float hours = (float)(currentHours - drainLastHours).Value;
			ClimateCondition tem = Api.World.BlockAccessor.GetClimateAt(Pos);
			LiquidSystem.SystemTemp.CallEvents(hours);
			LiquidSystem.Cool(tem.Temperature, hours);
			LiquidSystem.DrainEvents.CallEvents(hours);
			if (LiquidSystem.OverPressured())
			{
				((IServerWorldAccessor)Api.World).CreateExplosion(Pos, EnumBlastType.RockBlast, 4.0, 3.0);
				Api.World.BlockAccessor.BreakBlock(Pos, null);
			}
			MarkDirty(redrawOnClient: true);
		}
		drainLastHours = currentHours;
	}

	public override void OnBlockPlaced(ItemStack byItemStack = null)
	{
		base.OnBlockPlaced(byItemStack);
	}

	public void ConnectLiquidSystem()
	{
		BlockFacing facing = BlockFacing.FromCode(base.Block.Code.Path.Split('-')[^1]);
		BlockEntityBehaviorLiquidSystem liquidSystemBehavior = Api.World.BlockAccessor.GetBlockEntity(Pos.AddCopy(facing)).GetBehavior<BlockEntityBehaviorLiquidSystem>();
		Dictionary<int, BlockEntityBehaviorLiquidSystem> findRLiquidSystems = new Dictionary<int, BlockEntityBehaviorLiquidSystem>();
		Stack<BlockEntityBehaviorLiquidSystem> que = new Stack<BlockEntityBehaviorLiquidSystem>();
		findRLiquidSystems.TryAdd(liquidSystemBehavior.GetHashCode(), liquidSystemBehavior);
		que.Push(liquidSystemBehavior);
		float totalVolume = 0f;
		float totalSurfaceSize = 0f;
		while (que.Count > 0)
		{
			BlockEntityBehaviorLiquidSystem currentEntity = que.Pop();
			Dictionary<int, BlockEntityBehaviorLiquidSystem> nearEntitys = currentEntity.FindNear();
			totalVolume += currentEntity.volume;
			totalSurfaceSize += currentEntity.surfaceSize;
			HashSet<LiquidSystem> hashSet = (from x in nearEntitys
				select x.Value.GetLiquidSystem() into x
				where x != null
				select x).ToHashSet();
			hashSet.Remove(LiquidSystem);
			if (hashSet.Count() > 0)
			{
				Api.World.BlockAccessor.BreakBlock(currentEntity.Pos, null);
				continue;
			}
			foreach (KeyValuePair<int, BlockEntityBehaviorLiquidSystem> entity in nearEntitys.Except(findRLiquidSystems))
			{
				que.Push(entity.Value);
				findRLiquidSystems.TryAdd(entity.Key, entity.Value);
			}
		}
		List<BlockEntity> ar = findRLiquidSystems.Select((KeyValuePair<int, BlockEntityBehaviorLiquidSystem> item) => item.Value.Blockentity).ToList();
		LiquidSystem.UpdateConnections(ar);
		LiquidSystem.SetVolume(totalVolume);
		LiquidSystem.SetSurfaceSize(totalSurfaceSize);
	}

	public override void OnBlockRemoved()
	{
		base.OnBlockRemoved();
		foreach (BlockEntity connectedBlock in LiquidSystem.ConnectedBlocks)
		{
			connectedBlock.GetBehavior<BlockEntityBehaviorLiquidSystem>().ClearLiquidSystem();
		}
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		dsc.AppendLine(Lang.Get("connected-parts-in-system", LiquidSystem.Connections()));
		dsc.AppendLine(Lang.Get("boiler-water-contains", LiquidSystem.GetLiquidContainInLiters().ToString("0.00"), LiquidSystem.GetMaxVolumeInLiters().ToString("0.00")));
		dsc.AppendLine(Lang.Get("Temperature: {0}", LiquidSystem.temperature.ToString("0.00")));
		dsc.AppendLine(Lang.Get("boiler-steam-pressure", LiquidSystem.GetPressure().ToString("0.00")));
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
	{
		base.FromTreeAttributes(tree, worldForResolving);
		temperature = tree.GetFloat("temperature");
		liquidContains = tree.GetFloat("liquidContains");
		gasContains = tree.GetFloat("gasContains");
		drainLastHours = tree.TryGetDouble("drainLastHours");
		if (Api is ICoreClientAPI)
		{
			Api.World.BlockAccessor.MarkBlockDirty(Pos);
			LiquidSystem.UpdateState(liquidContains, temperature, gasContains);
		}
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		base.ToTreeAttributes(tree);
		tree.SetFloat("temperature", LiquidSystem.temperature);
		tree.SetFloat("liquidContains", LiquidSystem.liquidContains);
		tree.SetFloat("gasContains", LiquidSystem.gasContain);
		if (drainLastHours.HasValue)
		{
			tree.SetDouble("drainLastHours", drainLastHours.Value);
		}
	}

	public override void OnReceivedServerPacket(int packetid, byte[] data)
	{
		base.OnReceivedServerPacket(packetid, data);
	}

	public override void OnReceivedClientPacket(IPlayer fromPlayer, int packetid, byte[] data)
	{
		base.OnReceivedClientPacket(fromPlayer, packetid, data);
	}
}
