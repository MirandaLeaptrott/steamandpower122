using Vintagestory.API.Client;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

public class ContainerTextureSource : ITexPositionSource
{
	private ICoreClientAPI capi;

	private CompositeTexture contentTexture;

	public Size2i AtlasSize => capi.BlockTextureAtlas.Size;

	public TextureAtlasPosition this[string textureCode]
	{
		get
		{
			capi.BlockTextureAtlas.GetOrInsertTexture(contentTexture.Baked.BakedName, out var _, out var contentTextPos);
			return contentTextPos;
		}
	}

	public ContainerTextureSource(ICoreClientAPI capi, CompositeTexture contentTexture)
	{
		this.capi = capi;
		this.contentTexture = contentTexture;
		contentTexture.Bake(capi.Assets);
	}
}
