using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>
	/// What every wooden weapon is made of. The family shares the theme and each wood keeps its own
	/// colour, so an ebonwood splinter is not a pearlwood one.
	/// </summary>
	public abstract class WoodFamily : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Wood;

		/// <summary>Each wood has a colour of its own, borrowed from the family it grows in.</summary>
		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.BorealWoodSword or ItemID.BorealWoodBow => WeaponTheme.Ice,
				ItemID.PalmWoodSword or ItemID.PalmWoodBow => WeaponTheme.Desert,
				ItemID.RichMahoganySword or ItemID.RichMahoganyBow => WeaponTheme.Jungle,
				ItemID.EbonwoodSword or ItemID.EbonwoodBow => WeaponTheme.Corruption,
				ItemID.ShadewoodSword or ItemID.ShadewoodBow => WeaponTheme.Crimson,
				ItemID.PearlwoodSword or ItemID.PearlwoodBow => WeaponTheme.Hallowed,
				ItemID.AshWoodSword or ItemID.AshWoodBow => WeaponTheme.Iron,
				ItemID.CactusSword => WeaponTheme.Chlorophyte,
				_ => WeaponTheme.Wood,
			};
		}
	}

	/// <summary>Wooden swords: the blade throws off a fan of splinters and puts itself back together.</summary>
	public class Splinter : WoodFamily
	{
		private const int Shards = 9;
		private const float Fan = 0.9f;
		private const float Speed = 13f;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[]
		{
			ItemID.WoodenSword, ItemID.BorealWoodSword, ItemID.PalmWoodSword, ItemID.RichMahoganySword,
			ItemID.EbonwoodSword, ItemID.ShadewoodSword, ItemID.PearlwoodSword, ItemID.AshWoodSword,
			ItemID.CactusSword,
		};

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shards; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Shards - 1) / 2f) * (Fan / Shards) * 2f)
					* Speed * Main.rand.NextFloat(0.85f, 1.2f);

				Bolt(player, item, player.MountedCenter, velocity, 0f);
			}

			Burst(player.MountedCenter, 18, 6f, DustID.WoodFurniture, ThemeFor(item));
			Sound(SoundID.Item7, player.Center);
		}
	}

	/// <summary>
	/// Wooden bows: one arrow drawn far past what the bow should take, which comes apart into a
	/// hail of splinters where it lands.
	/// </summary>
	public class Volley : WoodFamily
	{
		private const int Shards = 8;
		private const float Speed = 18f;
		private const float BurstSpeed = 9f;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[]
		{
			ItemID.WoodenBow, ItemID.BorealWoodBow, ItemID.PalmWoodBow, ItemID.RichMahoganyBow,
			ItemID.EbonwoodBow, ItemID.ShadewoodBow, ItemID.PearlwoodBow, ItemID.AshWoodBow,
		};

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			// The shot itself, and the splinters it scatters from where it flies.
			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 0f, damageScale: 1.4f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = 1;
				Main.projectile[index].netUpdate = true;
			}

			for (int i = 0; i < Shards; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Shards - 1) / 2f) * 0.16f) * BurstSpeed
					* Main.rand.NextFloat(0.7f, 1.1f);

				Bolt(player, item, player.MountedCenter, velocity, 2f, damageScale: 0.6f);
			}

			Burst(player.MountedCenter, 14, 5f, DustID.WoodFurniture, ThemeFor(item));
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>
	/// Copper and tin: nobody taught anyone to fight with this. The whole body goes round once, and
	/// whatever is close enough gets caught by it.
	/// </summary>
	public class Scrap : FamilyArt
	{
		private const float Span = 240f;
		private const int Sweeps = 3;

		protected override WeaponTheme Theme => WeaponTheme.Copper;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type is ItemID.TinShortsword or ItemID.TinBroadsword or ItemID.TinBow
				? WeaponTheme.Silver
				: WeaponTheme.Copper;
		}

		protected override int Cooldown => 180;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.CopperBroadsword, ItemID.TinBroadsword };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			// Three cuts around the player, thrown outward so the spin covers every side.
			for (int i = 0; i < Sweeps; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Sweeps).ToRotationVector2() * 5f;

				Slash(player, item, velocity, Span);
			}

			Burst(player.MountedCenter, 20, 8f, DustID.Copper, ThemeFor(item));
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>
	/// Copper and tin shortswords: too short to swing at anything, so the whole player goes in with
	/// it and bounces straight back out.
	/// </summary>
	public class Rivet : FamilyArt
	{
		private const float Lunge = 17f;
		private const float Span = 120f;

		protected override WeaponTheme Theme => WeaponTheme.Copper;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type == ItemID.TinShortsword ? WeaponTheme.Silver : WeaponTheme.Copper;
		}

		protected override int Cooldown => 150;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[] { ItemID.CopperShortsword, ItemID.TinShortsword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			if (!IsPhantomActivation)
			{
				player.velocity = direction * Lunge;
				player.fallStart = (int)(player.position.Y / 16f);
			}

			Slash(player, item, direction * 7f, Span);

			Burst(player.MountedCenter, 14, 6f, DustID.Copper, ThemeFor(item));
			Sound(SoundID.Item1 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>Copper and tin bows: five arrows loosed so badly they curve back together.</summary>
	public class CrookedShot : FamilyArt
	{
		private const int Arrows = 5;
		private const float Fan = 1.2f;
		private const float Speed = 12f;

		protected override WeaponTheme Theme => WeaponTheme.Copper;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type == ItemID.TinBow ? WeaponTheme.Silver : WeaponTheme.Copper;
		}

		protected override int Cooldown => 180;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.CopperBow, ItemID.TinBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			// Thrown wide, but every one of them comes round onto something in the end.
			for (int i = 0; i < Arrows; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Arrows - 1) / 2f) * (Fan / Arrows) * 2f) * Speed;

				Bolt(player, item, player.MountedCenter, velocity, 1f);
			}

			Burst(player.MountedCenter, 12, 5f, DustID.Copper, ThemeFor(item));
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>
	/// Iron and lead broadswords: heavy, slow and good for hiding behind. The weapon comes up as a
	/// guard, and whatever it turns aside is handed straight back.
	/// </summary>
	public class IronGuard : FamilyArt
	{
		private const int GuardTime = 2 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 600;

		protected override int[] Weapons => new int[] { ItemID.IronBroadsword, ItemID.LeadBroadsword };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			player.AddBuff(ModContent.BuffType<Guarding>(), GuardTime);

			Burst(player.MountedCenter, 16, 5f, DustID.Iron);
			Sound(SoundID.Item37, player.Center);
		}
	}

	/// <summary>
	/// Iron and lead shortswords: no reach worth speaking of, so it is the shoulder that lands. A
	/// shove that throws everything in front of it back and leaves it reeling.
	/// </summary>
	public class ShieldBash : FamilyArt
	{
		private const float Reach = 150f;
		private const float Shove = 18f;
		private const int StunTime = 240;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.IronShortsword, ItemID.LeadShortsword, ItemID.GravediggerShovel };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int damage = Damage(player, item);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, player.MountedCenter) > Reach)
				{
					continue;
				}

				// Everything in front is sent off its feet and cannot think straight afterwards.
				ArtMarkGlobalNPC.Launch(npc, direction * Shove, damage, player.whoAmI);
				npc.AddBuff(BuffID.Confused, StunTime);
			}

			Slash(player, item, direction * 4f, Reach * 0.9f);

			ArtCamera.Shake(player.Center, 7f);
			Burst(player.MountedCenter + direction * 30f, 18, 7f, DustID.Iron);
			Sound(SoundID.Item37 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Iron and lead bows: one arrow heavy enough to knock what it hits over.</summary>
	public class HeavyShot : FamilyArt
	{
		private const float Speed = 20f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.4f;

		protected override int[] Weapons => new int[] { ItemID.IronBow, ItemID.LeadBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 0f, BuffID.Confused);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = 4;
				Main.projectile[index].knockBack *= 4f;
				Main.projectile[index].netUpdate = true;
			}

			Burst(player.MountedCenter, 12, 6f, DustID.Iron);
			Sound(SoundID.Item5 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>
	/// Silver and tungsten shortswords: clean metal, clean work. One long thrust that goes in exactly
	/// where it was pointed, and always finds the weak spot.
	/// </summary>
	public class TrueThrust : FamilyArt
	{
		private const float Speed = 26f;

		protected override WeaponTheme Theme => WeaponTheme.Silver;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.2f;

		protected override int[] Weapons => new int[] { ItemID.SilverShortsword, ItemID.TungstenShortsword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter + direction * 18f, direction * Speed, 0f);

			if (index < Main.maxProjectiles)
			{
				// A thrust goes through a line of them, and never glances off.
				Main.projectile[index].penetrate = 6;
				Main.projectile[index].CritChance = 100;
				Main.projectile[index].netUpdate = true;
			}

			Burst(player.MountedCenter + direction * 30f, 14, 5f, DustID.Silver);
			Sound(SoundID.Item1 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>
	/// Silver and tungsten broadswords: a single cut, placed rather than swung, that opens whatever
	/// it touches.
	/// </summary>
	public class CleanCut : FamilyArt
	{
		private const float Span = 300f;

		protected override WeaponTheme Theme => WeaponTheme.Silver;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.6f;

		protected override int[] Weapons => new int[] { ItemID.SilverBroadsword, ItemID.TungstenBroadsword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Slash(player, item, direction * 12f, Span);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].CritChance = 100;
				Main.projectile[index].netUpdate = true;
			}

			TimeStopGrab();
			Burst(player.MountedCenter + direction * 40f, 16, 6f, DustID.Silver);
			Sound(SoundID.Item71 with { Pitch = 0.3f }, player.Center);
		}

		/// <summary>The instant of drag that makes a clean cut land like one.</summary>
		private static void TimeStopGrab() => Common.Freeze.TimeStop.Grab(6);
	}

	/// <summary>Silver and tungsten bows: one arrow, placed where it will hurt most.</summary>
	public class SilverArrow : FamilyArt
	{
		private const float Speed = 24f;

		protected override WeaponTheme Theme => WeaponTheme.Silver;

		protected override int Cooldown => 210;

		protected override float DamageMultiplier => 2.8f;

		protected override int[] Weapons => new int[] { ItemID.SilverBow, ItemID.TungstenBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 1f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = 2;
				Main.projectile[index].CritChance = 100;
				Main.projectile[index].netUpdate = true;
			}

			Burst(player.MountedCenter, 10, 5f, DustID.Silver);
			Sound(SoundID.Item5 with { Pitch = 0.5f }, player.Center);
		}
	}

	/// <summary>
	/// Gold and platinum broadswords: too soft to fight with and far too expensive to throw. So it
	/// throws money instead, and what misses is lying there to be picked up.
	/// </summary>
	public class Fortune : FamilyArt
	{
		private const int Coins = 14;
		private const float Fan = 0.6f;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Gold;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.GoldBroadsword, ItemID.PlatinumBroadsword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int damage = Damage(player, item);

			for (int i = 0; i < Coins; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(Fan) * Speed * Main.rand.NextFloat(0.8f, 1.25f);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					ProjectileID.GoldCoin, damage, player.GetWeaponKnockback(item), player.whoAmI);

				// Money thrown is not money lost: what finds nobody lands on the floor.
				ArtEmpowerment.Empower(index, 1.2f, refundItem: ItemID.GoldCoin);
			}

			Burst(player.MountedCenter, 18, 6f, DustID.GoldCoin);
			Sound(SoundID.Coins, player.Center);
		}
	}

	/// <summary>
	/// Gold and platinum shortswords: a quick hand. Every enemy it touches is left leaking coins
	/// for a while, and they are worth picking up.
	/// </summary>
	public class LightFingers : FamilyArt
	{
		private const float Reach = 260f;
		private const int MarkTime = 8 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Gold;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.GoldShortsword, ItemID.PlatinumShortsword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, player.MountedCenter) > Reach)
				{
					continue;
				}

				npc.AddBuff(BuffID.Midas, MarkTime);
			}

			Slash(player, item, direction * 10f, 170f);

			Burst(player.MountedCenter, 20, 7f, DustID.GoldCoin);
			Sound(SoundID.Coins, player.Center);
		}
	}

	/// <summary>Gold and platinum bows: one arrow that bursts into a shower of coins.</summary>
	public class GoldenArrow : FamilyArt
	{
		private const int Coins = 10;
		private const float Speed = 19f;

		protected override WeaponTheme Theme => WeaponTheme.Gold;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.GoldBow, ItemID.PlatinumBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int damage = Damage(player, item);

			Bolt(player, item, player.MountedCenter, direction * Speed, 0f, damageScale: 1.6f);

			// The shower it throws up on the way out.
			for (int i = 0; i < Coins; i++)
			{
				Vector2 velocity = direction.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f)) * Main.rand.NextFloat(7f, 13f);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					ProjectileID.SilverCoin, (int)(damage * 0.7f), player.GetWeaponKnockback(item), player.whoAmI);

				ArtEmpowerment.Empower(index, 1.1f, refundItem: ItemID.SilverCoin);
			}

			Burst(player.MountedCenter, 14, 6f, DustID.GoldCoin);
			Sound(SoundID.Item5 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>
	/// The gem staves: one art across the seven of them, wearing the colour of whichever stone is
	/// set in the staff. The beam comes apart into three on the way out.
	/// </summary>
	public class RawPrism : FamilyArt
	{
		private const int Beams = 3;
		private const float Fan = 0.28f;
		private const float Speed = 17f;

		protected override WeaponTheme Theme => WeaponTheme.Crystal;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[]
		{
			ItemID.AmethystStaff, ItemID.TopazStaff, ItemID.SapphireStaff, ItemID.EmeraldStaff,
			ItemID.RubyStaff, ItemID.DiamondStaff, ItemID.AmberStaff,
		};

		/// <summary>Each stone lends the beam its own colour.</summary>
		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.TopazStaff => WeaponTheme.Gold,
				ItemID.SapphireStaff => WeaponTheme.Stardust,
				ItemID.EmeraldStaff => WeaponTheme.Chlorophyte,
				ItemID.RubyStaff => WeaponTheme.Crimson,
				ItemID.DiamondStaff => WeaponTheme.Silver,
				ItemID.AmberStaff => WeaponTheme.Desert,
				_ => WeaponTheme.Crystal,
			};
		}

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Beams; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * 16f, direction.RotatedBy((i - 1) * Fan) * Speed, 1f);
			}

			Burst(player.MountedCenter, 16, 6f, DustID.GemAmethyst, ThemeFor(item));
			Sound(SoundID.Item9, player.Center);
		}
	}
}
