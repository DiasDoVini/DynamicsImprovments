using System;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The spear hurled by Forceful Throw. It flies straight and fast, piercing everything, and
	/// leaves a beam of light from where it was thrown that fades out over two seconds.
	/// ai[0] = item type, ai[1] = charge (0..1).
	/// </summary>
	public class GungnirSpear : ModProjectile
	{
		public const int Updates = 4; // extraUpdates + 1: fast, so move in small steps
		private const int FlightTime = 45;
		private const int BeamFadeTime = 120;
		private const float BurstDamageMultiplier = 0.5f;

		private static readonly Color BeamOuter = new(255, 210, 120);
		private static readonly Color BeamCore = new(255, 250, 230);

		// Tracked locally by every client; the throw is deterministic from its spawn.
		private Vector2? start;
		private int updates;
		private bool landed;

		private int ItemType => (int)Projectile.ai[0];

		private float Charge => Projectile.ai[1];

		private int Age => updates / Updates;

		private float BeamOpacity => 1f - MathHelper.Clamp(Age / (float)BeamFadeTime, 0f, 1f);

		private float BeamWidth => MathHelper.Lerp(10f, 30f, Charge);

		private float BurstRadius => MathHelper.Lerp(60f, 140f, Charge);

		public override string Texture => $"Terraria/Images/Item_{ItemID.Gungnir}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.extraUpdates = Updates - 1;
			Projectile.timeLeft = (BeamFadeTime + 5) * Updates;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			start ??= Projectile.Center;
			updates++;

			if (updates == 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f, Volume = 1f }, Projectile.Center);
				SoundEngine.PlaySound(SoundID.Item60 with { Pitch = 0.1f + 0.3f * Charge, Volume = 0.6f + 0.4f * Charge }, Projectile.Center);
			}

			if (Age >= BeamFadeTime)
			{
				Projectile.Kill();
				return;
			}

			if (landed)
			{
				return;
			}

			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Age >= FlightTime)
			{
				Land(false);
				return;
			}

			Lighting.AddLight(Projectile.Center, new Vector3(1f, 0.85f, 0.5f) * (0.6f + 0.4f * Charge));

			if (!Main.dedServ && updates % 2 == 0)
			{
				Dust spark = Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f + Charge * 0.5f);
				spark.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Projectile.position += oldVelocity;
			Land(true);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Burst(target.Center);
		}

		/// <summary>The spear stops and vanishes; the beam stays behind to fade out.</summary>
		private void Land(bool hitWall)
		{
			landed = true;
			Projectile.velocity = Vector2.Zero;
			Projectile.friendly = false;
			Projectile.tileCollide = false;

			if (hitWall)
			{
				Burst(Projectile.Center);
			}
		}

		/// <summary>An explosion of light where the spear strikes, bigger with more charge. Spawned by the owner only.</summary>
		private void Burst(Vector2 position)
		{
			if (Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero, ModContent.ProjectileType<LightBurst>(),
					(int)(Projectile.damage * BurstDamageMultiplier), Projectile.knockBack, Projectile.owner, BurstRadius);
			}
		}

		public override bool? CanDamage() => landed ? false : null;

		// Hits along the whole shaft, plus the stretch covered since last update so nothing is skipped.
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 direction = Projectile.rotation.ToRotationVector2();
			float half = WeaponSprite.LengthOf(ItemType) * 0.5f;
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center - direction * half - Projectile.velocity, Projectile.Center + direction * half, 12f, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			if (start == null)
			{
				return false;
			}

			// The beam, from the spear back to where it was thrown, tapering to a point at the start.
			Vector2 toStart = start.Value - Projectile.Center;
			float length = toStart.Length();
			float opacity = BeamOpacity;

			if (length > 1f)
			{
				float angle = toStart.ToRotation();
				ArtTextures.DrawBlade(Projectile.Center, angle, length, BeamWidth * 2.2f, BeamOuter * (0.5f * opacity));
				ArtTextures.DrawBlade(Projectile.Center, angle, length, BeamWidth * 0.7f, BeamCore * opacity);
			}

			if (landed)
			{
				ArtTextures.DrawGlow(Projectile.Center, BeamOuter * (0.6f * opacity), BeamWidth * 4f);
				return false;
			}

			WeaponSprite sprite = WeaponSprite.For(ItemType);
			Vector2 handle = Projectile.Center - Projectile.rotation.ToRotationVector2() * (sprite.Length * 0.5f);
			sprite.Draw(handle, Projectile.rotation, MathF.Cos(Projectile.rotation) < 0f, Color.White, Projectile.scale);
			ArtTextures.DrawGlow(Projectile.Center + Projectile.rotation.ToRotationVector2() * sprite.Length * 0.5f, BeamOuter * 0.8f, BeamWidth * 3f);

			return false;
		}
	}
}
