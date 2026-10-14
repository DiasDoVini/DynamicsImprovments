using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>The early boomerangs: thrown all at once and left circling.</summary>
	public class BoomerangRing : FamilyArt
	{
		private const int Thrown = 6;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Wood;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.EnchantedBoomerang => WeaponTheme.Hallowed,
				ItemID.Shroomerang => WeaponTheme.Shroomite,
				ItemID.Trimarang => WeaponTheme.Crystal,
				_ => WeaponTheme.Wood,
			};
		}

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[]
		{
			ItemID.WoodenBoomerang, ItemID.EnchantedBoomerang, ItemID.Shroomerang, ItemID.Trimarang,
		};

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Thrown; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Thrown).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 360;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.WoodFurniture, ThemeFor(item));
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>The plain spear and the trident: reach, and nothing but reach.</summary>
	public class LongReach : FamilyArt
	{
		private const float Speed = 30f;
		private const float Reach = 320f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type == ItemID.Trident ? WeaponTheme.Marine : WeaponTheme.Iron;
		}

		protected override int Cooldown => 210;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.Spear, ItemID.Trident, ItemID.TentacleSpike };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter + direction * 18f, direction * Speed, 0f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = (int)(Reach / Speed);
				Main.projectile[index].netUpdate = true;
			}

			Slash(player, item, direction * 8f, 130f, 0.6f);

			Burst(player.MountedCenter + direction * 40f, 14, 6f, DustID.Iron, ThemeFor(item));
			Sound(SoundID.Item1 with { Pitch = -0.1f }, player.Center);
		}
	}

	/// <summary>
	/// The old powder guns: one barrel, one charge, and every grain of it going off at once.
	/// </summary>
	public class BlackPowder : FamilyArt
	{
		private const int Pellets = 8;
		private const float Speed = 24f;
		private const float Fan = 0.35f;
		private const float Recoil = 8f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[]
		{
			ItemID.Musket, ItemID.TheUndertaker, ItemID.Boomstick, ItemID.Handgun,
			ItemID.FlintlockPistol, ItemID.Minishark, ItemID.Shotgun, ItemID.TacticalShotgun,
		};

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Pellets; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Pellets - 1) / 2f) * (Fan / Pellets) * 2f)
					* Speed * Main.rand.NextFloat(0.85f, 1.15f);

				Bolt(player, item, player.MountedCenter, velocity, 0f);
			}

			if (!IsPhantomActivation)
			{
				player.velocity -= direction * Recoil;
			}

			ArtCamera.Shake(player.Center, 6f);
			Burst(player.MountedCenter + direction * 30f, 20, 8f, DustID.Smoke);
			Sound(SoundID.Item36, player.Center);
		}
	}

	/// <summary>Pulse Bow and the Fireworks Launcher: the shot that lights the whole sky.</summary>
	public class Skyburst : FamilyArt
	{
		private const int Shots = 7;
		private const float Speed = 22f;
		private const float Radius = 130f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.PulseBow, ItemID.FireworksLauncher };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Bolt(player, item, player.MountedCenter, direction.RotatedBy((i - 3) * 0.13f) * Speed, 0f);
			}

			Zone(player, item, player.MountedCenter + direction * 260f, Radius, 0, 0.8f);

			Burst(player.MountedCenter, 22, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item92, player.Center);
		}
	}

	/// <summary>The lesser whips: the lash goes out as many, and they all come back.</summary>
	public class LashStorm : FamilyArt
	{
		private const int Lashes = 8;
		private const float Span = 150f;

		protected override WeaponTheme Theme => WeaponTheme.Bone;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.FireWhip => WeaponTheme.Hellstone,
				ItemID.MaceWhip => WeaponTheme.Hallowed,
				_ => WeaponTheme.Bone,
			};
		}

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.BoneWhip, ItemID.FireWhip, ItemID.MaceWhip };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Lashes; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Lashes - 1) / 2f) * 0.22f) * 9f;

				Slash(player, item, velocity, Span);
			}

			Burst(player.MountedCenter + direction * 40f, 20, 7f, DustID.Bone, ThemeFor(item));
			Sound(SoundID.Item152, player.Center);
		}
	}

	/// <summary>The lesser summon staves: everything they can call, called at once.</summary>
	public class LesserCall : FamilyArt
	{
		private const int Called = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[]
		{
			ItemID.SpiderStaff, ItemID.SlimeStaff, ItemID.StormTigerStaff, ItemID.DeadlySphereStaff,
		};

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int summon = item.type switch
			{
				ItemID.SlimeStaff => ProjectileID.BabySlime,
				ItemID.StormTigerStaff => ProjectileID.StormTigerGem,
				ItemID.DeadlySphereStaff => ProjectileID.DeadlySphere,
				_ => ProjectileID.VenomSpider,
			};

			for (int i = 0; i < Called; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(60f, 40f), Vector2.Zero,
					summon, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.JungleSpore);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Stardust Dragon Staff: the dragon, and then another two of it.</summary>
	public class DragonCoil : FamilyArt
	{
		private const int Dragons = 2;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Stardust;

		protected override int Cooldown => 540;

		protected override int[] Weapons => new int[] { ItemID.StardustDragonStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Dragons; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(60f, 40f), Vector2.Zero,
					ProjectileID.StardustDragon1, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 26, 8f, DustID.AncientLight);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Rainbow Gun and the Princess's own: colour, thrown about with intent.</summary>
	public class RainbowFan : FamilyArt
	{
		private const int Beams = 8;
		private const float Speed = 15f;
		private const int Lifetime = 300;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.RainbowGun, ItemID.PrincessWeapon, ItemID.SparkleGuitar };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Beams; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - (Beams - 1) / 2f) * 0.2f) * Speed, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 26, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item122 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>Unholy Trident and the Spirit Flame: the dead do the asking.</summary>
	public class RestlessFlame : FamilyArt
	{
		private const int Flames = 10;
		private const float Speed = 13f;

		protected override WeaponTheme Theme => WeaponTheme.Shadow;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.UnholyTrident, ItemID.SpiritFlame, ItemID.DemonScythe };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Flames; i++)
			{
				Vector2 from = player.MountedCenter + Main.rand.NextVector2Circular(200f, 140f);
				Vector2 velocity = (Main.MouseWorld - from).SafeNormalize(Vector2.UnitX) * Speed;

				int index = Bolt(player, item, from, velocity, 1f, BuffID.CursedInferno);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].tileCollide = false;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 24, 7f, DustID.Shadowflame);
			Sound(SoundID.Item8 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>The Wand of Sparking and its kin: the first spell anyone learns, overdone.</summary>
	public class SparkStorm : FamilyArt
	{
		private const int Sparks = 14;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 180;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.WandofSparking, ItemID.WandofFrosting };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			int debuff = item.type == ItemID.WandofFrosting ? BuffID.Frostburn : BuffID.OnFire;

			for (int i = 0; i < Sparks; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.6f) * Speed * Main.rand.NextFloat(0.7f, 1.3f);

				Bolt(player, item, player.MountedCenter, velocity, 3f, debuff);
			}

			Burst(player.MountedCenter, 18, 7f, DustID.Torch);
			Sound(SoundID.Item9, player.Center);
		}
	}

	/// <summary>
	/// The odds and ends that fight anyway: the scissors, the stick, the waffle iron and the shield.
	/// Whatever they are, they are swung hard.
	/// </summary>
	public class OddSwing : FamilyArt
	{
		private const int Cuts = 5;
		private const float Span = 190f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[]
		{
			ItemID.StylistKilLaKillScissorsIWish, ItemID.TaxCollectorsStickOfDoom, ItemID.WaffleIron,
			ItemID.BouncingShield, ItemID.Sickle, ItemID.BoneGlove,
		};

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Cuts; i++)
			{
				Slash(player, item, direction.RotatedBy((i - 2) * 0.28f) * (7f + i), Span);
			}

			Burst(player.MountedCenter + direction * 35f, 18, 7f, DustID.Iron);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Proximity Mine Launcher: the whole belt, laid out in a line.</summary>
	public class Minefield2 : FamilyArt
	{
		private const int Mines = 6;
		private const float Radius = 120f;
		private const int Lifetime = 600;

		protected override WeaponTheme Theme => WeaponTheme.Martian;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.ProximityMineLauncher };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Mines; i++)
			{
				int index = Zone(player, item, player.MountedCenter + direction * (i * 110f), Radius, 0, 0.9f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 7f, DustID.Smoke);
			Sound(SoundID.Item62, player.Center);
		}
	}

	/// <summary>
	/// The crafted yoyos, each in the colours of whatever it was made from: the string is let out
	/// to its full length and the yoyo taken all the way round the player.
	/// </summary>
	public class AroundTheWorld : FamilyArt
	{
		private const int Sweeps = 8;
		private const float Span = 220f;
		private const float Radius = 190f;

		protected override WeaponTheme Theme => WeaponTheme.Wood;

		protected override WeaponTheme ThemeFor(Item item)
		{
			return item.type switch
			{
				ItemID.CorruptYoyo => WeaponTheme.Corruption,
				ItemID.CrimsonYoyo => WeaponTheme.Crimson,
				ItemID.JungleYoyo => WeaponTheme.Jungle,
				ItemID.Chik or ItemID.Code1 or ItemID.Code2 => WeaponTheme.Crystal,
				ItemID.Cascade or ItemID.HelFire => WeaponTheme.Hellstone,
				ItemID.TheEyeOfCthulhu or ItemID.RedsYoyo or ItemID.Valor => WeaponTheme.Crimson,
				ItemID.FormatC or ItemID.Gradient => WeaponTheme.Nebula,
				_ => WeaponTheme.Wood,
			};
		}

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[]
		{
			ItemID.WoodYoyo, ItemID.CorruptYoyo, ItemID.CrimsonYoyo, ItemID.JungleYoyo, ItemID.Chik,
			ItemID.Cascade, ItemID.Code1, ItemID.Code2, ItemID.Rally, ItemID.HelFire,
			ItemID.TheEyeOfCthulhu, ItemID.FormatC, ItemID.Gradient, ItemID.Valor, ItemID.RedsYoyo,
		};

		public override void Activate(Player player, Item item)
		{
			Face(player);

			// The yoyo taken right round, once, with the string at its full length.
			for (int i = 0; i < Sweeps; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Sweeps).ToRotationVector2() * 8f;

				Slash(player, item, velocity, Span);
			}

			Zone(player, item, player.MountedCenter, Radius, 0, 0.6f);

			Burst(player.MountedCenter, 22, 8f, DustID.WoodFurniture, ThemeFor(item));
			Sound(SoundID.Item1 with { Pitch = 0.3f }, player.Center);
		}
	}
}
