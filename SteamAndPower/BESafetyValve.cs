using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace SteamAndPower;

public class BESafetyValve : BlockEntity, IEntityLiquidSystem
{
	private BlockEntityBehaviorLiquidSystem LiquidSystemBehavior;

	private bool _isOpen;

	private long listenerId;

	private ILoadedSound ambientSound;

	private float steamVolumeUse = 16.8f;

	private float ventPressureControl = 25f;

	public double? drainLastHours;

	private bool isOpen
	{
		get
		{
			return _isOpen;
		}
		set
		{
			if (_isOpen != value)
			{
				MarkDirty();
			}
			_isOpen = value;
		}
	}

	private BlockEntityAnimationUtil animUtil => GetBehavior<BEBehaviorAnimatable>()?.animUtil;

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		LiquidSystemBehavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (LiquidSystemBehavior == null)
		{
			throw new Exception("Safety valve block dint have `BlockEntityBehaviorLiquidSystem`");
		}
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
	{
		base.FromTreeAttributes(tree, worldForResolving);
		isOpen = tree.GetBool("isOpen");
		if (Api == null || Api.Side != EnumAppSide.Client)
		{
			return;
		}
		if (isOpen)
		{
			listenerId = RegisterGameTickListener(onSteamLeak, 500);
			if (ambientSound == null || !ambientSound.IsPlaying)
			{
				ambientSound = ((IClientWorldAccessor)Api.World).LoadSound(new SoundParams
				{
					Location = new AssetLocation("steamandpower:sounds/effect/steam/leak"),
					ShouldLoop = true,
					Position = Pos.ToVec3f().Add(0.5f, 0.25f, 0.5f),
					DisposeOnFinish = false,
					Volume = 0.6f
				});
				if (ambientSound != null)
				{
					ambientSound.PlaybackPosition = ambientSound.SoundLengthSeconds * (float)Api.World.Rand.NextDouble();
					ambientSound.Start();
				}
			}
		}
		else if (listenerId != 0L)
		{
			UnregisterGameTickListener(listenerId);
			if (ambientSound == null || ambientSound.IsPlaying)
			{
				ambientSound.Stop();
			}
		}
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		base.ToTreeAttributes(tree);
		tree.SetBool("isOpen", isOpen);
	}

	private void onSteamLeak(float dt)
	{
		PipeLeakParticles.SpawnParticles(Api, Pos.Copy().ToVec3d() + BlockFacing.WEST.PlaneCenter.ToVec3d() + BlockFacing.WEST.Normald * 0.03);
	}

	public override void OnBlockRemoved()
	{
		base.OnBlockRemoved();
		ambientSound?.Dispose();
	}

	public override void OnBlockBroken(IPlayer byPlayer = null)
	{
		base.OnBlockBroken(byPlayer);
		ambientSound?.Dispose();
	}

	public override void OnBlockUnloaded()
	{
		base.OnBlockUnloaded();
		ambientSound?.Dispose();
	}

	public void OnSystemConnected(LiquidSystem LSystem)
	{
		LSystem.DrainEvents.RegisterEvent(GetHashCode(), DrainSteam);
	}

	public void OnSystemDisConnected(LiquidSystem LSystem)
	{
		isOpen = false;
		MarkDirty();
	}

	public void OnRemove(LiquidSystem LSystem)
	{
		isOpen = false;
		MarkDirty();
	}

	protected void DrainSteam(float hours)
	{
		LiquidSystem liquidSystem = LiquidSystemBehavior.GetLiquidSystem();
		if (liquidSystem != null && liquidSystem.GetPressure() >= ventPressureControl)
		{
			isOpen = true;
		}
		if (liquidSystem != null && liquidSystem.GetPressure() <= ventPressureControl - 5f)
		{
			isOpen = false;
		}
		if (liquidSystem != null && isOpen)
		{
			float volume = steamVolumeUse * hours;
			liquidSystem.DrainSteam(volume);
		}
	}
}
