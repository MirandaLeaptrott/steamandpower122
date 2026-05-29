using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class SoundLoopUtils
{
	private ILoadedSound _sound;

	private BlockPos Pos;

	private string AssetPath;

	private IClientWorldAccessor clientWorldAccessor;

	private ILoadedSound Sound
	{
		get
		{
			if (_sound == null)
			{
				_sound = clientWorldAccessor.LoadSound(new SoundParams
				{
					Location = new AssetLocation(AssetPath),
					ShouldLoop = true,
					Position = Pos.ToVec3f().Add(0.5f, 0.25f, 0.5f),
					DisposeOnFinish = false,
					Volume = 0.6f
				});
			}
			return _sound;
		}
	}

	public SoundLoopUtils(string path, IClientWorldAccessor world, BlockPos Pos)
	{
		AssetPath = path;
		clientWorldAccessor = world;
		this.Pos = Pos;
	}

	public void Play()
	{
		if (!Sound.IsPlaying)
		{
			Sound.PlaybackPosition = Sound.SoundLengthSeconds * (float)clientWorldAccessor.Rand.NextDouble();
			Sound.Start();
		}
	}

	public void Stop()
	{
		if (Sound != null || Sound.IsPlaying)
		{
			Sound.Stop();
		}
	}

	public void Dispose()
	{
		Sound.Dispose();
	}
}
