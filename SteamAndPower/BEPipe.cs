using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

public class BEPipe : BlockEntity, ILeakeable, IEntityLiquidSystem
{
	private float steamVolumeUse = 16.8f;

	private float waterVolumeLeak = 0.05f;

	private SoundLoopUtils steamSound;

	private SoundLoopUtils liquidSound;

	protected BlockEntityBehaviorLiquidSystem LiquidSystemBehavior;

	private long listenerId;

	private bool _IsSteamLeaked;

	private bool _IsLiquidLeaked;

	private BlockFacing[] LeakFaces { get; set; } = new BlockFacing[0];

	public bool IsSteamLeaked
	{
		get
		{
			return _IsSteamLeaked;
		}
		set
		{
			if (_IsSteamLeaked != value)
			{
				MarkDirty();
				_IsSteamLeaked = value;
			}
		}
	}

	public bool IsLiquidLeaked
	{
		get
		{
			return _IsLiquidLeaked;
		}
		set
		{
			if (_IsLiquidLeaked != value)
			{
				MarkDirty();
				_IsLiquidLeaked = value;
			}
		}
	}

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		LiquidSystemBehavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (LiquidSystemBehavior == null)
		{
			throw new Exception("Pipe entity dont have `BlockEntityBehaviorLiquidSystem`");
		}
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			steamSound = new SoundLoopUtils("steamandpower:sounds/effect/steam/leak", (IClientWorldAccessor)Api.World, Pos);
			liquidSound = new SoundLoopUtils("steamandpower:sounds/effect/liquid/leakloop", (IClientWorldAccessor)Api.World, Pos);
			RegisterDelayedCallback(RegisterClientParticles, 500);
		}
	}

	public override void OnExchanged(Block block)
	{
		base.OnExchanged(block);
		BlockEntityBehaviorLiquidSystem behavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (behavior == null)
		{
			return;
		}
		LiquidSystem system = behavior.GetLiquidSystem();
		if (system != null)
		{
			system.BoilerController.ConnectLiquidSystem();
			return;
		}
		LiquidSystem[] systems = behavior.FindNearSystems();
		if (systems.Length != 0)
		{
			systems[0].BoilerController.ConnectLiquidSystem();
		}
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
	{
		base.FromTreeAttributes(tree, worldForResolving);
		LeakFaces = (from x in tree.GetAsString("leakFaces", "").Split(",").Select(BlockFacing.FromCode)
			where x != null
			select x).ToArray();
		IsSteamLeaked = tree.GetAsBool("isSteamLeaked");
		IsLiquidLeaked = tree.GetAsBool("isLiquidLeaked");
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			RegisterClientParticles();
		}
	}

	public void RegisterClientParticles(float dt = 0f)
	{
		if (IsLeaked())
		{
			if (listenerId == 0L)
			{
				listenerId = RegisterGameTickListener(onSteamLeak, 500);
			}
		}
		else
		{
			UnregisterClientParticles();
		}
	}

	public void UnregisterClientParticles()
	{
		if (listenerId != 0L)
		{
			UnregisterGameTickListener(listenerId);
			steamSound.Stop();
			liquidSound.Stop();
			listenerId = 0L;
		}
	}

	public override void OnBlockRemoved()
	{
		base.OnBlockRemoved();
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			steamSound.Dispose();
			liquidSound.Dispose();
		}
	}

	public override void OnBlockBroken(IPlayer byPlayer = null)
	{
		base.OnBlockBroken(byPlayer);
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			steamSound.Dispose();
			liquidSound.Dispose();
		}
	}

	public override void OnBlockUnloaded()
	{
		base.OnBlockUnloaded();
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			steamSound.Dispose();
			liquidSound.Dispose();
		}
	}

	private void onSteamLeak(float dt)
	{
		if (IsSteamLeaked)
		{
			steamSound.Play();
			BlockFacing[] leakFaces = LeakFaces;
			foreach (BlockFacing face in leakFaces)
			{
				PipeLeakParticles.SpawnParticles(Api, Pos.Copy().ToVec3d() + face.PlaneCenter.ToVec3d() + face.Normald * 0.125);
			}
		}
		else
		{
			steamSound.Stop();
		}
		if (IsLiquidLeaked)
		{
			liquidSound.Play();
			BlockFacing[] leakFaces = LeakFaces;
			foreach (BlockFacing face2 in leakFaces)
			{
				WaterPipeParticles.SpawnParticles(Api, Pos.Copy().ToVec3d() + face2.PlaneCenter.ToVec3d() + face2.Normald * 0.125);
			}
		}
		else
		{
			liquidSound.Stop();
		}
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		base.ToTreeAttributes(tree);
		tree.SetString("leakFaces", string.Join(",", LeakFaces.Select((BlockFacing x) => x.Code).ToArray()));
		tree.SetBool("isSteamLeaked", IsSteamLeaked);
		tree.SetBool("isLiquidLeaked", IsLiquidLeaked);
	}

	public bool IsLeaked()
	{
		if (LiquidSystemBehavior.HaveLiquidSystem())
		{
			return LeakFaces.Length != 0;
		}
		return false;
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		if (IsLeaked())
		{
			dsc.AppendLine(Lang.Get("pipe-leaked"));
		}
	}

	protected void DrainSteam(float hours)
	{
		float steamDrain = LiquidSystemBehavior.GetLiquidSystem().DrainSteam(steamVolumeUse * hours);
		IsSteamLeaked = steamDrain > 0f;
		float liquidDrain = LiquidSystemBehavior.GetLiquidSystem().Drain(waterVolumeLeak * hours);
		IsLiquidLeaked = liquidDrain > 0f;
	}

	public void SetLeakedFaces(BlockFacing[] Faces)
	{
		List<int> leaked = LeakFaces.Select((BlockFacing x) => x.Index).ToList();
		List<int> all = Faces.Select((BlockFacing x) => x.Index).ToList();
		if (leaked.Except(all).Count() + all.Except(leaked).Count() > 0)
		{
			LeakFaces = Faces;
			MarkDirty(redrawOnClient: true);
		}
	}

	public void OnRemove(LiquidSystem LSystem)
	{
		LSystem.DrainEvents.UnRegisterEvent(GetHashCode());
	}

	public void OnSystemConnected(LiquidSystem LSystem)
	{
		if (IsLeaked())
		{
			LSystem.DrainEvents.RegisterEvent(GetHashCode(), DrainSteam);
		}
	}

	public void OnSystemTopologyChange(LiquidSystem LSystem)
	{
		if (IsLeaked())
		{
			LSystem.DrainEvents.RegisterEvent(GetHashCode(), DrainSteam);
		}
	}

	public void OnSystemDisConnected(LiquidSystem LSystem)
	{
		LSystem.DrainEvents.UnRegisterEvent(GetHashCode());
		SetLeakedFaces(new BlockFacing[0]);
		IsSteamLeaked = false;
		IsLiquidLeaked = false;
	}
}
