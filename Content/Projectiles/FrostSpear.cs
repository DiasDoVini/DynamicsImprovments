using DynamicsImprovments.Common.Freeze;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>The North Pole's Instant Freeze: a thrown spear that freezes what it hits in a burst of ice.</summary>
	public class FrostSpear : ThrownSpear
	{
		public const int FreezeTime = 8 * 60;

		protected override void OnFlight()
		{
			if (Main.dedServ)
			{
				return;
			}

			// A frosty trail off the whole shaft, thickest at the tip.
			Dust trail = Dust.NewDustPerfect(Tip - Projectile.velocity * Main.rand.NextFloat(), DustID.Frost, -Projectile.velocity * 0.1f, 100, default, 1.1f);
			trail.noGravity = true;

			if (Main.rand.NextBool(3))
			{
				Vector2 along = Projectile.Center + (Tip - Projectile.Center) * Main.rand.NextFloat(-1f, 1f);
				Dust sparkle = Dust.NewDustPerfect(along, DustID.IceTorch, Main.rand.NextVector2Circular(1f, 1f), 0, default, 0.9f);
				sparkle.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.7f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			FreezeGlobalNPC.Freeze(target, FreezeTime);
			IceBurst(target.Center, 1f);
		}

		protected override void OnStick()
		{
			IceBurst(Tip, 0.6f);
		}

		public static void IceBurst(Vector2 center, float size)
		{
			if (Main.dedServ)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.8f * size, Pitch = 0.2f }, center);
			SoundEngine.PlaySound(SoundID.Item30 with { Volume = 0.5f * size }, center);

			// A ring of shards flying out, plus a soft cold puff in the middle.
			int shards = (int)(24 * size);

			for (int i = 0; i < shards; i++)
			{
				Vector2 direction = (MathHelper.TwoPi * i / shards).ToRotationVector2();
				Dust shard = Dust.NewDustPerfect(center, DustID.Ice, direction * Main.rand.NextFloat(3f, 6f) * size, 0, default, 1.2f);
				shard.noGravity = Main.rand.NextBool();
			}

			for (int i = 0; i < 12 * size; i++)
			{
				Dust puff = Dust.NewDustPerfect(center, DustID.Frost, Main.rand.NextVector2Circular(2.5f, 2.5f) * size, 120, default, 1.6f);
				puff.noGravity = true;
			}

			Lighting.AddLight(center, 0.4f * size, 0.8f * size, 1.2f * size);
		}
	}
}
