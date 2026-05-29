using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace SteamAndPower;

public class ItemGasWrench : Item
{
	public override void OnHeldAttackStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, ref EnumHandHandling handling)
	{
		if (blockSel == null)
		{
			return;
		}
		int key = Convert.ToInt32(byEntity.Controls.ShiftKey) | (Convert.ToInt32(byEntity.Controls.CtrlKey) << 1);
		if (rotate(byEntity, blockSel, key))
		{
			EntityPlayer obj = byEntity as EntityPlayer;
			if (obj == null || obj.Player.WorldData.CurrentGameMode != EnumGameMode.Creative)
			{
				((CollectibleObject)this).DamageItem(api.World, (Entity)byEntity, slot, 1);
			}
		}
		handling = EnumHandHandling.PreventDefault;
	}

	public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
	{
		base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling);
		if (handling == EnumHandHandling.PreventDefault || blockSel == null)
		{
			return;
		}
		int key = Convert.ToInt32(byEntity.Controls.ShiftKey) | (Convert.ToInt32(byEntity.Controls.CtrlKey) << 1);
		if (rotate(byEntity, blockSel, key))
		{
			EntityPlayer obj = byEntity as EntityPlayer;
			if (obj == null || obj.Player.WorldData.CurrentGameMode != EnumGameMode.Creative)
			{
				((CollectibleObject)this).DamageItem(api.World, (Entity)byEntity, slot, 1);
			}
		}
		handling = EnumHandHandling.PreventDefault;
	}

	private bool rotate(EntityAgent byEntity, BlockSelection blockSel, int key)
	{
		IPlayer byPlayer = (byEntity as EntityPlayer)?.Player;
		if (byPlayer == null)
		{
			return false;
		}
		if (!byEntity.World.Claims.TryAccess(byPlayer, blockSel.Position, EnumBlockAccessFlags.BuildOrBreak))
		{
			api.World.BlockAccessor.MarkBlockEntityDirty(blockSel.Position.AddCopy(blockSel.Face));
			api.World.BlockAccessor.MarkBlockDirty(blockSel.Position.AddCopy(blockSel.Face));
			return false;
		}
		BEBRotationSystem system = api.World.BlockAccessor.GetBlock(blockSel.Position).GetBEBehavior<BEBRotationSystem>(blockSel.Position);
		if (system != null)
		{
			system.Rotate(key);
			api.World.PlaySoundAt(system.Block.Sounds.Place, (double)blockSel.Position.X + 0.5, (double)blockSel.Position.Y + 0.5, (double)blockSel.Position.Z + 0.5, blockSel.Position.dimension, byPlayer);
			(api.World as IClientWorldAccessor)?.Player.TriggerFpAnimation(EnumHandInteract.HeldItemInteract);
			return true;
		}
		return false;
	}
}
