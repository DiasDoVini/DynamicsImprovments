using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>The fish spears: driven forward hard enough to take the water with them.</summary>
	public class FishCharge : FamilyArt
	{
		private const float Speed = 30f;
		private const float Reach = 340f;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2.1f;

		protected override int[] Weapons => new int[] { ItemID.Swordfish, ItemID.ObsidianSwordfish };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			if (!IsPhantomActivation)
			{
				player.velocity = direction * 18f;
				player.fallStart = (int)(player.position.Y / 16f);
			}

			int index = Bolt(player, item, player.MountedCenter + direction * 20f, direction * Speed, 0f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = (int)(Reach / Speed);
				Main.projectile[index].netUpdate = true;
			}

			Slash(player, item, direction * 9f, 150f, 0.6f);

			Burst(player.MountedCenter + direction * 40f, 18, 7f, DustID.Water);
			Sound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Bladetongue: the ichor stops spitting and starts pouring.</summary>
	public class IchorTide : FamilyArt
	{
		private const int Pools = 4;
		private const float Radius = 140f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.Bladetongue };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Pools; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 120f), Radius, BuffID.Ichor, 0.8f);
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Ichor);
			Sound(SoundID.Item17, player.Center);
		}
	}

	/// <summary>Falcon Blade: short, quick and far too many of them.</summary>
	public class FalconFlurry : FamilyArt
	{
		private const int Cuts = 7;
		private const float Span = 140f;

		protected override WeaponTheme Theme => WeaponTheme.Silver;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 0.9f;

		protected override int[] Weapons => new int[] { ItemID.FalconBlade, ItemID.Gladius };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Cuts; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.35f) * Main.rand.NextFloat(6f, 11f);

				Slash(player, item, velocity, Span);
			}

			Burst(player.MountedCenter + direction * 30f, 18, 7f, DustID.Silver);
			Sound(SoundID.Item1 with { Pitch = 0.5f }, player.Center);
		}
	}

	/// <summary>Crystal Serpent: the serpent comes apart into every shard it was made of.</summary>
	public class ShardBurst : FamilyArt
	{
		private const int Shards = 16;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Crystal;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.CrystalSerpent, ItemID.CrystalVileShard };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Shards; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.8f) * Speed * Main.rand.NextFloat(0.7f, 1.3f);

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 240;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 24, 8f, DustID.PinkCrystalShard);
			Sound(SoundID.Item27, player.Center);
		}
	}

	/// <summary>Aqua Scepter: the shower stops being pointed and simply falls.</summary>
	public class Downpour : FamilyArt
	{
		private const float Radius = 220f;
		private const int Lifetime = 420;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.AquaScepter };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int index = Zone(player, item, Main.MouseWorld, Radius, BuffID.Wet);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			Burst(Main.MouseWorld, 24, 7f, DustID.Water);
			Sound(SoundID.Item13, player.Center);
		}
	}

	/// <summary>Water Bolt: the bolts stop losing speed and never stop bouncing.</summary>
	public class EndlessBolt : FamilyArt
	{
		private const int Bolts = 6;
		private const float Speed = 13f;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.WaterBolt };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Bolts; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - (Bolts - 1) / 2f) * 0.22f) * Speed, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 600;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 7f, DustID.Water);
			Sound(SoundID.Item20, player.Center);
		}
	}

	/// <summary>Hellwing Bow: the whole roost, and every one of them finds somebody.</summary>
	public class BatRoost : FamilyArt
	{
		private const int Bats = 12;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.HellwingBow, ItemID.BatScepter };

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			Vector2 direction = Face(player);

			for (int i = 0; i < Bats; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.9f) * Speed * Main.rand.NextFloat(0.7f, 1.2f);

				Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.OnFire);
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Torch);
			Sound(SoundID.Item5 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Shadowbeam Staff: the beam keeps going, and walls are no longer its business.</summary>
	public class SpectralBeam : FamilyArt
	{
		private const int Beams = 5;
		private const float Speed = 32f;

		protected override WeaponTheme Theme => WeaponTheme.Spectre;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ShadowbeamStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Beams; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 2) * 0.1f) * Speed, 0f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].tileCollide = false;
					Main.projectile[index].timeLeft = 40;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 8f, DustID.ShadowbeamStaff);
			Sound(SoundID.Item72, player.Center);
		}
	}

	/// <summary>Inferno Fork: the pit opens where it was pointed and stays open.</summary>
	public class InfernoPit : FamilyArt
	{
		private const int Pits = 3;
		private const float Radius = 170f;
		private const int Lifetime = 420;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.InfernoFork };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Pits; i++)
			{
				Vector2 at = Main.MouseWorld + Main.rand.NextVector2Circular(200f, 100f);

				int index = Zone(player, item, at, Radius, BuffID.OnFire3, 0.9f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(Main.MouseWorld, 26, 8f, DustID.Torch);
			Sound(SoundID.Item34, player.Center);
		}
	}

	/// <summary>Spectre Staff: the souls it throws come back with something for the thrower.</summary>
	public class SoulHarvest : FamilyArt
	{
		private const int Souls = 8;
		private const float Speed = 14f;
		private const int Heal = 3;

		protected override WeaponTheme Theme => WeaponTheme.Spectre;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.SpectreStaff, ItemID.SoulDrain };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Souls; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Souls - 1) / 2f) * 0.17f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].tileCollide = false;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			// What the souls bring back.
			player.statLife = System.Math.Min(player.statLife + Heal * Souls, player.statLifeMax2);
			player.HealEffect(Heal * Souls);

			Burst(player.MountedCenter, 22, 7f, DustID.Ghost);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Paladin's Hammer: thrown so hard it comes back through everything twice.</summary>
	public class PaladinThrow : FamilyArt
	{
		private const int Hammers = 3;
		private const float Speed = 18f;

		protected override WeaponTheme Theme => WeaponTheme.Spectre;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.9f;

		protected override int[] Weapons => new int[] { ItemID.PaladinsHammer };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Hammers; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 1) * 0.28f) * Speed, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 420;
					Main.projectile[index].netUpdate = true;
				}
			}

			// A paladin's hammer comes with a paladin's guard.
			player.AddBuff(BuffID.Endurance, 8 * 60);

			ArtCamera.Shake(player.Center, 5f);
			Burst(player.MountedCenter, 18, 7f, DustID.Iron);
			Sound(SoundID.Item1 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Sniper Rifle: one shot, and the view goes with it.</summary>
	public class PerfectShot : FamilyArt
	{
		private const float Speed = 44f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 480;

		protected override float DamageMultiplier => 3f;

		protected override int[] Weapons => new int[] { ItemID.SniperRifle };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 0f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].CritChance = 100;
				Main.projectile[index].timeLeft = 90;
				Main.projectile[index].netUpdate = true;
			}

			Common.Freeze.TimeStop.Grab(8);
			ArtCamera.Shake(player.Center, 9f);
			Burst(player.MountedCenter + direction * 40f, 16, 9f, DustID.Smoke);
			Sound(SoundID.Item40, player.Center);
		}
	}

	/// <summary>Magnet Sphere: the sphere is left hanging and everything near it is fair game.</summary>
	public class MagnetField : FamilyArt
	{
		private const float Radius = 200f;
		private const int Lifetime = 480;

		protected override WeaponTheme Theme => WeaponTheme.Storm;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.MagnetSphere };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int index = Zone(player, item, Main.MouseWorld, Radius, BuffID.Electrified);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			Burst(Main.MouseWorld, 24, 7f, DustID.Electric);
			Sound(SoundID.Item92, player.Center);
		}
	}

	/// <summary>Daedalus Stormbow: the whole quiver, thrown out in one wide arc.</summary>
	public class StormArc : FamilyArt
	{
		private const int Arrows = 14;
		private const float Speed = 20f;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.DaedalusStormbow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Arrows - 1) / 2f) * 0.1f) * Speed
					* Main.rand.NextFloat(0.9f, 1.1f);

				Bolt(player, item, player.MountedCenter, velocity, 0f);
			}

			Burst(player.MountedCenter, 20, 7f, DustID.AncientLight);
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>Clinger Staff: the wall of cursed flame, put up wherever it is wanted.</summary>
	public class CursedWall : FamilyArt
	{
		private const int Sections = 5;
		private const float Radius = 120f;
		private const int Lifetime = 480;

		protected override WeaponTheme Theme => WeaponTheme.Corruption;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.ClingerStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Sections; i++)
			{
				int index = Zone(player, item, at - new Vector2(0f, i * 110f), Radius, BuffID.CursedInferno, 0.8f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(at, 24, 7f, DustID.CursedTorch);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Fetid Baghnakhs: the fastest thing in the game, made faster.</summary>
	public class ThousandCuts : FamilyArt
	{
		private const int Cuts = 10;
		private const float Span = 110f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 0.8f;

		protected override int[] Weapons => new int[] { ItemID.FetidBaghnakhs, ItemID.BladedGlove };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Cuts; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.45f) * Main.rand.NextFloat(4f, 9f);

				Slash(player, item, velocity, Span);
			}

			Common.Freeze.TimeStop.Grab(5);
			Burst(player.MountedCenter + direction * 30f, 22, 8f, DustID.Blood);
			Sound(SoundID.Item1 with { Pitch = 0.6f }, player.Center);
		}
	}

	/// <summary>Magic Dagger: a fan of them, and they keep coming back.</summary>
	public class DaggerFan : FamilyArt
	{
		private const int Daggers = 9;
		private const float Speed = 19f;

		protected override WeaponTheme Theme => WeaponTheme.Crystal;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.MagicDagger };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Daggers; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - (Daggers - 1) / 2f) * 0.16f) * Speed, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 360;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.PinkCrystalShard);
			Sound(SoundID.Item9, player.Center);
		}
	}
}
