using System;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A page torn from a spell book, circling the player and casting the book's own spell at
	/// whatever comes near. ai[0] = item type, ai[1] = starting angle.
	/// </summary>
	public class SpellPage : ModProjectile
	{
		private const int Lifetime = 300;
		private const float Radius = 64f;
		private const float TurnSpeed = 0.05f;
		private const int FireInterval = 24;
		private const float SearchRange = 700f;

		private static readonly Color Glow = new(150, 190, 255);

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.WaterBolt}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
		}

		public override bool? CanDamage() => false;

		public override void AI()
		{
			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			float angle = Projectile.ai[1] + Age * TurnSpeed;
			Projectile.velocity = Vector2.Zero;
			Projectile.Center = Owner.Center + angle.ToRotationVector2() * Radius * MathHelper.Min(1f, Age / 10f);
			Projectile.rotation = MathF.Sin(Age * 0.05f) * 0.3f;
			Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, new Vector3(0.3f, 0.4f, 0.8f) * Projectile.Opacity);

			// Each page fires on its own beat, so the volley is spread out.
			if (Age > 10 && (Age + (int)(Projectile.ai[1] * 10f)) % FireInterval == 0)
			{
				Fire();
			}
		}

		private void Fire()
		{
			if (Projectile.owner != Main.myPlayer || !ContentSamples.ItemsByType.TryGetValue(ItemType, out Item sample) || sample.shoot <= ProjectileID.None)
			{
				return;
			}

			NPC target = FindTarget();
			Vector2 direction = target == null
				? (Projectile.Center - Owner.Center).SafeNormalize(Vector2.UnitX)
				: (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);

			float speed = sample.shootSpeed <= 0f ? 9f : sample.shootSpeed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * speed,
				sample.shoot, Projectile.damage, Projectile.knockBack, Projectile.owner);
		}

		private NPC FindTarget()
		{
			NPC best = null;
			float bestDistance = SearchRange;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.CanBeChasedBy(Projectile))
				{
					continue;
				}

				float distance = Vector2.Distance(npc.Center, Projectile.Center);

				if (distance < bestDistance)
				{
					best = npc;
					bestDistance = distance;
				}
			}

			return best;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawGlow(Projectile.Center, Glow * (0.5f * Projectile.Opacity), 44f);
			WeaponSprite.For(ItemType).Draw(Projectile.Center, Projectile.rotation, false, Projectile.GetAlpha(lightColor), 0.7f);

			return false;
		}
	}
}
