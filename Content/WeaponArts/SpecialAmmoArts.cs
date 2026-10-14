using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>
	/// Generic art for every weapon that feeds on something other than bullets, arrows or rockets:
	/// hold to pack the shot, let go and whatever the weapon fires leaves the barrel far bigger.
	/// </summary>
	public class SpecialCharge : WeaponArt
	{
		/// <summary>The ammo kinds that already have a generic art of their own.</summary>
		private static bool IsCoveredElsewhere(int ammo)
		{
			return ammo == AmmoID.None || ammo == AmmoID.Bullet || ammo == AmmoID.Arrow || ammo == AmmoID.Rocket;
		}

		public override bool AppliesTo(Item item)
		{
			return item.damage > 0
				&& item.useStyle == ItemUseStyleID.Shoot
				&& item.CountsAsClass(DamageClass.Ranged)
				&& !IsCoveredElsewhere(item.useAmmo)
				&& !item.channel && !item.noUseGraphic;
		}

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SpecialChargedShot>(player, item, 1f, 1f);
		}
	}

	/// <summary>Star Cannon: the charge decides how many stars fall on the cursor, one fallen star each.</summary>
	public class Constellation : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.StarCannon;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<StarfallCall>(player, item, 1f, 1f);
		}
	}

	/// <summary>Super Star Cannon: several stars packed into one, dropped whole on the cursor.</summary>
	public class Supernova : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.SuperStarCannon;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SupernovaCall>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Sandgun: a whirl of sand that walks forward dragging enemies into it, and leaves the sand it
	/// was made of on the ground when it dies out.
	/// </summary>
	public class Sandstorm : WeaponArt
	{
		private const int SandSpent = 7;
		private const float DamageMultiplier = 1.2f;
		private const float WalkSpeed = 3.2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Sandgun;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				return;
			}

			// A storm takes more than one handful.
			for (int i = 0; i < SandSpent; i++)
			{
				player.PickAmmo(item, out _, out _, out _, out _, out _);
			}

			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo),
				player.MountedCenter + direction * 40f, new Vector2(direction.X >= 0f ? WalkSpeed : -WalkSpeed, 0f),
				ModContent.ProjectileType<SandstormVortex>(), (int)(damage * DamageMultiplier), knockback, player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item45, player.Center);
		}
	}

	/// <summary>
	/// Blowpipes, blowguns and dart weapons: one dart packed until it runs through a whole line of
	/// enemies, with whatever it was tipped with lasting far longer.
	/// </summary>
	public class PiercingDartArt : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.Blowpipe || item.type == ItemID.Blowgun
				|| item.type == ItemID.DartPistol || item.type == ItemID.DartRifle;
		}

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<PiercingDart>(player, item, 1f, 1f);
		}
	}

	/// <summary>Flamethrower: pressure held in the tank, let go as one wide gout that sets the ground alight.</summary>
	public class Backdraft : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Flamethrower;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<BackdraftBurst>(player, item, 1f, 1f);
		}
	}

	/// <summary>Elf Melter: a jet held on one spot, which only gets hotter the longer it burns.</summary>
	public class Meltdown : WeaponArt
	{
		private const float DamageMultiplier = 0.8f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ElfMelter;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<MeltdownJet>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>
	/// Coin Gun: a fistful of coins spent at once. What hits pays off; what misses is lying on the
	/// ground to be picked up again.
	/// </summary>
	public class Greed : WeaponArt
	{
		private const int Coins = 18;
		private const float DamageMultiplier = 1.5f;
		private const float Spread = 0.35f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.CoinGun;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			Vector2 muzzle = player.MountedCenter + direction * 30f;
			int fired = 0;

			for (int i = 0; i < Coins; i++)
			{
				if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
				{
					break;
				}

				Vector2 velocity = direction.RotatedByRandom(Spread) * speed * Main.rand.NextFloat(0.8f, 1.2f);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo), muzzle, velocity,
					type, (int)(damage * DamageMultiplier), knockback, player.whoAmI);

				// The coin itself is the ammo: a miss can be collected again.
				ArtEmpowerment.Empower(index, 1.3f, extraPierce: 1, refundItem: ammo);

				fired++;
			}

			if (fired == 0)
			{
				return;
			}

			player.ChangeDir(direction.X >= 0f ? 1 : -1);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);

			SoundEngine.PlaySound(SoundID.Coins, player.Center);
			SoundEngine.PlaySound(item.UseSound, player.Center);
		}
	}

	/// <summary>
	/// Flare Gun: it does no damage worth the name, so the art paints a target instead. The flare
	/// sticks to the nearest enemy, lights it up and makes everything else hit it harder.
	/// </summary>
	public class TargetFlare : WeaponArt
	{
		private const int MinDamage = 15;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.FlareGun;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				return;
			}

			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo),
				player.MountedCenter + direction * 24f, direction * MathHelper.Max(speed, 12f),
				ModContent.ProjectileType<FlareMark>(), System.Math.Max(damage, MinDamage), knockback, player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
		}
	}

	/// <summary>Stynger: one packed bolt that comes apart into a storm of shrapnel wherever it lands.</summary>
	public class ClusterBomb : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Stynger;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ClusterBombShot>(player, item, 1f, 1f);
		}
	}

	/// <summary>Snowball Cannon: a snowball that rolls off along the ground, growing the whole way.</summary>
	public class Avalanche : WeaponArt
	{
		private const int SnowSpent = 3;
		private const float DamageMultiplier = 1.5f;
		private const float RollSpeed = 9f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.SnowballCannon;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				return;
			}

			// It takes a few snowballs packed together to get one rolling.
			for (int i = 0; i < SnowSpent; i++)
			{
				player.PickAmmo(item, out _, out _, out _, out _, out _);
			}

			Vector2 direction = AimDirection(player);
			float side = direction.X >= 0f ? 1f : -1f;

			player.ChangeDir((int)side);

			Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo),
				player.MountedCenter + new Vector2(side * 30f, 0f), new Vector2(side * RollSpeed, -2f),
				ModContent.ProjectileType<AvalancheBall>(), (int)(damage * DamageMultiplier), knockback * 2f, player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Candy Corn Rifle: a long spray of candy, bouncing off everything it touches.</summary>
	public class SugarRush : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.CandyCornRifle;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SugarSpray>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Jack 'O Lantern Launcher: a volley of pumpkins lobbed out at different speeds, so they land
	/// one after another and the explosions run across the ground.
	/// </summary>
	public class Harvest : WeaponArt
	{
		private const int Pumpkins = 5;
		private const float DamageMultiplier = 1.4f;
		private const float Arc = 0.1f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.JackOLanternLauncher;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			Vector2 muzzle = player.MountedCenter + direction * 34f;
			int fired = 0;

			for (int i = 0; i < Pumpkins; i++)
			{
				if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
				{
					break;
				}

				// Each one is thrown a little harder than the last, so they come down in a row.
				Vector2 velocity = direction.RotatedBy((i - (Pumpkins - 1) / 2f) * Arc) * speed * (0.7f + 0.18f * i);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo), muzzle, velocity,
					type, (int)(damage * DamageMultiplier), knockback, player.whoAmI);

				ArtEmpowerment.Empower(index, 1.4f);

				fired++;
			}

			if (fired == 0)
			{
				return;
			}

			player.ChangeDir(direction.X >= 0f ? 1 : -1);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);

			SoundEngine.PlaySound(item.UseSound, player.Center);
		}
	}

	/// <summary>Stake Launcher: a stake driven hard enough to finish anything already bleeding out.</summary>
	public class StakeThroughTheHeart : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.StakeLauncher;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<HeartStake>(player, item, 1f, 1f);
		}
	}

	/// <summary>Nail Gun: a burst of nails that leaves enemies unable to move, and then goes off.</summary>
	public class PinDown : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.NailGun;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<NailPin>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Clentaminator: not a weapon at all, so its art is the work it does. One press converts a whole
	/// round of ground around the cursor at once, for a good draught of solution.
	/// </summary>
	public class Purify : WeaponArt
	{
		private const int Radius = 15;
		private const int SolutionSpent = 5;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.Clentaminator || item.type == ItemID.Clentaminator2;
		}

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				return;
			}

			for (int i = 0; i < SolutionSpent; i++)
			{
				player.PickAmmo(item, out _, out _, out _, out _, out _);
			}

			Vector2 target = Main.MouseWorld;

			Convert(target, ConversionFor(type));

			player.GetModPlayer<WeaponArtPlayer>().StartPose(AimDirection(player), 14);
			SoundEngine.PlaySound(SoundID.Item98, target);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 60; i++)
			{
				Vector2 at = target + Main.rand.NextVector2Circular(Radius * 16f, Radius * 16f);

				Dust spray = Dust.NewDustPerfect(at, DustID.Clentaminator_Green, Vector2.Zero, 100, default, 1.4f);
				spray.noGravity = true;
			}
		}

		/// <summary>Everything within reach of the cursor, turned over at once.</summary>
		private static void Convert(Vector2 target, int conversion)
		{
			Point center = target.ToTileCoordinates();

			for (int x = -Radius; x <= Radius; x++)
			{
				for (int y = -Radius; y <= Radius; y++)
				{
					if (x * x + y * y > Radius * Radius || !WorldGen.InWorld(center.X + x, center.Y + y, 10))
					{
						continue;
					}

					WorldGen.Convert(center.X + x, center.Y + y, conversion, 0, tiles: true, walls: true);
				}
			}
		}

		/// <summary>Which ground the solution in the tank makes, read off the spray it would fire.</summary>
		private static int ConversionFor(int sprayType)
		{
			return sprayType switch
			{
				ProjectileID.CorruptSpray => 1,
				ProjectileID.HallowSpray => 2,
				ProjectileID.MushroomSpray => 3,
				ProjectileID.CrimsonSpray => 4,
				ProjectileID.SandSpray => 5,
				ProjectileID.SnowSpray => 6,
				ProjectileID.DirtSpray => 7,
				_ => 0,
			};
		}
	}
}
