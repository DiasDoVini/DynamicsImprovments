using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>The Mushroom Spear's Mushroom Madness: confuses what it hits and sows mushrooms along its path.</summary>
	public class MushroomSpearThrown : ThrownSpear
	{
		private const int ConfuseTime = 5 * 60;
		private const int MushroomSpacing = 8; // in updates
		private const float MushroomDamageMultiplier = 0.35f;

		protected override void OnFlight()
		{
			// Only the owner spawns the mushrooms; they sync to everyone else by themselves.
			if (Projectile.owner == Main.myPlayer && (int)Timer % MushroomSpacing == 0)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(0.5f, 0.5f),
					ProjectileID.Mushroom, (int)(Projectile.damage * MushroomDamageMultiplier), 0f, Projectile.owner);
			}

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust spore = Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, -Projectile.velocity * 0.1f, 100, default, 1f);
				spore.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.6f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Confused, ConfuseTime);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 14; i++)
			{
				Dust spore = Dust.NewDustPerfect(target.Center, DustID.GlowingMushroom, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
				spore.noGravity = true;
			}
		}
	}
}
