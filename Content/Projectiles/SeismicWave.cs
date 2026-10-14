using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A shockwave running along the ground away from a flail slam, throwing enemies into the air.
	/// It follows the ground under it and dies where the ground does.
	/// </summary>
	public class SeismicWave : ModProjectile
	{
		private const int Lifetime = 70;
		private const float Speed = 8f;
		private const float LaunchSpeed = 9f;
		private const int GroundSearch = 6; // tiles

		private static readonly Color Dustline = new(255, 220, 150);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.DirtBlock}";

		public override void SetDefaults()
		{
			Projectile.width = 40;
			Projectile.height = 48;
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
			Projectile.velocity.X = Speed * (Projectile.velocity.X < 0f ? -1f : 1f);
			Projectile.velocity.Y = 0f;

			if (!StickToGround())
			{
				Projectile.Kill();
				return;
			}

			Projectile.Opacity = Utils.GetLerpValue(0f, 12f, Projectile.timeLeft, true);
			Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.3f, 0.15f) * Projectile.Opacity);

			if (Main.dedServ)
			{
				return;
			}

			// Debris kicked up along the ground.
			for (int i = 0; i < 4; i++)
			{
				Vector2 position = Projectile.Bottom + new Vector2(Main.rand.NextFloat(-16f, 16f), -2f);
				Dust debris = Dust.NewDustPerfect(position, Main.rand.NextBool() ? DustID.Dirt : DustID.Smoke,
					new Vector2(Projectile.velocity.X * 0.2f, Main.rand.NextFloat(-5f, -1f)), 0, default, 1.4f);
				debris.noGravity = Main.rand.NextBool();
			}
		}

		/// <summary>Keeps the wave sitting on the surface it travels over; false when there is none.</summary>
		private bool StickToGround()
		{
			int tileX = (int)(Projectile.Center.X / 16f);
			int tileY = (int)(Projectile.Bottom.Y / 16f);

			for (int offset = -GroundSearch; offset <= GroundSearch; offset++)
			{
				int y = tileY + offset;

				if (!WorldGen.InWorld(tileX, y, 2))
				{
					continue;
				}

				Tile tile = Main.tile[tileX, y];

				if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType])
				{
					Projectile.Bottom = new Vector2(Projectile.Center.X, y * 16f);
					return true;
				}
			}

			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			// Launches what it hits into the air, unless the enemy shrugs off knockback.
			if (target.knockBackResist > 0f)
			{
				target.velocity.Y = -LaunchSpeed * target.knockBackResist;
				target.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawGlow(Projectile.Bottom, Dustline * (0.5f * Projectile.Opacity), 90f);
			return false;
		}
	}
}
