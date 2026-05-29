using System;
using System.Collections.Generic;

namespace SteamAndPower;

public class SystemTempEvents
{
	private Dictionary<int, Action<float>> Actions;

	public SystemTempEvents()
	{
		Actions = new Dictionary<int, Action<float>>();
	}

	public void RegisterEvent(int hash, Action<float> action)
	{
		Actions.TryAdd(hash, action);
	}

	public bool UnRegisterEvent(int hash)
	{
		return Actions.Remove(hash);
	}

	public void CallEvents(float hours)
	{
		foreach (Action<float> value in Actions.Values)
		{
			value(hours);
		}
	}
}
