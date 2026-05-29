using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace SteamAndPower;

public class WaterLoader : Block
{
	public enum EnumLiquidDirection
	{
		Fill,
		Pour
	}

	public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer)
	{
		List<ItemStack> list = new List<ItemStack>();
		foreach (CollectibleObject collectible in api.World.Collectibles)
		{
			if (collectible is BlockLiquidContainerBase { IsTopOpened: not false, AllowHeldLiquidTransfer: not false })
			{
				list.Add(new ItemStack(collectible));
			}
		}
		ItemStack[] itemstacks = list.ToArray();
		return new WorldInteraction[2]
		{
			new WorldInteraction
			{
				ActionLangCode = "blockhelp-bolier-loader-rightclick",
				MouseButton = EnumMouseButton.Right,
				Itemstacks = itemstacks
			},
			new WorldInteraction
			{
				ActionLangCode = "blockhelp-bolier-loader-rightclick-sprint",
				MouseButton = EnumMouseButton.Right,
				HotKeyCode = "ctrl",
				Itemstacks = itemstacks
			}
		};
	}

	public virtual int TryPutLiquid(BlockPos pos, ItemStack liquidStack, float desiredLitres)
	{
		BEWaterLoader entity = GetBlockEntity<BEWaterLoader>(pos);
		if (entity == null)
		{
			return 0;
		}
		float inContainer = liquidStack.StackSize;
		int maxTransfer = (int)(100f * desiredLitres);
		float inSystem = entity.GetEmptySpace() * 100f;
		int min = (int)GameMath.Min(inContainer, maxTransfer, inSystem);
		entity.Fill(min);
		return min;
	}

	public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
	{
		ItemSlot activeHotbarSlot = byPlayer.InventoryManager.ActiveHotbarSlot;
		if (activeHotbarSlot.Empty || !(activeHotbarSlot.Itemstack.Collectible is ILiquidInterface))
		{
			return base.OnBlockInteractStart(world, byPlayer, blockSel);
		}
		CollectibleObject collectible = activeHotbarSlot.Itemstack.Collectible;
		bool shiftKey = byPlayer.WorldData.EntityControls.ShiftKey;
		bool ctrlKey = byPlayer.WorldData.EntityControls.CtrlKey;
		ILiquidSource objLso = collectible as ILiquidSource;
		if (objLso != null && !shiftKey)
		{
			if (!objLso.AllowHeldLiquidTransfer)
			{
				return false;
			}
			ItemStack content = objLso.GetContent(activeHotbarSlot.Itemstack);
			if (content == null || content.Collectible.Code.Path != "waterportion")
			{
				return false;
			}
			float desiredLitres = (ctrlKey ? objLso.TransferSizeLitres : objLso.CapacityLitres);
			int moved = TryPutLiquid(blockSel.Position, content, desiredLitres);
			if (moved > 0)
			{
				splitStackAndPerformAction(byPlayer.Entity, activeHotbarSlot, delegate(ItemStack stack)
				{
					objLso.TryTakeContent(stack, moved);
					return moved;
				});
				return true;
			}
		}
		return base.OnBlockInteractStart(world, byPlayer, blockSel);
	}

	private int splitStackAndPerformAction(Entity byEntity, ItemSlot slot, System.Func<ItemStack, int> action)
	{
		if (slot.Itemstack == null)
		{
			return 0;
		}
		if (slot.Itemstack.StackSize == 1)
		{
			int num = action(slot.Itemstack);
			if (num > 0)
			{
				_ = slot.Itemstack.Collectible.MaxStackSize;
				if (!(byEntity is EntityPlayer obj))
				{
					return num;
				}
				obj.WalkInventory(delegate(ItemSlot pslot)
				{
					if (pslot.Empty || pslot is ItemSlotCreative || pslot.StackSize == pslot.Itemstack.Collectible.MaxStackSize)
					{
						return true;
					}
					int mergableQuantity = slot.Itemstack.Collectible.GetMergableQuantity(slot.Itemstack, pslot.Itemstack, EnumMergePriority.DirectMerge);
					if (mergableQuantity == 0)
					{
						return true;
					}
					BlockLiquidContainerBase obj3 = slot.Itemstack.Collectible as BlockLiquidContainerBase;
					BlockLiquidContainerBase blockLiquidContainerBase = pslot.Itemstack.Collectible as BlockLiquidContainerBase;
					if ((obj3?.GetContent(slot.Itemstack)?.StackSize).GetValueOrDefault() != (blockLiquidContainerBase?.GetContent(pslot.Itemstack)?.StackSize).GetValueOrDefault())
					{
						return true;
					}
					slot.Itemstack.StackSize += mergableQuantity;
					pslot.TakeOut(mergableQuantity);
					slot.MarkDirty();
					pslot.MarkDirty();
					return true;
				});
			}
			return num;
		}
		ItemStack itemStack = slot.Itemstack.Clone();
		itemStack.StackSize = 1;
		int num2 = action(itemStack);
		if (num2 > 0)
		{
			slot.TakeOut(1);
			if (!(byEntity is EntityPlayer obj2) || !obj2.Player.InventoryManager.TryGiveItemstack(itemStack, slotNotifyEffect: true))
			{
				api.World.SpawnItemEntity(itemStack, byEntity.Pos.XYZ);
			}
			slot.MarkDirty();
		}
		return num2;
	}
}
