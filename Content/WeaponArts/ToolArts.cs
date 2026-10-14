using DynamicsImprovments.Common.Tools;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for pickaxes: bore a tunnel toward the cursor.</summary>
	public class TunnelDig : WeaponArt
	{
		public override bool AppliesTo(Item item) => item.pick > 0 && !item.channel;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<TunnelBore>(player, item, 1f, 1f);
		}
	}

	/// <summary>Generic art for axes: fell a whole tree, gather the wood and replant it.</summary>
	public class Timber : WeaponArt
	{
		private const int SearchWidth = 3; // tiles to each side of the cursor
		private const float GatherRange = 25 * 16f;

		public override bool AppliesTo(Item item) => item.axe > 0 && !item.channel;

		public override int GetCooldown(Player player, Item item) => 180;

		public override bool CanActivate(Player player, Item item)
		{
			return FindTrunk(Player.tileTargetX, Player.tileTargetY) != null;
		}

		public override void Activate(Player player, Item item)
		{
			int? trunk = FindTrunk(Player.tileTargetX, Player.tileTargetY);

			if (trunk == null || MiningHelper.FellTree(trunk.Value, Player.tileTargetY) is not Point stump)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item115, player.Center);

			GatherWood(player, stump);
			Replant(player, stump);
		}

		/// <summary>The trunk column nearest the cursor, so a rough click still hits the tree.</summary>
		private static int? FindTrunk(int tileX, int tileY)
		{
			for (int offset = 0; offset <= SearchWidth; offset++)
			{
				if (MiningHelper.IsTrunk(tileX + offset, tileY))
				{
					return tileX + offset;
				}

				if (MiningHelper.IsTrunk(tileX - offset, tileY))
				{
					return tileX - offset;
				}
			}

			return null;
		}

		/// <summary>Sends everything the tree dropped flying toward the player.</summary>
		private static void GatherWood(Player player, Point stump)
		{
			Vector2 center = stump.ToWorldCoordinates();

			foreach (Item drop in Main.ActiveItems)
			{
				if (Vector2.Distance(drop.Center, center) <= GatherRange)
				{
					drop.velocity = (player.Center - drop.Center).SafeNormalize(Vector2.UnitY) * 8f;
					drop.noGrabDelay = 0;
				}
			}
		}

		/// <summary>Puts a sapling back where the tree stood, spending one acorn.</summary>
		private static void Replant(Player player, Point stump)
		{
			int slot = player.FindItem(ItemID.Acorn);

			if (slot < 0)
			{
				return;
			}

			if (WorldGen.PlaceTile(stump.X, stump.Y, TileID.Saplings, mute: true, forced: false, player.whoAmI))
			{
				player.inventory[slot].stack--;

				if (player.inventory[slot].stack <= 0)
				{
					player.inventory[slot].TurnToAir();
				}

				if (Main.netMode == NetmodeID.MultiplayerClient)
				{
					NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, stump.X, stump.Y, TileID.Saplings);
				}
			}
		}
	}

	/// <summary>Generic art for hammers: clear the background walls around the cursor.</summary>
	public class Demolish : WeaponArt
	{
		private const int Radius = 6;

		public override bool AppliesTo(Item item) => item.hammer > 0 && item.axe == 0 && !item.channel;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			Point center = new(Player.tileTargetX, Player.tileTargetY);
			int broken = MiningHelper.BreakWalls(player, center, Radius);

			if (broken == 0)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item70, center.ToWorldCoordinates());

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 25; i++)
			{
				Vector2 position = center.ToWorldCoordinates() + Main.rand.NextVector2Circular(Radius * 16f, Radius * 16f);
				Dust.NewDustPerfect(position, DustID.Smoke, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.5f);
			}
		}
	}

	/// <summary>Generic art for drills and chainsaws: a burst of 3x3 mining.</summary>
	public class ToolOverdrive : WeaponArt
	{
		private const int BuffTime = 5 * 60;

		// Beats the pickaxe and axe arts, which a drill would otherwise also match.
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => (item.pick > 0 || item.axe > 0) && item.channel;

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<Buffs.Overdrive>(), BuffTime);
			SoundEngine.PlaySound(SoundID.Item23, player.Center);
		}
	}

	/// <summary>Generic art for bug nets: catch every critter around you at once.</summary>
	public class NetSweep : WeaponArt
	{
		private const float Radius = 200f;

		public override bool AppliesTo(Item item) => item.type < ItemID.Sets.CatchingTool.Length && ItemID.Sets.CatchingTool[item.type];

		public override int GetCooldown(Player player, Item item) => 120;

		public override void Activate(Player player, Item item)
		{
			int caught = 0;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.catchItem <= 0 || Vector2.Distance(npc.Center, player.Center) > Radius)
				{
					continue;
				}

				Item.NewItem(player.GetSource_ItemUse(item), npc.getRect(), npc.catchItem);
				npc.active = false;
				caught++;

				if (Main.netMode != NetmodeID.SinglePlayer)
				{
					NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
				}
			}

			if (caught > 0)
			{
				SoundEngine.PlaySound(SoundID.Grab, player.Center);
			}
		}
	}
}
