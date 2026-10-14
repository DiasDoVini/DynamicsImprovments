using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Cutlass: the boarding party's opening, all of it in one arc.</summary>
	public class Boarding : FamilyArt
	{
		private const int Cuts = 4;
		private const float Span = 260f;

		protected override WeaponTheme Theme => WeaponTheme.Pirate;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.Cutlass, ItemID.DyeTradersScimitar };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Cuts; i++)
			{
				Slash(player, item, direction.RotatedBy((i - 1.5f) * 0.3f) * (7f + i), Span);
			}

			Burst(player.MountedCenter + direction * 40f, 20, 7f, DustID.Silver);
			Sound(SoundID.Item1 with { Pitch = 0.2f }, player.Center);
		}
	}

	/// <summary>Anchor: thrown on its chain, and what it catches comes back with it.</summary>
	public class AnchorHaul : FamilyArt
	{
		private const float Reach = 600f;
		private const float Haul = 22f;

		protected override WeaponTheme Theme => WeaponTheme.Pirate;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.Anchor };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int taken = 0;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (taken >= 3 || npc.friendly || npc.boss || npc.knockBackResist <= 0f
					|| Vector2.Distance(npc.Center, player.MountedCenter) > Reach)
				{
					continue;
				}

				npc.velocity = (player.MountedCenter - npc.Center).SafeNormalize(Vector2.Zero) * Haul * npc.knockBackResist;
				npc.netUpdate = true;
				taken++;
			}

			Slash(player, item, direction * 9f, 200f);

			ArtCamera.Shake(player.Center, 6f);
			Burst(player.MountedCenter, 20, 7f, DustID.Iron);
			Sound(SoundID.Item1 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Pirate Staff: the whole crew comes ashore for a while.</summary>
	public class PirateCrew : FamilyArt
	{
		private const int Crew = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Pirate;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.PirateStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Crew; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(70f, 40f), Vector2.Zero,
					ProjectileID.OneEyedPirate, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Iron);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Dark Harvest: the scythe comes off the whip and reaps a circle on its own.</summary>
	public class DarkReaping : FamilyArt
	{
		private const int Scythes = 8;
		private const float Speed = 12f;

		protected override WeaponTheme Theme => WeaponTheme.Pumpkin;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ScytheWhip };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Scythes; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Scythes).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].tileCollide = false;
					Main.projectile[index].timeLeft = 360;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 24, 8f, DustID.Pumpkin);
			Sound(SoundID.Item8 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Razorpine: the whole tree's worth of needles, in one wall.</summary>
	public class NeedleWall : FamilyArt
	{
		private const int Needles = 18;
		private const float Speed = 20f;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.Razorpine };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			Vector2 across = direction.RotatedBy(MathHelper.PiOver2);

			for (int i = 0; i < Needles; i++)
			{
				Vector2 from = player.MountedCenter + across * ((i - (Needles - 1) / 2f) * 22f);

				Bolt(player, item, from, direction * Speed, 0f);
			}

			Burst(player.MountedCenter, 20, 7f, DustID.Frost);
			Sound(SoundID.Item28, player.Center);
		}
	}

	/// <summary>Blizzard Staff: the storm comes down on one place instead of the whole sky.</summary>
	public class IceStorm : FamilyArt
	{
		private const int Shards = 20;
		private const float Spread = 260f;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.BlizzardStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Shards; i++)
			{
				Vector2 from = at + new Vector2(Main.rand.NextFloat(-Spread, Spread), -560f - Main.rand.NextFloat(120f));

				Bolt(player, item, from, new Vector2(Main.rand.NextFloat(-3f, 3f), 22f), 0f, BuffID.Frostburn);
			}

			Burst(at, 24, 8f, DustID.Frost);
			Sound(SoundID.Item28 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Snowman Cannon: every tube at once, and the ground freezes where they land.</summary>
	public class SnowBarrage : FamilyArt
	{
		private const int Rockets = 6;
		private const float Radius = 130f;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.SnowmanCannon };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Rockets; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 120f), Radius, BuffID.Frostburn, 0.8f);
			}

			ArtCamera.Shake(player.Center, 6f);
			Burst(player.MountedCenter, 20, 7f, DustID.Frost);
			Sound(SoundID.Item62, player.Center);
		}
	}

	/// <summary>Candy Cane Sword and the Fruitcake Chakram: the party favours, thrown in earnest.</summary>
	public class FestiveThrow : FamilyArt
	{
		private const int Thrown = 7;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.CandyCaneSword, ItemID.FruitcakeChakram };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Thrown; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 3) * 0.2f) * Speed, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.RainbowMk2);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Red Ryder: the shot that was always going to take an eye out.</summary>
	public class RyderShot : FamilyArt
	{
		private const int Shots = 8;
		private const float Speed = 22f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.RedRyder, ItemID.PewMaticHorn };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * (i * 10f),
					direction.RotatedByRandom(0.07f) * Speed, 0f);
			}

			Burst(player.MountedCenter, 16, 7f, DustID.Smoke);
			Sound(SoundID.Item11, player.Center);
		}
	}

	/// <summary>Electrosphere Launcher: the field is left standing, and it bites.</summary>
	public class Electrosphere : FamilyArt
	{
		private const int Fields = 3;
		private const float Radius = 170f;
		private const int Lifetime = 480;

		protected override WeaponTheme Theme => WeaponTheme.Martian;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.ElectrosphereLauncher };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Fields; i++)
			{
				Vector2 at = Main.MouseWorld + Main.rand.NextVector2Circular(200f, 120f);

				int index = Zone(player, item, at, Radius, BuffID.Electrified);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(Main.MouseWorld, 24, 8f, DustID.Electric);
			Sound(SoundID.Item92, player.Center);
		}
	}

	/// <summary>Weather Pain: every kind of weather at once, pointed one way.</summary>
	public class FoulWeather : FamilyArt
	{
		private const int Fronts = 9;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Storm;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.WeatherPain };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Fronts; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - 4) * 0.2f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.Frostburn);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 8f, DustID.Cloud);
			Sound(SoundID.Item34, player.Center);
		}
	}

	/// <summary>Clockwork Assault Rifle and the Laser Rifle: the wall the flesh left behind.</summary>
	public class WallFire : FamilyArt
	{
		private const int Shots = 15;
		private const float Speed = 24f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.ClockworkAssaultRifle, ItemID.LaserRifle };

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * (i * 8f),
					direction.RotatedByRandom(0.1f) * Speed, 0f);
			}

			ArtCamera.Shake(player.Center, 5f);
			Burst(player.MountedCenter, 18, 8f, DustID.Torch);
			Sound(SoundID.Item31, player.Center);
		}
	}

	/// <summary>Smolstar and the Flinx: the little ones, in numbers they were never meant to have.</summary>
	public class LittleOnes : FamilyArt
	{
		private const int Called = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Crystal;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.Smolstar, ItemID.FlinxStaff, ItemID.BabyBirdStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int summon = item.type switch
			{
				ItemID.FlinxStaff => ProjectileID.FlinxMinion,
				ItemID.BabyBirdStaff => ProjectileID.BabyBird,
				_ => ProjectileID.Smolstar,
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

			Burst(player.MountedCenter, 20, 6f, DustID.PinkCrystalShard);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Brand of the Inferno and the monk staves: the Old One's Army way, all guard.</summary>
	public class EternityGuard : FamilyArt
	{
		private const int GuardTime = 4 * 60;
		private const float Span = 220f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[]
		{
			ItemID.DD2SquireDemonSword, ItemID.MonkStaffT1, ItemID.MonkStaffT2, ItemID.DD2SquireBetsySword,
		};

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			player.AddBuff(ModContent.BuffType<Content.Buffs.Guarding>(), GuardTime);

			Slash(player, item, direction * 9f, Span);

			Burst(player.MountedCenter, 20, 7f, DustID.Torch);
			Sound(SoundID.Item37, player.Center);
		}
	}

	/// <summary>Sky Dragon's Fury and the Aerial Bane: the dragon's own, thrown out at once.</summary>
	public class DragonFury : FamilyArt
	{
		private const int Strikes = 10;
		private const float Speed = 20f;

		protected override WeaponTheme Theme => WeaponTheme.Sky;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.MonkStaffT3, ItemID.DD2BetsyBow, ItemID.ApprenticeStaffT3 };

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			Vector2 direction = Face(player);

			for (int i = 0; i < Strikes; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Strikes - 1) / 2f) * 0.14f) * Speed;

				Bolt(player, item, player.MountedCenter, velocity, 1f);
			}

			Burst(player.MountedCenter, 24, 8f, DustID.AncientLight);
			Sound(SoundID.Item122, player.Center);
		}
	}

	/// <summary>Tome of Infinite Wisdom: the book reads itself out loud.</summary>
	public class OpenTome : FamilyArt
	{
		private const int Pages = 12;
		private const float Speed = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Storm;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.BookStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Pages; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Pages).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.Electrified);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Electric);
			Sound(SoundID.Item122 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>The Zapinators: the gun does whatever it feels like, only more so.</summary>
	public class WildZap : FamilyArt
	{
		private const int Zaps = 12;
		private const float Speed = 18f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.ZapinatorGray, ItemID.ZapinatorOrange };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Zaps; i++)
			{
				// Nobody, including the gun, knows where these are going.
				Vector2 velocity = direction.RotatedByRandom(1f) * Speed * Main.rand.NextFloat(0.6f, 1.4f);
				float behaviour = Main.rand.Next(new[] { 0f, 1f, 3f });

				Bolt(player, item, player.MountedCenter, velocity, behaviour);
			}

			Burst(player.MountedCenter, 24, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item93, player.Center);
		}
	}

	/// <summary>Dao of Pow and the Sunfury's kin: the ball on a chain, let off the chain.</summary>
	public class ChainRelease : FamilyArt
	{
		private const int Balls = 5;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Shadow;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.DaoofPow, ItemID.FlamingMace, ItemID.Mace };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Balls; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 2) * 0.3f) * Speed, 3f, BuffID.Confused);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 400;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.Shadowflame);
			Sound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Megashark and the Uzi: the barrel does not cool down until the drum is out.</summary>
	public class DrumFire : FamilyArt
	{
		private const int Shots = 14;
		private const float Speed = 25f;

		protected override WeaponTheme Theme => WeaponTheme.Iron;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 0.9f;

		protected override int[] Weapons => new int[] { ItemID.Megashark, ItemID.Uzi, ItemID.Gatligator, ItemID.ChainGun };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * (i * 7f),
					direction.RotatedByRandom(0.08f) * Speed, 0f);
			}

			ArtCamera.Shake(player.Center, 6f);
			Burst(player.MountedCenter, 20, 8f, DustID.Smoke);
			Sound(SoundID.Item38, player.Center);
		}
	}

	/// <summary>Sky Fracture and the Crystal Storm: the light comes apart into every piece of itself.</summary>
	public class LightShards : FamilyArt
	{
		private const int Shards = 14;
		private const float Speed = 19f;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.SkyFracture, ItemID.CrystalStorm, ItemID.MagicalHarp };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Shards; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.55f) * Speed * Main.rand.NextFloat(0.8f, 1.2f);

				Bolt(player, item, player.MountedCenter, velocity, 1f);
			}

			Burst(player.MountedCenter, 22, 8f, DustID.AncientLight);
			Sound(SoundID.Item9, player.Center);
		}
	}

	/// <summary>Cursed Flames and the Golden Shower: what they spit, poured out all at once.</summary>
	public class FoulSpray : FamilyArt
	{
		private const int Pools = 5;
		private const float Radius = 140f;

		protected override WeaponTheme Theme => WeaponTheme.Corruption;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.CursedFlames, ItemID.GoldenShower };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			int debuff = item.type == ItemID.GoldenShower ? BuffID.Ichor : BuffID.CursedInferno;

			for (int i = 1; i <= Pools; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 120f), Radius, debuff, 0.8f);
			}

			Burst(player.MountedCenter, 22, 7f, item.type == ItemID.GoldenShower ? DustID.Ichor : DustID.CursedTorch);
			Sound(SoundID.Item34, player.Center);
		}
	}

	/// <summary>Bat Bat, Ham Bat and the Slap Hand: the joke weapons, taken seriously for a moment.</summary>
	public class HeavySwat : FamilyArt
	{
		private const float Shove = 30f;
		private const float Span = 230f;

		protected override WeaponTheme Theme => WeaponTheme.Wood;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.BatBat, ItemID.HamBat, ItemID.SlapHand, ItemID.ZombieArm };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int damage = Damage(player, item);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, player.MountedCenter) > Span)
				{
					continue;
				}

				ArtMarkGlobalNPC.Launch(npc, direction * Shove, damage, player.whoAmI);
			}

			Slash(player, item, direction * 8f, Span);

			ArtCamera.Shake(player.Center, 7f);
			Burst(player.MountedCenter + direction * 40f, 18, 7f, DustID.WoodFurniture);
			Sound(SoundID.Item116, player.Center);
		}
	}
}
