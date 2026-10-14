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
	/// Generic art for every consumable throwing weapon: a whole handful sent out at once, in a fan
	/// wide enough to cover everything in front of the player.
	/// </summary>
	public class ThrownVolley : WeaponArt
	{
		private const int MaxThrown = 7;
		private const float Fan = 0.6f;
		private const float DamageMultiplier = 1.3f;

		public override bool AppliesTo(Item item) => ThrownWeapons.IsThrown(item);

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 180;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			Vector2 from = player.MountedCenter + direction * 20f;
			float speed = item.shootSpeed;
			int thrown = ThrownWeapons.Available(item, MaxThrown);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < thrown; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (thrown - 1) / 2f) * (Fan / MaxThrown) * 2f)
					* speed * Main.rand.NextFloat(0.9f, 1.15f);

				int index = ThrownWeapons.Throw(player, item, from, velocity, DamageMultiplier, IsPhantomActivation);

				if (index < 0)
				{
					break;
				}

				ArtEmpowerment.Empower(index, 1.25f, extraPierce: 2);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>
	/// Generic art for bombs, dynamite and grenades: a string of them lobbed out at different
	/// strengths, so they land spread along the ground instead of in one pile.
	/// </summary>
	public class CarpetBomb : WeaponArt
	{
		private const int MaxBombs = 5;
		private const float Fan = 0.12f;

		public override bool AppliesTo(Item item) => ThrownWeapons.IsBomb(item);

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			Vector2 from = player.MountedCenter + direction * 24f;
			float speed = item.shootSpeed;
			int bombs = ThrownWeapons.Available(item, MaxBombs);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < bombs; i++)
			{
				// Each one is thrown harder than the last, so the blasts walk away from the player.
				Vector2 velocity = direction.RotatedBy((i - (bombs - 1) / 2f) * Fan) * speed * (0.6f + 0.22f * i);

				if (ThrownWeapons.Throw(player, item, from, velocity, 1f, IsPhantomActivation) < 0)
				{
					break;
				}
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Shuriken: stars thrown faster than the hand should manage, twenty of them.</summary>
	public class SteelStormArt : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Shuriken;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SteelStorm>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Spiky Ball: a field of them scattered across the ground ahead, left lying there far longer
	/// than a thrown one ever would.
	/// </summary>
	public class Minefield : WeaponArt
	{
		private const int MaxBalls = 12;
		private const int Lifetime = 30 * 60;
		private const float Spread = 0.9f;
		private const float DamageMultiplier = 1.4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.SpikyBall;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float speed = item.shootSpeed;
			int balls = ThrownWeapons.Available(item, MaxBalls);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < balls; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(Spread) * speed * Main.rand.NextFloat(0.5f, 1.4f);

				int index = ThrownWeapons.Throw(player, item, player.MountedCenter, velocity, DamageMultiplier, IsPhantomActivation);

				if (index < 0)
				{
					break;
				}

				// They stay where they settle, so the ground itself becomes the trap.
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Beenade: three of them at once, and a swarm that comes out with them.</summary>
	public class RoyalSwarm : WeaponArt
	{
		private const int Beenades = 3;
		private const int Bees = 14;
		private const float BeeDamage = 0.8f;

		public override int Priority => 2;

		public override bool AppliesTo(Item item) => item.type == ItemID.Beenade;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float speed = item.shootSpeed;
			int damage = (int)(player.GetWeaponDamage(item) * BeeDamage);
			int thrown = ThrownWeapons.Available(item, Beenades);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < thrown; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - 1) * 0.18f) * speed * Main.rand.NextFloat(0.9f, 1.2f);

				if (ThrownWeapons.Throw(player, item, player.MountedCenter, velocity, 1.4f, IsPhantomActivation) < 0)
				{
					break;
				}
			}

			// The hive answers whether the jars land or not.
			for (int i = 0; i < Bees; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.7f) * Main.rand.NextFloat(4f, 9f);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					player.beeType(), player.beeDamage(damage), player.beeKB(0f), player.whoAmI);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item97, player.Center);
		}
	}

	/// <summary>Frost Daggerfish: the whole shoal thrown one after another, freezing what it hits.</summary>
	public class FreezingSchool : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.FrostDaggerfish;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FrostSchool>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Bone Javelin: six thrown into the same body, one on top of another, so everything they leave
	/// behind stacks and lasts.
	/// </summary>
	public class Skewer : WeaponArt
	{
		private const int Javelins = 6;
		private const float DamageMultiplier = 1.5f;
		private const float SpeedMultiplier = 1.6f;
		private const float Spread = 0.05f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.BoneJavelin || item.type == ItemID.BoneDagger;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float speed = item.shootSpeed * SpeedMultiplier;
			int thrown = ThrownWeapons.Available(item, Javelins);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < thrown; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(Spread) * speed;

				int index = ThrownWeapons.Throw(player, item, player.MountedCenter + direction * 20f, velocity,
					DamageMultiplier, IsPhantomActivation);

				if (index < 0)
				{
					break;
				}

				// Everything that sticks in stays in three times as long.
				ArtEmpowerment.Empower(index, 1.3f, debuffMultiplier: 3f, extraPierce: 1);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Molotov Cocktail: three bottles, and the ground they break on keeps burning.</summary>
	public class SeaOfFlames : WeaponArt
	{
		private const int Bottles = 3;
		private const float DamageMultiplier = 1.3f;
		private const float Fan = 0.16f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.MolotovCocktail;

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);
			float knockback = player.GetWeaponKnockback(item);
			int thrown = ThrownWeapons.Available(item, Bottles);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < thrown; i++)
			{
				if (!Spend(player, item))
				{
					break;
				}

				Vector2 velocity = direction.RotatedBy((i - (thrown - 1) / 2f) * Fan) * item.shootSpeed * (0.8f + 0.25f * i);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter + direction * 20f, velocity,
					ModContent.ProjectileType<FireBottle>(), damage, knockback, player.whoAmI);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}

		/// <summary>Takes one bottle out of the stack; a clone throws borrowed ones.</summary>
		private static bool Spend(Player player, Item item)
		{
			if (IsPhantomActivation)
			{
				return true;
			}

			if (item.IsAir || item.stack <= 0)
			{
				return false;
			}

			item.stack--;

			if (item.stack <= 0)
			{
				item.TurnToAir();
			}

			return true;
		}
	}

	/// <summary>
	/// Holy, Unholy and Blood Water: five flasks thrown in a fan, turning over a whole stretch of
	/// ground in one go instead of one flask at a time.
	/// </summary>
	public class Baptism : WeaponArt
	{
		private const int Flasks = 5;
		private const float Fan = 0.3f;
		private const float DamageMultiplier = 1.3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.HolyWater || item.type == ItemID.UnholyWater || item.type == ItemID.BloodWater;
		}

		public override bool CanActivate(Player player, Item item) => item.stack > 0;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			int thrown = ThrownWeapons.Available(item, Flasks);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < thrown; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (thrown - 1) / 2f) * Fan) * item.shootSpeed * (0.75f + 0.2f * i);

				if (ThrownWeapons.Throw(player, item, player.MountedCenter + direction * 20f, velocity,
					DamageMultiplier, IsPhantomActivation) < 0)
				{
					break;
				}
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}
}
