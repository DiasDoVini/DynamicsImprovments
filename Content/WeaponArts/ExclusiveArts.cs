using System.Collections.Generic;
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
	/// <summary>Generic art for fishing poles: a blessing on the next few casts.</summary>
	public class FishermansCall : WeaponArt
	{
		// A poor rod calls briefly and a good one calls for a long time: the wooden pole is 5 and the
		// Golden Fishing Rod is 50, which lands between one minute and five.
		private const int TimePerPower = 6 * 60;
		private const int MinTime = 60 * 60;
		private const int MaxTime = 5 * 60 * 60;
		private const int Cooldown = 5 * 60 * 60;

		public override bool AppliesTo(Item item) => item.fishingPole > 0;

		public override int GetCooldown(Player player, Item item) => Cooldown;

		public override void Activate(Player player, Item item)
		{
			WeaponArtPlayer art = player.GetModPlayer<WeaponArtPlayer>();

			// The rod that made the call decides how much it is worth, and for how long.
			art.FishingBoostPower = item.fishingPole;

			player.AddBuff(ModContent.BuffType<FishersCall>(),
				(int)MathHelper.Clamp(item.fishingPole * TimePerPower, MinTime, MaxTime));

			SoundEngine.PlaySound(SoundID.Item37, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 16; i++)
			{
				Dust drop = Dust.NewDustPerfect(player.Center, DustID.Water, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.2f);
				drop.noGravity = true;
			}
		}
	}

	/// <summary>Night's Edge: blink above an enemy, cut down through it and come back.</summary>
	public class TotalEclipse : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.NightsEdge;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<EclipseSlash>(player, item, 2.5f, 1.5f);
		}
	}

	/// <summary>True Night's Edge: the same strike four times over, and the streak it leaves cuts.</summary>
	public class AbsoluteEclipse : WeaponArt
	{
		public override int Priority => 2;

		public override bool AppliesTo(Item item) => item.type == ItemID.TrueNightsEdge;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<EclipseAbsoluteSlash>(player, item, 2.2f, 1.5f);
		}
	}

	/// <summary>Phaseblades and phasesabers: throw the blade and steer it with the cursor.</summary>
	public class TheForce : WeaponArt
	{
		private const float DamageMultiplier = 1.2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return (item.type >= ItemID.BluePhaseblade && item.type <= ItemID.YellowPhaseblade)
				|| (item.type >= ItemID.BluePhasesaber && item.type <= ItemID.YellowPhasesaber)
				|| item.type == ItemID.OrangePhaseblade
				|| item.type == ItemID.OrangePhasesaber;
		}

		public override int GetCooldown(Player player, Item item) => 300;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<ThrownSaber>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, direction * 14f,
				ModContent.ProjectileType<ThrownSaber>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, item.type);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Terra Blade: plant the sword and let its light burst out of the ground.</summary>
	public class TerrariaArt : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.TerraBlade;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<TerraPlant>(player, item, 1f, 1f);
		}
	}

	/// <summary>True Excalibur: X-Calibur without the wait, far larger, lit by the cosmic sky.</summary>
	public class XCaliburExcelsius : WeaponArt
	{
		public override int Priority => 2;

		public override bool AppliesTo(Item item) => item.type == ItemID.TrueExcalibur;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ExcaliburExcelsius>(player, item, 1f, 2f);
		}
	}

	/// <summary>Umbrella: a gale at the player's feet that throws them far above a normal jump.</summary>
	public class Gale : WeaponArt
	{
		// A vanilla jump clears about five and a half tiles; this clears at least six of those.
		private const float LaunchSpeed = 21f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Umbrella || item.type == ItemID.TragicUmbrella;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			if (!IsPhantomActivation)
			{
				player.velocity.Y = -LaunchSpeed;
				player.fallStart = (int)(player.position.Y / 16f);
			}

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Bottom, Vector2.Zero,
				ModContent.ProjectileType<WindGust>(), 0, 0f, player.whoAmI);
		}
	}

	/// <summary>Golem Fist: a ring of stone fists that each punch an enemy once.</summary>
	public class Calidus : WeaponArt
	{
		private const int Fists = 6;
		private const float DamageMultiplier = 1.4f;
		private const float Reach = 900f;
		private const float Spacing = 46f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.GolemFist;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			List<NPC> targets = ArtTargeting.Closest(player.Center, Reach, Fists);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int i = 0; i < Fists; i++)
			{
				// Lined up over the player's head, each with its own enemy and its own turn.
				Vector2 spot = player.Top + new Vector2((i - (Fists - 1) / 2f) * Spacing, -70f - i % 2 * 26f);
				int target = targets.Count > 0 ? targets[i % targets.Count].whoAmI + 1 : 0;

				Projectile.NewProjectile(player.GetSource_ItemUse(item), spot, Vector2.Zero,
					ModContent.ProjectileType<GolemPunch>(), damage, player.GetWeaponKnockback(item) * 1.5f,
					player.whoAmI, target, 8 + i * 5);
			}

			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f }, player.Center);
		}
	}

	/// <summary>Knockout Cannon: for a few seconds every hit rattles the enemy senseless.</summary>
	public class TraumaArt : WeaponArt
	{
		private const int BuffTime = 5 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.KOCannon;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<Trauma>(), BuffTime);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.2f }, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 18; i++)
			{
				Dust ring = Dust.NewDustPerfect(player.Center, DustID.Confetti, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.2f);
				ring.noGravity = true;
			}
		}
	}

	/// <summary>Chain Knife: the blade comes up out of the ground under the nearest enemy.</summary>
	public class Python : WeaponArt
	{
		private const float DamageMultiplier = 1.6f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ChainKnife;

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter + new Vector2(direction.X * 40f, 40f),
				Vector2.Zero, ModContent.ProjectileType<ChainStrike>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, item.type, 1f);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(new Vector2(direction.X, 1f), 12);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Chain Guillotines: strikes from below and above, again and again, while held.</summary>
	public class Medusa : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ChainGuillotines;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<MedusaChain>(player, item, 1.6f, 1f);
		}
	}

	/// <summary>Vampire Knives: a downpour of knives over the cursor.</summary>
	public class ScarletRain : WeaponArt
	{
		private const float DamageMultiplier = 0.8f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.VampireKnives;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(item), Main.MouseWorld, Vector2.Zero,
				ModContent.ProjectileType<KnifeRain>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI);

			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Scourge of the Corruptor: one javelin down, fifteen out.</summary>
	public class MadAttack : WeaponArt
	{
		private const float DamageMultiplier = 1.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ScourgeoftheCorruptor;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			// It is thrown downward, leaning the way the cursor points.
			Vector2 velocity = new Vector2(direction.X * 6f, 16f);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
				ModContent.ProjectileType<MadScourge>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, item.type);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(new Vector2(direction.X, 1f), 12);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>The Horseman's Blade: two walls of pumpkin fire marching away from the player.</summary>
	public class Halloween : WeaponArt
	{
		private const float DamageMultiplier = 1.3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.TheHorsemansBlade;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int direction = -1; direction <= 1; direction += 2)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center + new Vector2(direction * 40f, 0f),
					new Vector2(direction, 0f), ModContent.ProjectileType<FireWall>(), damage,
					player.GetWeaponKnockback(item), player.whoAmI);
			}

			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, player.Center);
		}
	}
}
