using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class BEBRotationSystem : BlockEntityBehavior, ITexPositionSource
{
	private static byte[] defaultRotation = SerializerUtil.Serialize(new int[3]);

	private Vec3i rotation;

	private float[] quat;

	private ITexPositionSource tmpTextureSource;

	private static List<ItemStack> wrenchItems = new List<ItemStack>();

	private RotationArrow rendererArrow;

	public Size2i AtlasSize => (Api as ICoreClientAPI).BlockTextureAtlas.Size;

	public TextureAtlasPosition this[string textureCode] => tmpTextureSource[textureCode];

	public BEBRotationSystem(BlockEntity blockentity)
		: base(blockentity)
	{
		rotation = new Vec3i(0, 0, 0);
	}

	public override void Initialize(ICoreAPI api, JsonObject properties)
	{
		base.Initialize(api, properties);
		quat = Quaternionf.Create();
		Quaternionf.RotateX(quat, quat, rotation.X);
		Quaternionf.RotateY(quat, quat, rotation.Y);
		Quaternionf.RotateZ(quat, quat, rotation.Z);
		if (Api == null || Api.Side != EnumAppSide.Client)
		{
			return;
		}
		tmpTextureSource = ((ICoreClientAPI)Api).Tesselator.GetTextureSource(base.Block);
		rendererArrow = new RotationArrow(api as ICoreClientAPI, this);
		(api as ICoreClientAPI).Event.RegisterRenderer(rendererArrow, EnumRenderStage.Opaque, "rotationarow");
		if (wrenchItems.Count == 0)
		{
			(Api as ICoreClientAPI).World.SearchItems(new AssetLocation("steamandpower:gaswrench-*")).Foreach(delegate(Item item)
			{
				wrenchItems.Add(new ItemStack(item));
			});
		}
		Blockentity.MarkDirty(redrawOnClient: true);
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
	{
		int[] des = SerializerUtil.Deserialize<int[]>(tree.GetBytes("rotation", defaultRotation));
		rotation.Set(des[0], des[1], des[2]);
		base.FromTreeAttributes(tree, worldAccessForResolve);
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		byte[] b = SerializerUtil.Serialize(new int[3] { rotation.X, rotation.Y, rotation.Z });
		tree.SetBytes("rotation", b);
		base.ToTreeAttributes(tree);
	}

	public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tessThreadTesselator)
	{
		if (base.OnTesselation(mesher, tessThreadTesselator))
		{
			return true;
		}
		string path = base.Block.Shape.Base.WithPathAppendixOnce(".json").WithPathPrefixOnce("shapes/").ToString();
		Shape shape = Shape.TryGet(Api, path);
		Vec3f rot = new Vec3f(rotation.X * 90, rotation.Y * 90, rotation.Z * 90);
		tessThreadTesselator.TesselateShape(base.Block.Code.ToString(), shape, out var mesh, this, rot, 0, 0, 0);
		mesher.AddMeshData(mesh);
		return true;
	}

	public void setFromRotationMatrix(float[] m, ref float thetaX, ref float thetaY, ref float thetaZ)
	{
		float m11 = m[0];
		float m12 = m[4];
		float m13 = m[8];
		_ = m[1];
		float m22 = m[5];
		float m23 = m[9];
		_ = m[2];
		float m32 = m[6];
		float m33 = m[10];
		thetaY = (float)Math.Asin(GameMath.Clamp(m13, -1f, 1f));
		if ((double)Math.Abs(m13) < 0.9)
		{
			thetaX = (float)Math.Atan2(0f - m23, m33);
			thetaZ = (float)Math.Atan2(0f - m12, m11);
		}
		else
		{
			thetaX = (float)Math.Atan2(m32, m22);
			thetaZ = 0f;
		}
	}

	public void Rotate(int key)
	{
		float[] rotateQuat = Quaternionf.Create();
		float[] m = Mat4f.Create();
		float thetaX = 0f;
		float thetaY = 0f;
		float thetaZ = 0f;
		switch (key)
		{
		case 0:
			Quaternionf.SetAxisAngle(rotateQuat, new float[3] { 1f, 0f, 0f }, (float)Math.PI / 2f);
			break;
		case 1:
			Quaternionf.SetAxisAngle(rotateQuat, new float[3] { 0f, 1f, 0f }, (float)Math.PI / 2f);
			break;
		case 2:
			Quaternionf.SetAxisAngle(rotateQuat, new float[3] { 0f, 0f, 1f }, (float)Math.PI / 2f);
			break;
		}
		Quaternionf.Multiply(quat, rotateQuat, quat);
		Mat4f.FromQuat(m, quat);
		setFromRotationMatrix(m, ref thetaX, ref thetaY, ref thetaZ);
		rotation = new Vec3i((int)Math.Round(thetaX * (180f / (float)Math.PI) / 90f), (int)Math.Round(thetaY * (180f / (float)Math.PI) / 90f), (int)Math.Round(thetaZ * (180f / (float)Math.PI) / 90f));
		Vec3f radRot = new Vec3f(thetaX, thetaY, thetaZ);
		List<IRotationSource> sources = BlockEntityUtils.GetBehaviors<IRotationSource>(Blockentity);
		if (sources != null && sources.Count > 0)
		{
			sources.ForEach(delegate(IRotationSource source)
			{
				source.OnRotate(radRot);
			});
		}
		Blockentity.MarkDirty(redrawOnClient: true);
	}

	public bool IsSelected()
	{
		if (Api != null && Api.Side == EnumAppSide.Client)
		{
			EntityPlayer player = (Api as ICoreClientAPI).World.Player.Entity;
			if (player == null)
			{
				return false;
			}
			BlockSelection blockSelection = player.BlockSelection;
			if (blockSelection == null)
			{
				return false;
			}
			if (blockSelection.Position != base.Pos)
			{
				return false;
			}
			if (player.CameraPos.DistanceTo(blockSelection.Position.ToVec3d()) >= 7f)
			{
				return false;
			}
			return wrenchItems.Any((ItemStack item) => item.Satisfies(player.RightHandItemSlot.Itemstack));
		}
		return false;
	}

	public override void OnBlockRemoved()
	{
		rendererArrow?.Dispose();
	}

	public override void OnBlockBroken(IPlayer byPlayer = null)
	{
		rendererArrow?.Dispose();
	}

	public override void OnBlockUnloaded()
	{
		rendererArrow?.Dispose();
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		if (Api is ICoreClientAPI && (Api as ICoreClientAPI).Settings.Bool.Get("developerMode", defaultValue: false))
		{
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 3, dsc);
			handler.AppendLiteral("Rotate ");
			handler.AppendFormatted(rotation.X);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(rotation.Y);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(rotation.Z);
			dsc.AppendLine(ref handler);
		}
	}
}
