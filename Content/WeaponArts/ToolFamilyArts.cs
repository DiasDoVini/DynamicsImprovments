using System.Collections.Generic;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Tools;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>
	/// Tools get family arts too, and theirs are about the work rather than the fight: what the
	/// material is good at is what its art does.
	/// </summary>
	public abstract class ToolFamilyArt : FamilyArt
	{
		/// <summary>A tool art is worth nothing in a fight, so it costs no damage to speak of.</summary>
		protected override float DamageMultiplier => 1f;

		/// <summary>The tile under the cursor, which is what a tool art almost always works on.</summary>
		protected static Point Target(Player player) => new(Player.tileTargetX, Player.tileTargetY);

		/// <summary>Marks a spot on screen with a light only the player sees.</summary>
		protected static void Mark(Vector2 at, Color colour, int dust = DustID.AncientLight)
		{
			if (Main.dedServ)
			{
				return;
			}

			Dust mote = Dust.NewDustPerfect(at, dust, Vector2.Zero, 100, colour, 1.4f);
			mote.noGravity = true;
			mote.noLight = false;
		}
	}

	/// <summary>
	/// The molten pickaxe and its hamaxe: hellstone comes out in whole veins, and for a while the
	/// lava stops mattering at all.
	/// </summary>
	public class MoltenVein : ToolFamilyArt
	{
		private const int Budget = 90;
		private const int LavaTime = 2 * 60 * 60;
		private const float PoolRadius = 60f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 600;

		protected override int[] Weapons => new int[] { ItemID.MoltenPickaxe, ItemID.MoltenHamaxe };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			// Lava is the real obstacle down there, not the rock.
			player.AddBuff(BuffID.ObsidianSkin, LavaTime);

			if (player.whoAmI == Main.myPlayer)
			{
				MiningHelper.MineVein(player, Target(player), player.pickSpeed > 0f ? item.pick : item.pick, Budget);
			}

			Burst(new Vector2(Target(player).X * 16f, Target(player).Y * 16f), 20, 5f, DustID.Torch);
			Sound(SoundID.Item34, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 12; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(PoolRadius, PoolRadius);

				Mark(at, Color.OrangeRed, DustID.Lava);
			}
		}
	}

	/// <summary>
	/// The hallowed picks: a light that shows what is worth having and what is waiting to go off.
	/// </summary>
	public class HallowedSight : ToolFamilyArt
	{
		private const int Radius = 40;
		private const int Lifetime = 30 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.PickaxeAxe, ItemID.Drax, ItemID.CobaltDrill, ItemID.Picksaw };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			// The sight itself, which keeps showing while it lasts.
			player.AddBuff(ModContent.BuffType<OreSight>(), Lifetime);

			Burst(player.MountedCenter, 24, 6f, DustID.AncientLight);
			Sound(SoundID.Item29, player.Center);
		}
	}

	/// <summary>
	/// The gold and platinum picks: soft metal that knows its own. It points at the nearest gold and
	/// takes any ore no harder than itself out in whole veins.
	/// </summary>
	public class GoldSense : ToolFamilyArt
	{
		private const int Budget = 60;
		private const int Lifetime = 60 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Gold;

		protected override int Cooldown => 420;

		protected override int[] Weapons => new int[] { ItemID.GoldPickaxe, ItemID.PlatinumPickaxe };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			player.AddBuff(ModContent.BuffType<GoldenNose>(), Lifetime);

			if (player.whoAmI == Main.myPlayer)
			{
				// Only what this pick could already break, so the art never digs above its station.
				Point at = Target(player);

				if (WorldGen.InWorld(at.X, at.Y, 5) && Main.tile[at.X, at.Y].HasTile
					&& MiningHelper.IsVeinTile(Main.tile[at.X, at.Y].TileType))
				{
					MiningHelper.MineVein(player, at, item.pick, Budget);
				}
			}

			Burst(player.MountedCenter, 20, 6f, DustID.GoldCoin);
			Sound(SoundID.Coins, player.Center);
		}
	}

	/// <summary>
	/// The spectre tools: they reach through the rock, so the digging happens where the cursor is
	/// rather than where the arm is.
	/// </summary>
	public class RemoteDig : ToolFamilyArt
	{
		private const int Radius = 3;

		protected override WeaponTheme Theme => WeaponTheme.Spectre;

		protected override int Cooldown => 300;

		protected override int[] Weapons => new int[] { ItemID.SpectrePickaxe, ItemID.SpectreHamaxe };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			if (player.whoAmI == Main.myPlayer)
			{
				MiningHelper.MineArea(player, Main.MouseWorld.ToTileCoordinates(), Radius, item.pick);
			}

			Burst(Main.MouseWorld, 22, 6f, DustID.Ghost);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>The luminite tools: the rock simply is not there any more.</summary>
	public class LunarBore : ToolFamilyArt
	{
		private const int Radius = 6;

		protected override WeaponTheme Theme => WeaponTheme.Luminite;

		protected override int Cooldown => 420;

		protected override int[] Weapons => new int[]
		{
			ItemID.SolarFlarePickaxe, ItemID.VortexPickaxe, ItemID.NebulaPickaxe, ItemID.StardustPickaxe,
			ItemID.SolarFlareDrill, ItemID.VortexDrill, ItemID.NebulaDrill, ItemID.StardustDrill,
			ItemID.SolarFlareAxe, ItemID.VortexAxe, ItemID.NebulaAxe, ItemID.StardustAxe,
			ItemID.SolarFlareChainsaw, ItemID.VortexChainsaw, ItemID.NebulaChainsaw, ItemID.StardustChainsaw,
		};

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.SolarFlarePickaxe or ItemID.SolarFlareDrill or ItemID.SolarFlareAxe or ItemID.SolarFlareChainsaw => WeaponTheme.Solar,
				ItemID.VortexPickaxe or ItemID.VortexDrill or ItemID.VortexAxe or ItemID.VortexChainsaw => WeaponTheme.Vortex,
				ItemID.NebulaPickaxe or ItemID.NebulaDrill or ItemID.NebulaAxe or ItemID.NebulaChainsaw => WeaponTheme.Nebula,
				_ => WeaponTheme.Stardust,
			};
		}

		public override void Activate(Player player, Item item)
		{
			Face(player);

			if (player.whoAmI == Main.myPlayer)
			{
				AstralFx.World.TileCarver.CarveCircle(Main.MouseWorld, Radius * 16f, noItem: false);
			}

			ArtCamera.Shake(Main.MouseWorld, 6f);
			Burst(Main.MouseWorld, 26, 8f, DustID.AncientLight, ThemeFor(item));
			Sound(SoundID.Item62, player.Center);
		}
	}

	/// <summary>
	/// The chlorophyte tools: what they take from the jungle, they put back. Trees and grass grow
	/// again all around, and the wood comes to hand.
	/// </summary>
	public class Regrowth : ToolFamilyArt
	{
		private const int Radius = 24;
		private const int MaxPlanted = 20;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 420;

		protected override int[] Weapons => new int[]
		{
			ItemID.ChlorophyteGreataxe, ItemID.ChlorophyteWarhammer, ItemID.ChlorophyteDrill,
			ItemID.ChlorophyteJackhammer, ItemID.ChlorophytePickaxe, ItemID.ChlorophyteChainsaw,
		};

		public override void Activate(Player player, Item item)
		{
			Face(player);

			if (player.whoAmI == Main.myPlayer)
			{
				Plant(player);
			}

			Burst(player.MountedCenter, 26, 7f, DustID.GrassBlades);
			Sound(SoundID.Grass, player.Center);
		}

		/// <summary>Grass takes hold and saplings come up wherever there is room for them.</summary>
		private static void Plant(Player player)
		{
			Point centre = player.Center.ToTileCoordinates();
			int planted = 0;

			for (int x = centre.X - Radius; x <= centre.X + Radius && planted < MaxPlanted; x++)
			{
				for (int y = centre.Y - Radius; y <= centre.Y + Radius && planted < MaxPlanted; y++)
				{
					if (!WorldGen.InWorld(x, y, 10) || Main.tile[x, y].HasTile)
					{
						continue;
					}

					// Only ground that could hold a plant, and only where the sky is not already taken.
					if (!Main.tile[x, y + 1].HasTile || Main.tile[x, y + 1].TileType != TileID.Grass)
					{
						continue;
					}

					if (WorldGen.PlaceTile(x, y, TileID.Saplings, mute: true, forced: false, player.whoAmI))
					{
						planted++;

						if (Main.netMode == NetmodeID.MultiplayerClient)
						{
							NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, x, y, TileID.Saplings);
						}
					}
				}
			}
		}
	}

	/// <summary>
	/// The copper and tin picks: no finesse at all. It drives a shaft straight down, which is the
	/// only thing this pick was ever going to be good at.
	/// </summary>
	public class Shaft : ToolFamilyArt
	{
		private const int Depth = 22;

		protected override WeaponTheme Theme => WeaponTheme.Copper;

		protected override int Cooldown => 300;

		protected override int[] Weapons => new int[]
		{
			ItemID.CopperPickaxe, ItemID.TinPickaxe, ItemID.IronPickaxe, ItemID.LeadPickaxe,
			ItemID.SilverPickaxe, ItemID.TungstenPickaxe,
		};

		public override void Activate(Player player, Item item)
		{
			Face(player);

			if (player.whoAmI == Main.myPlayer)
			{
				Point at = Target(player);

				for (int step = 0; step < Depth; step++)
				{
					MiningHelper.MineTile(player, at.X, at.Y + step, item.pick);
					MiningHelper.MineTile(player, at.X + 1, at.Y + step, item.pick);
				}
			}

			Burst(player.MountedCenter, 18, 5f, DustID.Copper);
			Sound(SoundID.Dig, player.Center);
		}
	}
}
