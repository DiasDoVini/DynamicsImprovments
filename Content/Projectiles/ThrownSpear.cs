using System;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A spear thrown by the Throw Spear art. It has no sprite of its own: it draws the held-spear
	/// sprite of whatever spear was thrown (ai[0]), so it works for every vanilla and modded spear.
	/// </summary>
	public class ThrownSpear : ModProjectile
	{
		private const int GravityDelay = 30; // in updates; extraUpdates = 1, so ~15 ticks
		private const float Gravity = 0.12f;
		private const int StuckTime = 60;

		protected int ItemType => (int)Projectile.ai[0];

		protected ref float Timer => ref Projectile.ai[1];

		protected bool Stuck
		{
			get => Projectile.ai[2] == 1f;
			set => Projectile.ai[2] = value ? 1f : 0f;
		}

		// Only used as a fallback; the real sprite comes from the thrown item.
		public override string Texture => $"Terraria/Images/Item_{ItemID.Spear}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 600;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			if (Stuck)
			{
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);
				return;
			}

			Timer++;

			if (Timer > GravityDelay)
			{
				Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, 16f);
			}

			Projectile.rotation = Projectile.velocity.ToRotation();

			OnFlight();
		}

		// Hits along the whole shaft instead of only the small hitbox at the center.
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 half = Projectile.rotation.ToRotationVector2() * (SpearLength() * 0.5f);
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center - half, Projectile.Center + half, 8f, ref _);
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			// Bury the tip a little and stay stuck in the ground for a moment.
			Projectile.position += oldVelocity.SafeNormalize(Vector2.Zero) * 10f;
			Projectile.velocity = Vector2.Zero;
			Projectile.tileCollide = false;
			Projectile.friendly = false;
			Projectile.timeLeft = StuckTime;
			Stuck = true;

			Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
			SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
			OnStick();

			return false;
		}

		/// <summary>Runs every update while the spear flies, after it moved. For themed spears.</summary>
		protected virtual void OnFlight()
		{
		}

		/// <summary>Runs once when the spear sticks into the ground.</summary>
		protected virtual void OnStick()
		{
		}

		protected float SpearLength() => WeaponSprite.LengthOf(ItemType);

		protected Vector2 Tip => Projectile.Center + Projectile.rotation.ToRotationVector2() * (SpearLength() * 0.5f);

		public override bool PreDraw(ref Color lightColor)
		{
			if (ItemType <= ItemID.None)
			{
				return true;
			}

			WeaponSprite sprite = WeaponSprite.For(ItemType);
			Vector2 handle = Projectile.Center - Projectile.rotation.ToRotationVector2() * (sprite.Length * 0.5f);

			sprite.Draw(handle, Projectile.rotation, MathF.Cos(Projectile.rotation) < 0f, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
