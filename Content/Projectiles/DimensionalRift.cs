using System;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Muramasa's Dimensional Slash: a sphere of warped space where a flurry of cuts appears,
	/// closed by a final cut through all of them. The warp itself is drawn by RiftDistortionSystem.
	/// </summary>
	public class DimensionalRift : ModProjectile
	{
		public const float Radius = 88f;

		private const int FormTime = 12;
		private const int Slashes = 8;
		private const int SlashInterval = 3;
		private const int FirstSlash = FormTime;
		private const int FinalCut = FirstSlash + Slashes * SlashInterval + 6;
		private const int CollapseTime = 14;
		private const int Lifetime = FinalCut + CollapseTime;

		// The projectile carries the weapon's full damage; each hit scales it.
		private const float SlashDamageMultiplier = 0.75f;
		private const float FinalDamageMultiplier = 2.25f;

		private static readonly Color SlashCore = new(235, 245, 255, 0);
		private static readonly Color SlashHalo = new(90, 150, 255, 0);

		// Where each cut lies, rolled once per rift.
		private Vector2[] slashCenters;
		private float[] slashAngles;
		private float[] slashHalfLengths;

		private int Timer => (int)Projectile.ai[0];

		private float Intensity
		{
			get
			{
				if (Timer < FormTime)
				{
					return Timer / (float)FormTime;
				}

				return Timer <= FinalCut ? 1f : 1f - (Timer - FinalCut) / (float)CollapseTime;
			}
		}

		private float CurrentRadius
		{
			get
			{
				if (Timer < FormTime)
				{
					return Radius * EaseOut(Timer / (float)FormTime);
				}

				// After the final cut the sphere bursts outward as it fades.
				return Timer <= FinalCut ? Radius : Radius * (1f + 0.3f * EaseOut((Timer - FinalCut) / (float)CollapseTime));
			}
		}

		private bool IsSlashTick => Timer >= FirstSlash && Timer < FirstSlash + Slashes * SlashInterval && (Timer - FirstSlash) % SlashInterval == 0;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Muramasa}";

		public override void SetDefaults()
		{
			Projectile.width = (int)(Radius * 2f);
			Projectile.height = (int)(Radius * 2f);
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime + 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 2;
		}

		public override void AI()
		{
			Projectile.ai[0]++;
			Projectile.velocity = Vector2.Zero;

			if (Timer > Lifetime)
			{
				Projectile.Kill();
				return;
			}

			PlaySounds();
			Lighting.AddLight(Projectile.Center, new Vector3(0.25f, 0.4f, 0.8f) * Intensity);

			if (Main.dedServ)
			{
				return;
			}

			RiftDistortionSystem.AddRift(Projectile.Center, CurrentRadius, Intensity);

			for (int i = 0; i < Slashes; i++)
			{
				if (GetSlashLook(i, out Vector2 center, out float angle, out float halfLength, out float shear, out float glow))
				{
					RiftDistortionSystem.AddSlash(center, angle, halfLength, shear, glow, 1.6f);
				}
			}

			if (IsSlashTick)
			{
				SpawnSlashDust((Timer - FirstSlash) / SlashInterval);
			}
		}

		private void PlaySounds()
		{
			if (Timer == 1)
			{
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f, Volume = 0.8f }, Projectile.Center);
			}
			else if (IsSlashTick)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f + Main.rand.NextFloat(0.4f), Volume = 0.7f }, Projectile.Center);
			}
			else if (Timer == FinalCut)
			{
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.3f }, Projectile.Center);
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);
			}
		}

		/// <summary>Where cut <paramref name="index"/> lies.</summary>
		private void GetSlashGeometry(int index, out Vector2 center, out float angle, out float halfLength)
		{
			if (slashCenters == null)
			{
				RollSlashes();
			}

			center = Projectile.Center + slashCenters[index];
			angle = slashAngles[index];
			halfLength = slashHalfLengths[index];
		}

		/// <summary>
		/// Rolls every cut from a single generator, seeded from the projectile so every client sees
		/// the same cuts. Angles are spread by giving each cut its own slice of the half turn (in
		/// shuffled order) so they never bunch up, then jittered inside it.
		/// </summary>
		private void RollSlashes()
		{
			UnifiedRandom random = new(Projectile.identity * 7919 + Projectile.owner * 104729 + 17);
			slashCenters = new Vector2[Slashes];
			slashAngles = new float[Slashes];
			slashHalfLengths = new float[Slashes];

			int[] slices = new int[Slashes];

			for (int i = 0; i < Slashes; i++)
			{
				slices[i] = i;
			}

			for (int i = Slashes - 1; i > 0; i--)
			{
				int j = random.Next(i + 1);
				(slices[i], slices[j]) = (slices[j], slices[i]);
			}

			float slice = MathHelper.Pi / Slashes;

			for (int i = 0; i < Slashes; i++)
			{
				float angle = (slices[i] + random.NextFloat(0.1f, 0.9f)) * slice;
				float offset = random.NextFloat(-0.75f, 0.75f) * Radius;
				float chord = MathF.Sqrt(Radius * Radius - offset * offset);

				// Cuts vary in length and don't all sit centred on their chord; long ones poke past the edge.
				float halfLength = chord * random.NextFloat(0.6f, 1.2f);
				float slide = random.NextFloat(-0.35f, 0.35f) * chord;

				slashAngles[i] = angle;
				slashHalfLengths[i] = halfLength;
				slashCenters[i] = (angle + MathHelper.PiOver2).ToRotationVector2() * offset + angle.ToRotationVector2() * slide;
			}
		}

		/// <summary>How cut <paramref name="index"/> looks right now; false while it has not appeared yet.</summary>
		private bool GetSlashLook(int index, out Vector2 center, out float angle, out float halfLength, out float shear, out float glow)
		{
			GetSlashGeometry(index, out center, out angle, out halfLength);

			int age = Timer - (FirstSlash + index * SlashInterval);

			if (age < 0)
			{
				shear = glow = 0f;
				return false;
			}

			if (Timer < FinalCut)
			{
				// Drawn in two ticks, flashes, then lingers faintly while the space stays cut.
				halfLength *= MathHelper.Min(1f, (age + 1) / 2f);
				glow = 0.25f + 0.75f * MathHelper.Max(0f, 1f - age / 8f);
				shear = 6f * MathHelper.Min(1f, age / 3f);
			}
			else
			{
				// The final cut: every line flares and the space slides apart before it closes.
				float progress = (Timer - FinalCut) / (float)CollapseTime;
				glow = 1f - progress;
				shear = (6f + 16f * EaseOut(MathHelper.Min(1f, progress * 4f))) * (1f - progress);
			}

			return true;
		}

		private void SpawnSlashDust(int index)
		{
			GetSlashGeometry(index, out Vector2 center, out float angle, out float halfLength);
			Vector2 direction = angle.ToRotationVector2();

			for (int i = 0; i < 6; i++)
			{
				Vector2 position = center + direction * Main.rand.NextFloat(-halfLength, halfLength);
				Dust dust = Dust.NewDustPerfect(position, DustID.Electric, direction * Main.rand.NextFloat(-3f, 3f), 0, default, 0.6f);
				dust.noGravity = true;
			}
		}

		public override bool? CanDamage() => IsSlashTick || Timer == FinalCut ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
			return Vector2.DistanceSquared(closest, Projectile.Center) <= Radius * Radius;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;

			if (Timer == FinalCut)
			{
				modifiers.SourceDamage *= FinalDamageMultiplier;
			}
			else
			{
				modifiers.SourceDamage *= SlashDamageMultiplier;

				// The flurry holds enemies in place; only the final cut sends them flying.
				modifiers.Knockback *= 0f;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// Crisp lines on top of the shader's glow; they also show the cuts if the shader failed to load.
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Rectangle source = new(0, 0, 1, 1);
			Vector2 origin = new(0.5f, 0.5f);

			for (int i = 0; i < Slashes; i++)
			{
				if (!GetSlashLook(i, out Vector2 center, out float angle, out float halfLength, out _, out float glow))
				{
					continue;
				}

				Vector2 position = center - Main.screenPosition;
				Main.EntitySpriteDraw(pixel, position, source, SlashHalo * glow * 0.6f, angle, origin, new Vector2(halfLength * 2f, 6f), SpriteEffects.None);
				Main.EntitySpriteDraw(pixel, position, source, SlashCore * glow, angle, origin, new Vector2(halfLength * 2f, 2f), SpriteEffects.None);
			}

			return false;
		}

		private static float EaseOut(float t)
		{
			t = MathHelper.Clamp(t, 0f, 1f);
			return 1f - (1f - t) * (1f - t) * (1f - t);
		}
	}
}
