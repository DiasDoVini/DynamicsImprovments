using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Space Gun: the beam stops being a shot and becomes a wall of light going one way.</summary>
	public class MeteorBeam : FamilyArt
	{
		private const int Shots = 6;
		private const float Speed = 24f;
		private const float Spread = 0.05f;

		protected override WeaponTheme Theme => WeaponTheme.Meteor;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.SpaceGun };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				int index = Bolt(player, item, player.MountedCenter + direction * (16f + i * 14f),
					direction.RotatedByRandom(Spread) * Speed, 0f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 90;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 7f, DustID.Vortex);
			Sound(SoundID.Item12, player.Center);
		}
	}

	/// <summary>Meteor Staff: one rock, far too big, dropped where the cursor points.</summary>
	public class Crater : FamilyArt
	{
		private const float DropHeight = 800f;
		private const float BlastRadius = 200f;

		protected override WeaponTheme Theme => WeaponTheme.Meteor;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 3f;

		protected override int[] Weapons => new int[] { ItemID.MeteorStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 target = Main.MouseWorld;

			Projectile.NewProjectile(player.GetSource_ItemUse(item), new Vector2(target.X, target.Y - DropHeight),
				Vector2.UnitY * 28f, ModContent.ProjectileType<SupernovaStar>(), Damage(player, item),
				player.GetWeaponKnockback(item) * 3f, player.whoAmI, target.Y, ProjectileID.Meteor1);

			// The ground stays hot where it comes down.
			Zone(player, item, target, BlastRadius, BuffID.OnFire3, 0.4f);

			Burst(player.MountedCenter, 18, 6f, DustID.Torch);
			Sound(SoundID.Item88, player.Center);
		}
	}

	/// <summary>Demon Bow: an arrow of shadow that comes apart into a hunting flock.</summary>
	public class ShadowFlight : FamilyArt
	{
		private const int Bolts = 7;
		private const float Speed = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Corruption;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.DemonBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Bolts; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Bolts - 1) / 2f) * 0.18f) * Speed
					* Main.rand.NextFloat(0.85f, 1.15f);

				Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.CursedInferno);
			}

			Burst(player.MountedCenter, 18, 6f, DustID.CorruptGibs);
			Sound(SoundID.Item5 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Tendon Bow: arrows that open a wound, and the wound feeds whoever fired them.</summary>
	public class Bloodletting : FamilyArt
	{
		private const int Arrows = 5;
		private const float Speed = 17f;
		private const int Heal = 4;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.TendonBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				Bolt(player, item, player.MountedCenter, direction.RotatedBy((i - 2) * 0.12f) * Speed, 0f, BuffID.Bleeding);
			}

			// The blood it draws comes back down the string.
			player.statLife = System.Math.Min(player.statLife + Heal * Arrows, player.statLifeMax2);
			player.HealEffect(Heal * Arrows);

			Burst(player.MountedCenter, 18, 6f, DustID.Blood);
			Sound(SoundID.Item5 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>The Meatball: the ball comes off the chain and keeps bouncing on its own.</summary>
	public class LooseMeat : FamilyArt
	{
		private const int Balls = 3;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.TheMeatball };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Balls; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - 1) * 0.35f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.Bleeding);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 420;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Blood);
			Sound(SoundID.Item1 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Molten Fury: an arrow that leaves the ground burning all the way along its flight.</summary>
	public class BurningArrow : FamilyArt
	{
		private const float Speed = 20f;
		private const int Pools = 4;
		private const float PoolStep = 110f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[] { ItemID.MoltenFury };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 0f, BuffID.OnFire3);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = 3;
				Main.projectile[index].netUpdate = true;
			}

			// Fire dropped along the line it flies, wherever there is ground to take it.
			for (int i = 1; i <= Pools; i++)
			{
				Vector2 ahead = player.MountedCenter + direction * (i * PoolStep);

				if (Ground(ahead) is Vector2 floor)
				{
					Projectile.NewProjectile(player.GetSource_ItemUse(item), floor - new Vector2(0f, 24f), Vector2.Zero,
						ModContent.ProjectileType<FlameCarpet>(), (int)(Damage(player, item) * 0.4f), 0f, player.whoAmI);
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Torch);
			Sound(SoundID.Item5 with { Pitch = -0.3f }, player.Center);
		}

		/// <summary>The floor under a point, if there is one within a few tiles.</summary>
		internal static Vector2? Ground(Vector2 from, int reach = 12)
		{
			Point tile = from.ToTileCoordinates();

			for (int step = 0; step < reach; step++)
			{
				int y = tile.Y + step;

				if (WorldGen.InWorld(tile.X, y, 5) && WorldGen.SolidTile(tile.X, y))
				{
					return new Vector2(from.X, y * 16f);
				}
			}

			return null;
		}
	}

	/// <summary>Phoenix Blaster: every barrel at once, and all of it on fire.</summary>
	public class Phoenix : FamilyArt
	{
		private const int Shots = 10;
		private const float Speed = 19f;
		private const float Fan = 0.45f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.PhoenixBlaster };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Shots - 1) / 2f) * (Fan / Shots) * 2f) * Speed;

				Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.OnFire);
			}

			Burst(player.MountedCenter, 20, 8f, DustID.Torch);
			Sound(SoundID.Item11 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Flamarang: thrown so hard it drags a line of fire out behind it and back.</summary>
	public class FireLoop : FamilyArt
	{
		private const float Speed = 16f;
		private const float Radius = 150f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.Flamarang };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			// It goes out, and the ring of fire it drops on the way stays behind.
			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 3f, BuffID.OnFire3);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = 300;
				Main.projectile[index].netUpdate = true;
			}

			Zone(player, item, player.MountedCenter + direction * 180f, Radius, BuffID.OnFire3, 0.5f);

			Burst(player.MountedCenter, 18, 7f, DustID.Torch);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Imp Staff: the whole nest comes out at once, and goes back in shortly after.</summary>
	public class ImpLegion : FamilyArt
	{
		private const int Imps = 5;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 480;

		protected override float DamageMultiplier => 1f;

		protected override int[] Weapons => new int[] { ItemID.ImpStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Imps; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(60f, 40f);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), at, Vector2.Zero,
					ProjectileID.FlyingImp, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					// Borrowed help: they take no slot and do not stay.
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Torch);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Sunfury: the ball swings so wide it becomes a sun, and everything falls toward it.</summary>
	public class MoltenSun : FamilyArt
	{
		private const float Radius = 220f;
		private const float Pull = 0.5f;
		private const int Lifetime = 300;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.Sunfury };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			Vector2 at = player.MountedCenter + direction * 140f;

			int index = Zone(player, item, at, Radius, BuffID.OnFire3);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			// Whatever is loose nearby is dragged into it.
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.boss || npc.knockBackResist <= 0f)
				{
					continue;
				}

				Vector2 toward = at - npc.Center;

				if (toward.Length() < Radius * 2f)
				{
					npc.velocity += toward.SafeNormalize(Vector2.Zero) * Pull * npc.knockBackResist * 8f;
					npc.netUpdate = true;
				}
			}

			ArtCamera.Shake(player.Center, 6f);
			Burst(at, 26, 8f, DustID.Torch);
			Sound(SoundID.Item74, player.Center);
		}
	}

	/// <summary>Dark Lance: driven so far forward that the fire follows it in.</summary>
	public class BurningLance : FamilyArt
	{
		private const float Reach = 380f;
		private const float Speed = 30f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.4f;

		protected override int[] Weapons => new int[] { ItemID.DarkLance };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter + direction * 20f, direction * Speed, 0f, BuffID.OnFire3);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = (int)(Reach / Speed);
				Main.projectile[index].netUpdate = true;
			}

			Slash(player, item, direction * 10f, 130f, 0.7f);

			Burst(player.MountedCenter + direction * 40f, 14, 6f, DustID.Torch);
			Sound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Flower of Fire: one bloom thrown up, which opens into eight.</summary>
	public class FireBloom : FamilyArt
	{
		private const int Petals = 8;
		private const float Speed = 13f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.FlowerofFire };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			Vector2 at = player.MountedCenter + direction * 120f;

			for (int i = 0; i < Petals; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Petals).ToRotationVector2() * Speed;

				Bolt(player, item, at, velocity, 3f, BuffID.OnFire3);
			}

			Burst(at, 24, 8f, DustID.Torch);
			Sound(SoundID.Item34, player.Center);
		}
	}
}
