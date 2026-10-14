using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// An explosion of light: a bright flash and a ring racing outward. It damages everything
	/// inside its radius once, right as it bursts. ai[0] = radius in pixels.
	/// </summary>
	public class LightBurst : ModProjectile
	{
		private const int Lifetime = 26;
		private const int DamageTicks = 4;

		private static readonly Color Flash = new(255, 250, 230);
		private static readonly Color Gold = new(255, 205, 110);
		private static readonly Color Fire = new(255, 140, 60);

		private float MaxRadius => Projectile.ai[0] <= 0f ? 80f : Projectile.ai[0];

		/// <summary>Rocket blasts burn orange; everything else is the Gungnir's gold.</summary>
		private bool Fiery => Projectile.ai[1] == 1f;

		private Color Rim => Fiery ? Fire : Gold;

		private int Age => Lifetime - Projectile.timeLeft;

		private float Progress => Age / (float)Lifetime;

		private float CurrentRadius => MaxRadius * (1f - (1f - Progress) * (1f - Progress) * (1f - Progress));

		public override string Texture => $"Terraria/Images/Item_{ItemID.Gungnir}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Lighting.AddLight(Projectile.Center, new Vector3(1.4f, 1.2f, 0.8f) * (1f - Progress) * (MaxRadius / 80f));

			if (Age != 1 || Main.dedServ)
			{
				return;
			}

			float size = MaxRadius / 80f;
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.5f + 0.2f * size }, Projectile.Center);
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.3f, Volume = 0.4f }, Projectile.Center);

			for (int i = 0; i < 24 * size; i++)
			{
				Dust spark = Dust.NewDustPerfect(Projectile.Center, Fiery ? DustID.Torch : DustID.GoldFlame, Main.rand.NextVector2Circular(7f, 7f) * size, 0, default, 1.5f);
				spark.noGravity = true;
			}
		}

		public override bool? CanDamage() => Age <= DamageTicks ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			// Hits everything within the full radius, even while the ring is still growing into it.
			Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
			return Vector2.DistanceSquared(closest, Projectile.Center) <= MaxRadius * MaxRadius;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float fade = 1f - Progress;
			float flash = fade * fade;

			ArtTextures.DrawGlow(Projectile.Center, Flash * flash, MaxRadius * 1.4f * (0.6f + 0.4f * Progress));
			ArtTextures.DrawGlow(Projectile.Center, Rim * (0.6f * fade), CurrentRadius * 2.4f);
			ArtTextures.DrawRing(Projectile.Center, Rim * fade, CurrentRadius * 2f);
			ArtTextures.DrawRing(Projectile.Center, Flash * (0.7f * fade), CurrentRadius * 1.6f);

			return false;
		}
	}
}
