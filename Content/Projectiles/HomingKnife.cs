using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A Shadowflame Knife that hunts on its own: it curves onto the nearest enemy and burns it.
	/// ai[0] = item type.
	/// </summary>
	public class HomingKnife : ModProjectile
	{
		private const float Speed = 16f;
		private const float Turn = 0.09f;
		private const float SearchRange = 900f;
		private const int BurnTime = 240;

		private static readonly Color Shadowflame = new(150, 90, 220);

		private int ItemType => (int)Projectile.ai[0];

		public override string Texture => $"Terraria/Images/Item_{ItemID.ShadowFlameKnife}";

		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 220;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			NPC target = ArtTargeting.Nearest(Projectile.Center, SearchRange, Projectile);

			if (target != null)
			{
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Speed;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, Turn).SafeNormalize(Vector2.UnitX) * Speed;
			}

			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Shadowflame.ToVector3() * 0.4f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust flame = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, -Projectile.velocity * 0.15f, 100, default, 1.2f);
				flame.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.ShadowFlame, BurnTime);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The weapon's own knife, point first.
			WeaponSprite sprite = WeaponSprite.Shot(ItemType, -MathHelper.PiOver2);

			ArtTextures.DrawGlow(Projectile.Center, Shadowflame * (0.5f * Projectile.Opacity), sprite.Length * 1.2f);
			sprite.DrawCentered(Projectile.Center, Projectile.rotation, false, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
