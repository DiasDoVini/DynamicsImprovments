using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// One of the Terragrim's cuts, sent flying instead of staying in hand. It draws the weapon's own
	/// slash sprite. ai[0] = the projectile whose sprite to use.
	/// </summary>
	public class FlyingSlash : ModProjectile
	{
		private const int Lifetime = 50;

		private int SpriteType => (int)Projectile.ai[0];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Terragrim}";

		public override void SetDefaults()
		{
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Utils.GetLerpValue(0f, 4f, Age, true) * Utils.GetLerpValue(0f, 14f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.5f);

			if (!Main.dedServ && Main.rand.NextBool(3))
			{
				Dust spark = Dust.NewDustPerfect(Projectile.Center, DustID.SilverCoin, -Projectile.velocity * 0.1f, 120, default, 1f);
				spark.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			Color color = Projectile.GetAlpha(lightColor);

			ArtTextures.DrawGlow(Projectile.Center, new Color(210, 220, 255) * (0.35f * Projectile.Opacity), 60f);

			if (SpriteType > ProjectileID.None)
			{
				// The weapon's own slash, so the art looks like the weapon it came from.
				Main.instance.LoadProjectile(SpriteType);
				Texture2D texture = TextureAssets.Projectile[SpriteType].Value;
				Rectangle frame = texture.Frame(1, Main.projFrames[SpriteType]);

				Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color,
					Projectile.rotation, frame.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
			}

			return false;
		}
	}
}
