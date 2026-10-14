using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Revolver: hold to steady the aim, then six shots that group tighter the longer you held.</summary>
	public class QuickSilver : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Revolver;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<QuickSilverShots>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Xenopopper: five of its shots at once. Each one is the real thing — a handful of bubbles that
	/// drift out and burst, sending the round inside at whatever is closest — so a press puts about
	/// twenty bubbles in the air.
	/// </summary>
	public class BubbleHell : WeaponArt
	{
		private const int Shots = 5;
		private const float ShotSpread = 0.55f;

		// The weapon's own numbers: four or five bubbles, thrown into a wide slow fan.
		private const int MinBubbles = 4;
		private const float BubbleFan = MathHelper.TwoPi / 3f;
		private const float MinDrift = 0.3f;
		private const float MaxDrift = 1.1f;
		private const float MuzzleReach = 40f;

		// How far apart the five shots are placed, so the bubbles do not pile up on one another.
		private const float ShotDepth = 34f;
		private const float BubbleScatter = 30f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Xenopopper;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			// One round of ammo pays for every bubble.
			if (!player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				return;
			}

			Vector2 direction = AimDirection(player);
			Vector2 muzzle = player.MountedCenter;
			Vector2 ahead = direction * MuzzleReach * item.scale;

			if (Collision.CanHit(muzzle, 0, 0, muzzle + ahead, 0, 0))
			{
				muzzle += ahead;
			}

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int shot = 0; shot < Shots; shot++)
			{
				// Each shot leaves from its own place in the fan, and from its own distance out.
				Vector2 aim = direction.RotatedBy((shot - (Shots - 1) / 2f) * ShotSpread);
				Pop(player, item, ammo, aim, shot * ShotDepth, type, speed, damage, knockback);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(item.UseSound, player.Center);
		}

		/// <summary>One of the weapon's shots: a few bubbles, each carrying a round to let loose.</summary>
		private static void Pop(Player player, Item item, int ammo, Vector2 aim, float depth, int payload, float payloadSpeed, int damage, float knockback)
		{
			Vector2 muzzle = player.MountedCenter + aim * (MuzzleReach * item.scale + depth);
			int bubbles = MinBubbles + (Main.rand.NextBool(4) ? 1 : 0);

			for (int i = 0; i < bubbles; i++)
			{
				// Bubbles barely move; the round inside is what flies, once one bursts.
				Vector2 drift = aim.RotatedByRandom(BubbleFan * 0.5f) * Main.rand.NextFloat(MinDrift, MaxDrift);

				Vector2 at = muzzle + Main.rand.NextVector2Circular(BubbleScatter, BubbleScatter);

				int index = Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, ammo),
					at, drift, ProjectileID.Xenopopper, damage, knockback, player.whoAmI, aim.ToRotation());

				if (index < Main.maxProjectiles)
				{
					// What the bubble is holding, exactly as the weapon hands it over.
					Main.projectile[index].localAI[0] = payload;
					Main.projectile[index].localAI[1] = payloadSpeed;
				}
			}
		}
	}

	/// <summary>Vortex Beater: a burst of nothing but rockets, and a shove to match.</summary>
	public class KaBum : WeaponArt
	{
		private const float DamageMultiplier = 1.4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.VortexBeater;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<VortexBurst>(player, item, DamageMultiplier, 1.5f);
		}
	}

	/// <summary>Onyx Blaster: the same, with its dark shot.</summary>
	public class OnixObsidian : WeaponArt
	{
		private const float DamageMultiplier = 1.4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.OnyxBlaster;

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<OnyxBurst>(player, item, DamageMultiplier, 1.5f);
		}
	}

	/// <summary>Quad-Barrel Shotgun: hold to pack all four barrels, let go for a wall of pellets.</summary>
	public class ChargedShotArt : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.QuadBarrelShotgun;

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ChargedShot>(player, item, 1f, 2f);
		}
	}
}
