using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;

namespace SteamAndPower;

public class LiquidSystem
{
	public float liquidContains;

	public float gasContain;

	public float temperature;

	public List<BlockEntity> ConnectedBlocks;

	public BEBoilerController BoilerController;

	private float Volume;

	private float SurfaceSize;

	public SystemDrainEvents DrainEvents;

	public SystemTempEvents SystemTemp;

	public Guid InstanceID { get; private set; }

	public LiquidSystem(BEBoilerController controller)
	{
		InstanceID = Guid.NewGuid();
		ConnectedBlocks = new List<BlockEntity>();
		BoilerController = controller;
		Volume = 0f;
		DrainEvents = new SystemDrainEvents();
		SystemTemp = new SystemTempEvents();
	}

	public bool OverPressured()
	{
		return GetPressure() > 30f;
	}

	public void UpdateState(float water, float temp, float steam)
	{
		liquidContains = water;
		temperature = temp;
		gasContain = steam;
	}

	public void AttachToBlock(ref BlockEntity currentEntity)
	{
		ConnectedBlocks.Add(currentEntity);
	}

	public void UpdateConnections(List<BlockEntity> entityList)
	{
		IEnumerable<BlockEntity> disconnected = ConnectedBlocks.Except(entityList);
		IEnumerable<BlockEntity> newConnected = entityList.Except(ConnectedBlocks);
		LiquidSystem me = this;
		if (disconnected.Count() == 0 && newConnected.Count() == 0)
		{
			return;
		}
		foreach (BlockEntity item in disconnected)
		{
			item.GetBehavior<BlockEntityBehaviorLiquidSystem>().ClearLiquidSystem();
		}
		foreach (BlockEntity item2 in newConnected)
		{
			item2.GetBehavior<BlockEntityBehaviorLiquidSystem>().SetLiquidSystem(ref me);
		}
		ConnectedBlocks = entityList;
		foreach (BlockEntity connectedBlock in ConnectedBlocks)
		{
			connectedBlock.GetBehavior<BlockEntityBehaviorLiquidSystem>().LiquidSystemTopologyChange(ref me);
		}
	}

	public void Heat(double joule)
	{
		if (liquidContains != 0f)
		{
			temperature += (float)(joule / (double)(4200f * liquidContains * 1000f));
			temperature = Math.Min(GetMaxFluidTemp(), temperature);
			if (temperature >= GetMaxFluidTemp())
			{
				float vaporLiquid = Drain((float)joule / 2300000f / 1000f);
				Boil(vaporLiquid);
			}
		}
	}

	public float GetTemperature()
	{
		if (liquidContains <= 0f && gasContain <= 0f)
		{
			return 0f;
		}
		if (!(liquidContains > 0f))
		{
			return 100f;
		}
		return temperature;
	}

	public void Cool(float outsideTemp, float hours)
	{
		if (!(liquidContains <= 0f) || !(gasContain <= 0f))
		{
			float temp = ((gasContain > 0f) ? 100f : temperature);
			float joule = SurfaceSize * 0.3f * 58f * (temp - outsideTemp) * (hours * 60f * 60f);
			if (gasContain > 0f)
			{
				float condenseWater = DrainSteam(joule / 2300000f);
				Fill(condenseWater / 1000f, 100f);
			}
			else if (liquidContains > 0f && temperature > 0f)
			{
				temperature -= joule / (4200f * liquidContains * 1000f);
				temperature = Math.Max(Math.Max(0f, outsideTemp), temperature);
			}
		}
	}

	private float GetMaxFluidTemp()
	{
		return 100f;
	}

	public void Fill(float volume, float temp)
	{
		if (volume > 0f)
		{
			temperature = (liquidContains * temperature + volume * temp) / (liquidContains + volume);
			liquidContains += volume;
		}
	}

	public float Drain(float amountVolume)
	{
		float min = Math.Min(liquidContains, amountVolume);
		liquidContains -= min;
		if (liquidContains <= 0f)
		{
			temperature = 0f;
			liquidContains = 0f;
		}
		return min;
	}

	public float DrainSteam(float amountVolume)
	{
		float min = Math.Min(gasContain, amountVolume);
		gasContain -= min;
		return min;
	}

	private void Boil(float water)
	{
		gasContain += water * 1000f;
	}

	public float GetPressure()
	{
		if (gasContain == 0f || GetEmptySpace() == 0f)
		{
			return 0f;
		}
		return gasContain * 8.31f * 373.15f / (GetEmptySpace() * 0.018f) / 100000f;
	}

	public float GetMaxVolume()
	{
		return Volume;
	}

	public float GetMaxVolumeInLiters()
	{
		return Volume * 1000f;
	}

	public float GetEmptySpace()
	{
		return GetMaxVolume() - liquidContains;
	}

	public void SetVolume(float Vol)
	{
		Volume = Vol;
	}

	public void SetSurfaceSize(float Size)
	{
		SurfaceSize = Size;
	}

	public float GetLiquidContainInLiters()
	{
		return liquidContains * 1000f;
	}

	public int Connections()
	{
		return ConnectedBlocks.Count;
	}

	public override int GetHashCode()
	{
		return InstanceID.GetHashCode();
	}
}
