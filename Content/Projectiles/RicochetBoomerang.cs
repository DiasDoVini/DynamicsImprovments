using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A boomerang that bounces from enemy to enemy before coming back.
	/// ai[0] = item type, ai[1] = bounces so far, ai[2] = the enemy it just hit.
	/// </summary>
	public class RicochetBoomerang : ModProjectile
	{
		private const int MaxBounces = 5;
		private const float Speed = 15f;
		private const float Turn = 0.18f;
		private const float SearchRange = 900f;

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private int Bounces => (int)Projectile.ai[1];

		private int LastHit => (int)Projectile.ai[2] - 1;

		public override string Texture => $"Terraria/Images/Item_{ItemID.WoodenBoomerang}";

		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			Projectile.rotation += 0.45f;

			NPC target = Bounces < MaxBounces ? FindTarget() : null;
			Vector2 destination = target?.Center ?? Owner.Center;

			SteerToward(destination);

			// Back in hand once every bounce is spent.
			if (target == null && Vector2.Distance(Projectile.Center, Owner.Center) < 32f)
			{
				Projectile.Kill();
				return;
			}

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust trail = Dust.NewDustPerfect(Projectile.Center, DustID.Enchanted_Gold, -Projectile.velocity * 0.1f, 100, default, 0.9f);
				trail.noGravity = true;
			}
		}

		private void SteerToward(Vector2 destination)
		{
			Vector2 desired = (destination - Projectile.Center).SafeNormalize(Vector2.UnitX) * Speed;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, Turn).SafeNormalize(Vector2.UnitX) * Speed;
		}

		/// <summary>The closest enemy that is not the one just hit, so it keeps moving down the line.</summary>
		private NPC FindTarget()
		{
			NPC best = null;
			float bestDistance = SearchRange;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.whoAmI == LastHit || !npc.CanBeChasedBy(Projectile))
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

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Projectile.ai[1]++;
			Projectile.ai[2] = target.whoAmI + 1;
			Projectile.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Item10 with { Pitch = 0.3f + 0.1f * Bounces }, Projectile.Center);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			WeaponSprite.Shot(ItemType, 0f)
				.DrawCentered(Projectile.Center, Projectile.rotation, false, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
