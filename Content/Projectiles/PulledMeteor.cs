using AstralFx.Systems;
using AstralFx.World;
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
	/// The meteor the Solar Eruption hauls out of the sky. It bursts wherever it lands, and an
	/// overcharged one comes down heavy enough to take the ground with it.
	/// ai[0] = charge (0..1), ai[1] = 1 when overcharged.
	/// </summary>
	public class PulledMeteor : ModProjectile
	{
		private const float SmallRadius = 70f;
		private const float BigRadius = 150f;
		private const float OverchargedRadius = 260f;
		private const float BlastDamageMultiplier = 1.5f;
		private const float OverchargedDamageBonus = 1.5f;
		private const int CarveBudget = 1400;

		private static readonly Color Fire = new(255, 150, 60);
		private static readonly Color Core = new(255, 240, 190);
		private static readonly Color White = new(255, 255, 245);

		private float Charge => MathHelper.Clamp(Projectile.ai[0], 0f, 1f);

		private bool Overcharged => Projectile.ai[1] == 1f;

		/// <summary>How big the rock is: bigger with charge, far bigger once overcharged.</summary>
		private float Radius => Overcharged ? OverchargedRadius : MathHelper.Lerp(SmallRadius, BigRadius, Charge);

		private Color Tint => Overcharged ? White : Fire;

		public override string Texture => $"Terraria/Images/Item_{ItemID.SolarEruption}";

		public override void SetDefaults()
		{
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
		{
			// The hitbox grows with the rock it draws.
			Projectile.Resize((int)Radius, (int)Radius);
		}

		public override void AI()
		{
			Projectile.rotation += 0.2f;
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.4f, 34f);

			Lighting.AddLight(Projectile.Center, Tint.ToVector3());

			if (Main.dedServ)
			{
				return;
			}

			// A rock this hot bends the air around it.
			DistortionSystem.Add(Projectile.Center, Radius * 2f, 0.35f, DistortionKind.Heat, 0f, Tint, 0.2f);

			for (int i = 0; i < 4; i++)
			{
				Dust ember = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Radius * 0.5f, Radius * 0.5f),
					Overcharged && Main.rand.NextBool(3) ? DustID.SolarFlare : DustID.Torch, -Projectile.velocity * 0.15f, 0, default, 1.8f);
				ember.noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			if (Overcharged)
			{
				modifiers.SourceDamage *= 1f + OverchargedDamageBonus;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Land();
			return true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Land();

		private void Land()
		{
			if (Projectile.owner != Main.myPlayer || Projectile.ai[2] == 1f)
			{
				return;
			}

			Projectile.ai[2] = 1f;

			int damage = (int)(Projectile.damage * BlastDamageMultiplier);

			// One wide blast, and a second, tighter one right behind it so the hit lands heavy.
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), damage, Projectile.knockBack, Projectile.owner, Radius * 2.6f, 1f);

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), damage / 2, Projectile.knockBack, Projectile.owner, Radius * 1.2f, 1f);

			// Only the overcharged rock is heavy enough to open a crater.
			if (Overcharged)
			{
				TileCarver.CarveCircle(Projectile.Center, Radius * 0.9f, noItem: false, CarveBudget);
			}

			Projectile.Kill();
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f, Volume = Overcharged ? 1f : 0.7f }, Projectile.Center);
			SoundEngine.PlaySound(SoundID.Item62 with { Pitch = -0.4f, Volume = Overcharged ? 0.9f : 0.5f }, Projectile.Center);

			if (Main.dedServ)
			{
				return;
			}

			// The ground shakes, the air warps, and the sky goes bright for a moment.
			DistortionSystem.AddPulse(Projectile.Center, Radius * 4f, Overcharged ? 60f : 34f, Overcharged ? 40 : 26, Tint);
			DistortionSystem.SetBrightness(Overcharged ? 0.5f : 0.2f);

			for (int i = 0; i < 40 + Radius * 0.5f; i++)
			{
				Dust rubble = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Radius * 0.4f, Radius * 0.4f),
					Main.rand.NextBool() ? DustID.SolarFlare : DustID.Torch,
					Main.rand.NextVector2Circular(16f, 16f) * (Overcharged ? 1.6f : 1f), 0, default, 2f);
				rubble.noGravity = Main.rand.NextBool();
			}

			// A ring of embers thrown flat along the ground.
			int ring = Overcharged ? 44 : 26;

			for (int i = 0; i < ring; i++)
			{
				Vector2 direction = (MathHelper.TwoPi * i / ring).ToRotationVector2();
				Dust ember = Dust.NewDustPerfect(Projectile.Center + direction * Radius * 0.5f, DustID.SolarFlare,
					direction * (Overcharged ? 18f : 11f), 0, default, 2.2f);
				ember.noGravity = true;
			}

			if (Overcharged)
			{
				for (int i = 0; i < 8; i++)
				{
					Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(7f, 7f),
						Main.rand.Next(61, 64));
				}
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawGlow(Projectile.Center, Tint * 0.8f, Radius * 3f);
			ArtTextures.DrawGlow(Projectile.Center, Core * 0.8f, Radius * 1.4f);

			// A real rock, not just a ball of light.
			WeaponSprite.Projectile(ProjectileID.Meteor1, 0f)
				.DrawCentered(Projectile.Center, Projectile.rotation, false, Color.White, Radius / 36f * 1.6f);

			return false;
		}
	}
}
