using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>The first hardmode pair: cobalt is speed, palladium is the wound closing behind it.</summary>
	public abstract class CobaltFamily : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Cobalt;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type is ItemID.PalladiumSword or ItemID.PalladiumPike or ItemID.PalladiumRepeater
				? WeaponTheme.Crimson
				: WeaponTheme.Cobalt;
		}

		/// <summary>Palladium mends what it costs; cobalt does not.</summary>
		protected static void Mend(Player player, Item item)
		{
			if (item.type is ItemID.PalladiumSword or ItemID.PalladiumPike or ItemID.PalladiumRepeater)
			{
				player.AddBuff(BuffID.RapidHealing, 8 * 60);
			}
		}
	}

	/// <summary>Cobalt and palladium swords: a run nobody can follow, with the blade already out.</summary>
	public class Momentum : CobaltFamily
	{
		private const float Speed = 26f;
		private const float Span = 190f;
		private const int Cuts = 3;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.CobaltSword, ItemID.PalladiumSword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			if (!IsPhantomActivation)
			{
				player.velocity = direction * Speed;
				player.fallStart = (int)(player.position.Y / 16f);
				player.immune = true;
				player.immuneTime = 30;
			}

			// Cuts left standing along the line of the run.
			for (int i = 0; i < Cuts; i++)
			{
				Slash(player, item, direction * (3f + i * 3f), Span);
			}

			Mend(player, item);

			Burst(player.MountedCenter, 18, 7f, DustID.Electric, ThemeFor(item));
			Sound(SoundID.Item24, player.Center);
		}
	}

	/// <summary>Cobalt and palladium polearms: the haft goes round and takes the room with it.</summary>
	public class Whirl : CobaltFamily
	{
		private const float Radius = 200f;
		private const int Lifetime = 180;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.CobaltNaginata, ItemID.PalladiumPike };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			int index = Zone(player, item, player.MountedCenter, Radius);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			Mend(player, item);

			Burst(player.MountedCenter, 24, 9f, DustID.Electric, ThemeFor(item));
			Sound(SoundID.Item1 with { Pitch = 0.2f }, player.Center);
		}
	}

	/// <summary>Cobalt and palladium repeaters: the whole magazine in one breath.</summary>
	public class PiercingBurst : CobaltFamily
	{
		private const int Shots = 8;
		private const float Speed = 22f;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.CobaltRepeater, ItemID.PalladiumRepeater };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				int index = Bolt(player, item, player.MountedCenter + direction * (i * 8f),
					direction.RotatedByRandom(0.05f) * Speed, 0f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 3;
					Main.projectile[index].netUpdate = true;
				}
			}

			Mend(player, item);

			Burst(player.MountedCenter, 14, 6f, DustID.Electric, ThemeFor(item));
			Sound(SoundID.Item5 with { Pitch = 0.2f }, player.Center);
		}
	}

	/// <summary>The second pair: mythril grows, orichalcum blooms. Both of them flower.</summary>
	public abstract class MythrilFamily : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Mythril;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type is ItemID.OrichalcumSword or ItemID.OrichalcumHalberd or ItemID.OrichalcumRepeater
				? WeaponTheme.Adamantite
				: WeaponTheme.Mythril;
		}
	}

	/// <summary>Mythril and orichalcum swords: petals turn around the holder and go hunting.</summary>
	public class Petals : MythrilFamily
	{
		private const int Count = 10;
		private const float Speed = 11f;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.MythrilSword, ItemID.OrichalcumSword };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Count; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Count).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 360;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 6f, DustID.GrassBlades, ThemeFor(item));
			Sound(SoundID.Item9, player.Center);
		}
	}

	/// <summary>Mythril and orichalcum halberds: one sweep that takes the whole half-circle.</summary>
	public class Reaping : MythrilFamily
	{
		private const float Span = 340f;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.2f;

		protected override int[] Weapons => new int[] { ItemID.MythrilHalberd, ItemID.OrichalcumHalberd };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			Slash(player, item, direction * 11f, Span);
			Slash(player, item, direction.RotatedBy(0.5f) * 8f, Span * 0.7f, 0.6f);
			Slash(player, item, direction.RotatedBy(-0.5f) * 8f, Span * 0.7f, 0.6f);

			Burst(player.MountedCenter + direction * 50f, 20, 7f, DustID.GrassBlades, ThemeFor(item));
			Sound(SoundID.Item71, player.Center);
		}
	}

	/// <summary>Mythril and orichalcum repeaters: arrows that open into petals on the way.</summary>
	public class FloweringShot : MythrilFamily
	{
		private const int Arrows = 4;
		private const int PetalsEach = 4;
		private const float Speed = 20f;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.MythrilRepeater, ItemID.OrichalcumRepeater };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				Vector2 aim = direction.RotatedBy((i - (Arrows - 1) / 2f) * 0.14f);

				Bolt(player, item, player.MountedCenter, aim * Speed, 0f);

				for (int petal = 0; petal < PetalsEach; petal++)
				{
					Bolt(player, item, player.MountedCenter + aim * 60f,
						aim.RotatedByRandom(0.7f) * Main.rand.NextFloat(6f, 10f), 1f, damageScale: 0.5f);
				}
			}

			Burst(player.MountedCenter, 18, 6f, DustID.GrassBlades, ThemeFor(item));
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>The last pair before the Hallow: adamantite shatters, titanium cuts clean.</summary>
	public abstract class AdamantiteFamily : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Adamantite;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type is ItemID.TitaniumSword or ItemID.TitaniumTrident or ItemID.TitaniumRepeater
				? WeaponTheme.Silver
				: WeaponTheme.Adamantite;
		}
	}

	/// <summary>Adamantite and titanium swords: the ground itself takes the blow and cracks.</summary>
	public class Shockwave : AdamantiteFamily
	{
		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.AdamantiteSword, ItemID.TitaniumSword };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			float way = direction.X >= 0f ? 1f : -1f;

			// The crack runs out along the floor, both ways from where the blade lands.
			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<LavaFissure>(), Damage(player, item),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			Slash(player, item, direction * 6f, 260f);

			ArtCamera.Shake(player.Center, 8f);
			Burst(player.Bottom, 24, 8f, DustID.Stone, ThemeFor(item));
			Sound(SoundID.Item70, player.Center);
		}
	}

	/// <summary>Adamantite and titanium polearms: three of them thrown, not one held.</summary>
	public class TridentThrow : AdamantiteFamily
	{
		private const int Spears = 3;
		private const float Speed = 28f;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.AdamantiteGlaive, ItemID.TitaniumTrident };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Spears; i++)
			{
				Vector2 from = player.MountedCenter + direction.RotatedBy(MathHelper.PiOver2) * ((i - 1) * 30f);

				int index = Bolt(player, item, from, direction * Speed, 0f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 5;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter + direction * 40f, 16, 7f, DustID.Stone, ThemeFor(item));
			Sound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Adamantite and titanium repeaters: arrows that come apart into shrapnel.</summary>
	public class Fragmentation : AdamantiteFamily
	{
		private const int Arrows = 3;
		private const int Shards = 6;
		private const float Speed = 21f;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.AdamantiteRepeater, ItemID.TitaniumRepeater };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				Vector2 aim = direction.RotatedBy((i - 1) * 0.12f);

				Bolt(player, item, player.MountedCenter, aim * Speed, 0f);
			}

			// The shrapnel thrown wide as they leave.
			for (int i = 0; i < Shards; i++)
			{
				Bolt(player, item, player.MountedCenter, direction.RotatedByRandom(0.6f) * Main.rand.NextFloat(9f, 15f),
					3f, damageScale: 0.6f);
			}

			Burst(player.MountedCenter, 18, 7f, DustID.Stone, ThemeFor(item));
			Sound(SoundID.Item5 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Hallowed Repeater: a pillar of light let down on whatever the cursor is over.</summary>
	public class Judgement : FamilyArt
	{
		private const float Radius = 170f;
		private const int Lifetime = 180;
		private const int BlindTime = 300;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[] { ItemID.HallowedRepeater };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			Vector2 at = Main.MouseWorld;

			int index = Zone(player, item, at, Radius, BuffID.Blackout);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			// The column itself, driven straight down into the ground.
			for (int i = 0; i < 6; i++)
			{
				Bolt(player, item, at - new Vector2(0f, 500f - i * 80f), Vector2.UnitY * 26f, 0f, BuffID.Blackout, 0.7f);
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && Vector2.Distance(npc.Center, at) < Radius)
				{
					npc.AddBuff(BuffID.Blackout, BlindTime);
				}
			}

			Burst(at, 26, 8f, DustID.AncientLight);
			Sound(SoundID.Item29, player.Center);
		}
	}

	/// <summary>Durendal: the lash goes out as light and jumps on from whatever it finds.</summary>
	public class ChainedLight : FamilyArt
	{
		private const float Speed = 22f;
		private const int Jumps = 6;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.SwordWhip };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 1f);

			if (index < Main.maxProjectiles)
			{
				ArtEmpowerment.Empower(index, 1.3f, chainJumps: Jumps);
			}

			Burst(player.MountedCenter, 18, 7f, DustID.AncientLight);
			Sound(SoundID.Item152 with { Pitch = 0.2f }, player.Center);
		}
	}

	/// <summary>Hallowed Jousting Lance: the charge it was made for, without the mount.</summary>
	public class HolyCharge : FamilyArt
	{
		private const float Speed = 30f;
		private const float Span = 200f;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 2.4f;

		protected override int[] Weapons => new int[] { ItemID.HallowJoustingLance };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			if (!IsPhantomActivation)
			{
				player.velocity = direction * Speed;
				player.fallStart = (int)(player.position.Y / 16f);
				player.immune = true;
				player.immuneTime = 40;
			}

			Slash(player, item, direction * 12f, Span);
			Bolt(player, item, player.MountedCenter + direction * 40f, direction * Speed, 0f, BuffID.Blackout, 0.8f);

			Burst(player.MountedCenter, 22, 8f, DustID.AncientLight);
			Sound(SoundID.Item122, player.Center);
		}
	}

	/// <summary>Light Disc: all of them at once, and none of them stops at the first wall.</summary>
	public class RadiantDiscs : FamilyArt
	{
		private const int Discs = 6;
		private const float Speed = 17f;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.LightDisc };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Discs; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Discs - 1) / 2f) * 0.22f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 400;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 7f, DustID.AncientLight);
			Sound(SoundID.Item1 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Optic Staff: both eyes again, and then two more of each.</summary>
	public class TwinEyes : FamilyArt
	{
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.OpticStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int[] twins = { ProjectileID.Retanimini, ProjectileID.Spazmamini };

			foreach (int twin in twins)
			{
				for (int i = 0; i < 2; i++)
				{
					int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
						player.MountedCenter + Main.rand.NextVector2Circular(50f, 40f), Vector2.Zero,
						twin, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

					if (index < Main.maxProjectiles)
					{
						Main.projectile[index].minionSlots = 0f;
						Main.projectile[index].timeLeft = Lifetime;
						Main.projectile[index].netUpdate = true;
					}
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.AncientLight);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>
	/// Chlorophyte Claymore: the hedge the jungle would grow if it had a moment. Cages of leaf grow
	/// around whatever is standing there and are taken away again afterwards.
	/// </summary>
	public class Hedge : FamilyArt
	{
		private const float Reach = 500f;
		private const int MaxCages = 4;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 480;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ChlorophyteClaymore };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			int cages = 0;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (cages >= MaxCages)
				{
					break;
				}

				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, Main.MouseWorld) > Reach)
				{
					continue;
				}

				Projectile.NewProjectile(player.GetSource_ItemUse(item), npc.Center, Vector2.Zero,
					ModContent.ProjectileType<LeafCage>(), Damage(player, item),
					player.GetWeaponKnockback(item), player.whoAmI);

				cages++;
			}

			// With nobody to cage, the hedge grows where it was aimed anyway.
			if (cages == 0)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(item), Main.MouseWorld, Vector2.Zero,
					ModContent.ProjectileType<LeafCage>(), Damage(player, item),
					player.GetWeaponKnockback(item), player.whoAmI);
			}

			Burst(Main.MouseWorld, 26, 7f, DustID.GrassBlades);
			Sound(SoundID.Grass, player.Center);
		}
	}

	/// <summary>Chlorophyte Saber: the spores it throws off hang in the air and spread.</summary>
	public class SporeCloud : FamilyArt
	{
		private const int Clouds = 3;
		private const float Radius = 150f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.ChlorophyteSaber };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Clouds; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 130f), Radius, BuffID.Poisoned, 0.8f);
			}

			Burst(player.MountedCenter, 22, 7f, DustID.JungleSpore);
			Sound(SoundID.Item17, player.Center);
		}
	}

	/// <summary>Chlorophyte Partisan: the thrust puts down a root, and the root grows.</summary>
	public class Sprout : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[] { ItemID.ChlorophytePartisan };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			float way = direction.X >= 0f ? 1f : -1f;

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<ThornRoots>(), Damage(player, item),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			Bolt(player, item, player.MountedCenter + direction * 20f, direction * 28f, 0f, BuffID.Poisoned);

			Burst(player.MountedCenter + direction * 40f, 18, 6f, DustID.GrassBlades);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Chlorophyte Shotbow: a swarm of leaves instead of arrows, and every one of them hunts.</summary>
	public class LeafSwarm : FamilyArt
	{
		private const int Leaves = 12;
		private const float Speed = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.ChlorophyteShotbow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Leaves; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.5f) * Speed * Main.rand.NextFloat(0.8f, 1.2f);

				Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.Poisoned);
			}

			Burst(player.MountedCenter, 20, 7f, DustID.GrassBlades);
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>Venom Staff: the venom stops being thrown and starts being left lying about.</summary>
	public class VenomPool : FamilyArt
	{
		private const int Pools = 4;
		private const float Radius = 140f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.VenomStaff, ItemID.PoisonStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Pools; i++)
			{
				Vector2 spot = at + Main.rand.NextVector2Circular(180f, 90f);

				Zone(player, item, spot, Radius, item.type == ItemID.VenomStaff ? BuffID.Venom : BuffID.Poisoned, 0.8f);
			}

			Burst(at, 24, 7f, DustID.JungleSpore);
			Sound(SoundID.Item17, player.Center);
		}
	}
}
