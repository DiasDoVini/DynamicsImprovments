using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Bee Keeper: a hive planted in the ground, pouring bees at whatever comes near.</summary>
	public class Hive : WeaponArt
	{
		private const float DamageMultiplier = 1.2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BeeKeeper;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<BeeHiveTotem>()] == 0;
		}

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), SwordArts.OnGround(Main.MouseWorld), Vector2.Zero,
				ModContent.ProjectileType<BeeHiveTotem>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item97, player.Center);
		}
	}

	/// <summary>Breaker Blade: one chop heavy enough to leave nothing of the target's armour.</summary>
	public class GuardBreaker : WeaponArt
	{
		private const float DamageMultiplier = 3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BreakerBlade;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<GuardBreakerSwing>(player, item, DamageMultiplier, 3f);
		}
	}

	/// <summary>
	/// Starfury: for a while the sword carries the player instead of calling stars down. Every swing
	/// is a hop toward the cursor, and a star is left where the player stood.
	/// </summary>
	public class StarStepArt : WeaponArt
	{
		private const int BuffTime = 10 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Starfury;

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<StarStep>(), BuffTime);

			SoundEngine.PlaySound(SoundID.Item9, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 24; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(36f, 36f);

				Dust star = Dust.NewDustPerfect(at, DustID.YellowStarfish, (at - player.MountedCenter) * 0.05f, 100, default, 1.5f);
				star.noGravity = true;
			}
		}
	}

	/// <summary>Fiery Greatsword: a crack torn along the ground ahead, spitting lava as it runs.</summary>
	public class Eruption : WeaponArt
	{
		private const float DamageMultiplier = 1.6f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.FieryGreatsword;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float way = direction.X >= 0f ? 1f : -1f;

			player.ChangeDir((int)way);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<LavaFissure>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 18);
			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Blade of Grass: thorns tearing up out of the ground in a line ahead.</summary>
	public class Roots : WeaponArt
	{
		private const float DamageMultiplier = 1.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BladeofGrass;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float way = direction.X >= 0f ? 1f : -1f;

			player.ChangeDir((int)way);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<ThornRoots>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Grass, player.Center);
		}
	}

	/// <summary>Seedler: one seed far too big for the tree, bursting into thorns on every side.</summary>
	public class GiantSeedArt : WeaponArt
	{
		private const float DamageMultiplier = 1.8f;
		private const float Speed = 13f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Seedler;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			// Clear of the player's feet, or it scrapes the ground and bursts on the spot.
			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter + direction * 28f - new Vector2(0f, 10f),
				direction * Speed, ModContent.ProjectileType<GiantSeed>(),
				(int)(player.GetWeaponDamage(item) * DamageMultiplier), player.GetWeaponKnockback(item), player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Light's Bane: for a while the blade throws a wave of shadow with every swing.</summary>
	public class DarkOmenArt : WeaponArt
	{
		private const int BuffTime = 8 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.LightsBane;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<DarkOmen>(), BuffTime);

			SoundEngine.PlaySound(SoundID.Item8, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 24; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(40f, 40f);

				Dust gloom = Dust.NewDustPerfect(at, DustID.ShadowbeamStaff, (player.MountedCenter - at) * 0.05f, 100, default, 1.4f);
				gloom.noGravity = true;
			}
		}
	}

	/// <summary>Blood Butcherer: for a while every wound it opens feeds the one holding it.</summary>
	public class BloodThirstArt : WeaponArt
	{
		private const int BuffTime = 8 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BloodButcherer;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<BloodThirst>(), BuffTime);

			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f }, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 24; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(40f, 40f);

				Dust blood = Dust.NewDustPerfect(at, DustID.Blood, (player.MountedCenter - at) * 0.06f, 100, default, 1.5f);
				blood.noGravity = true;
			}
		}
	}

	/// <summary>Shared by the sword arts that put something on the ground.</summary>
	internal static class SwordArts
	{
		private const int GroundSearch = 14;

		/// <summary>The floor under a spot, so nothing is planted hanging in the air.</summary>
		internal static Vector2 OnGround(Vector2 spot)
		{
			Point tile = spot.ToTileCoordinates();

			for (int step = 0; step < GroundSearch; step++)
			{
				int y = tile.Y + step;

				if (WorldGen.InWorld(tile.X, y, 5) && WorldGen.SolidTile(tile.X, y))
				{
					return new Vector2(spot.X, y * 16f - 16f);
				}
			}

			return spot;
		}
	}

	/// <summary>Meowmere: the player becomes one of its cats, bouncing off everything they touch.</summary>
	public class KawaiJump : WeaponArt
	{
		private const float DamageMultiplier = 2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Meowmere;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<KawaiBounce>()] == 0;
		}

		public override int GetCooldown(Player player, Item item) => 900;

		public override void Activate(Player player, Item item)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<KawaiBounce>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item) * 2f, player.whoAmI);

			player.velocity.Y = -12f;

			SoundEngine.PlaySound(SoundID.Meowmere, player.Center);
		}
	}

	/// <summary>Star Wrath: the player is thrown into the sky as a comet and comes down as one.</summary>
	public class FallingStar : WeaponArt
	{
		private const float DamageMultiplier = 1.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.StarWrath;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<FallingStarFlight>()] == 0;
		}

		public override int GetCooldown(Player player, Item item) => 720;

		public override void Activate(Player player, Item item)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<FallingStarFlight>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item) * 2f, player.whoAmI);

			SoundEngine.PlaySound(SoundID.Item9, player.Center);
		}
	}

	/// <summary>Influx Waver: blink around the nearest enemy, running it through at every stop.</summary>
	public class FlowBreakingArt : WeaponArt
	{
		private const float DamageMultiplier = 1.4f;
		private const float Hunt = 1400f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.InfluxWaver;

		public override bool CanActivate(Player player, Item item)
		{
			return ArtTargeting.Nearest(player.Center, Hunt) != null;
		}

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FlowBreaking>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>Death Sickle: one cut across the whole screen, on the line from the player to the cursor.</summary>
	public class DeathCutArt : WeaponArt
	{
		private const float DamageMultiplier = 4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.DeathSickle;

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<DeathCut>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item) * 2f, player.whoAmI, direction.ToRotation());

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 20);
			SoundEngine.PlaySound(SoundID.Item71, player.Center);
		}
	}

	/// <summary>Christmas Tree Sword: a tree planted nearby, handing out presents and coal.</summary>
	public class BadBoysList : WeaponArt
	{
		private const float DamageMultiplier = 1.3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ChristmasTreeSword;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<ChristmasTreeTotem>()] == 0;
		}

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), SwordArts.OnGround(Main.MouseWorld), Vector2.Zero,
				ModContent.ProjectileType<ChristmasTreeTotem>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item64, player.Center);
		}
	}

	/// <summary>
	/// Ice Sickle: five seconds in which nothing moves but the one holding it. Enemies stand where
	/// they are and the shots in the air hang there; bosses are only dragged down to a crawl.
	/// </summary>
	public class Makahadoma : WeaponArt
	{
		private const int StopTime = 5 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.IceSickle;

		public override int GetCooldown(Player player, Item item) => 2 * 60 * 60;

		public override void Activate(Player player, Item item)
		{
			TimeStop.Hold(StopTime);

			SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.5f }, player.Center);
			SoundEngine.PlaySound(SoundID.Item122, player.Center);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(AimDirection(player), 20);

			if (Main.dedServ)
			{
				return;
			}

			// A wave of cold running out from the player as everything stops.
			for (int i = 0; i < 60; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / 60f).ToRotationVector2() * Main.rand.NextFloat(6f, 14f);

				Dust frost = Dust.NewDustPerfect(player.MountedCenter, DustID.Frost, velocity, 100, default, 1.8f);
				frost.noGravity = true;
			}
		}
	}

	/// <summary>Keybrand: a lock opens around the player, and turns three seconds later.</summary>
	public class MasterKey : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Keybrand;

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<MasterKeySwing>(player, item, 1f, 1f);
		}
	}

	/// <summary>Beam Sword: three moves with a blade of light far longer than the steel.</summary>
	public class LightBlade : WeaponArt
	{
		private const float DamageMultiplier = 1.6f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BeamSword;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<LightBladeCombo>(player, item, DamageMultiplier, 1.5f);
		}
	}

	/// <summary>Frostbrand: a storm that walks with the player for ten seconds.</summary>
	public class Blizzard : WeaponArt
	{
		private const float DamageMultiplier = 0.8f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Frostbrand;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<BlizzardAura>()] == 0;
		}

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<BlizzardAura>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI);

			SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.3f }, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 40; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / 40f).ToRotationVector2() * Main.rand.NextFloat(5f, 11f);

				Dust flake = Dust.NewDustPerfect(player.MountedCenter, DustID.Frost, velocity, 100, default, 1.5f);
				flake.noGravity = true;
			}
		}
	}

	/// <summary>Purple Clubberfish: a swing that sends the target flying, and the wall finishes it.</summary>
	public class HomeRun : WeaponArt
	{
		private const float DamageMultiplier = 2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.PurpleClubberfish;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ClubberSwing>(player, item, DamageMultiplier, 4f);
		}
	}
}
