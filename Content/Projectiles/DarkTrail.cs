using AstralFx.Graphics;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The streak an Eclipse cut leaves hanging in the air. ai[0] = its length, ai[1] = 1 for the
	/// cosmic version, which lasts twice as long and hurts what stands in it.
	/// </summary>
	public class DarkTrail : ModProjectile
	{
		private const int DarkTime = 120;  // 2 seconds
		private const int CosmicTime = 240; // 4 seconds
		private const float Width = 46f;

		private static readonly Color Dark = new(45, 20, 65);

		private bool Cosmic => Projectile.ai[1] == 1f;

		private float Length => Projectile.ai[0] <= 0f ? 300f : Projectile.ai[0];

		private int Lifetime => Cosmic ? CosmicTime : DarkTime;

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.NightsEdge}";

		public override void SetDefaults()
		{
			Projectile.width = (int)Width;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = DarkTime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
		{
			Projectile.timeLeft = Lifetime;
			Projectile.height = (int)Length;
			Projectile.Center = Projectile.position + new Vector2(Width, Length) * 0.5f;
		}

		// Only the cosmic streak bites; the plain one is just the dark left in the air.
		public override bool? CanDamage() => Cosmic ? null : false;

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 6f, Age, true) * Utils.GetLerpValue(0f, Lifetime * 0.5f, Projectile.timeLeft, true);

			if (Cosmic)
			{
				Lighting.AddLight(Projectile.Center, CosmicPalette.Violet.ToVector3() * 0.4f * Projectile.Opacity);
			}

			if (Main.dedServ || !Main.rand.NextBool(3))
			{
				return;
			}

			Vector2 position = Projectile.position + new Vector2(Main.rand.NextFloat(Width), Main.rand.NextFloat(Length));
			Color tint = Cosmic ? CosmicPalette.Nebula(Age * 0.01f) : Dark;
			Dust mote = Dust.NewDustPerfect(position, DustID.Shadowflame, Vector2.Zero, 120, tint, Cosmic ? 1.3f : 1f);
			mote.noGravity = true;
			mote.velocity = Vector2.UnitY * -0.4f;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;
			Vector2 top = new(Projectile.Center.X, Projectile.position.Y);

			if (Cosmic)
			{
				// A ribbon of night sky, drifting through the palette along its length.
				ArtTextures.DrawBlade(top, MathHelper.PiOver2, Length, Width * 1.4f, CosmicPalette.Violet * (0.5f * opacity));
				ArtTextures.DrawBlade(top, MathHelper.PiOver2, Length, Width * 0.8f, CosmicPalette.Magenta * (0.45f * opacity));
				ArtTextures.DrawBlade(top, MathHelper.PiOver2, Length, Width * 0.35f, CosmicPalette.Star * (0.6f * opacity));
				return false;
			}

			// The plain streak swallows light instead of adding it, so it is drawn dark and solid.
			ArtTextures.DrawBlade(top, MathHelper.PiOver2, Length, Width, Dark * (0.7f * opacity));
			return false;
		}
	}
}
