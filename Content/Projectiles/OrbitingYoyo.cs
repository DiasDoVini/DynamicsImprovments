using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A yoyo circling the player, batting away weak enemy shots on the way.
	/// ai[0] = item type, ai[1] = starting angle.
	/// </summary>
	public class OrbitingYoyo : ModProjectile
	{
		private const int Lifetime = 300;
		private const float Radius = 96f;
		private const float TurnSpeed = 0.075f;
		private const int DeflectableDamage = 60;

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.WoodYoyo}";

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			// Swings out to its orbit over the first few ticks, then circles.
			float angle = Projectile.ai[1] + Age * TurnSpeed;
			float reach = Radius * MathHelper.Min(1f, Age / 12f);

			Projectile.velocity = Vector2.Zero;
			Projectile.Center = Owner.Center + angle.ToRotationVector2() * reach;
			Projectile.rotation += 0.4f;
			Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, 0.2f, 0.2f, 0.3f);
			Deflect();
		}

		/// <summary>Knocks out weak enemy projectiles it brushes past.</summary>
		private void Deflect()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			foreach (Projectile other in Main.ActiveProjectiles)
			{
				if (other.hostile && !other.friendly && other.damage <= DeflectableDamage
					&& Vector2.Distance(other.Center, Projectile.Center) < 28f)
				{
					if (!Main.dedServ)
					{
						for (int i = 0; i < 6; i++)
						{
							Dust.NewDustPerfect(other.Center, DustID.Enchanted_Gold, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1f).noGravity = true;
						}
					}

					other.Kill();
				}
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			Vector2 hand = Owner.MountedCenter;
			Color color = Projectile.GetAlpha(lightColor);

			// The string back to the player's hand.
			Vector2 toHand = hand - Projectile.Center;
			ArtTextures.DrawBlade(Projectile.Center, toHand.ToRotation(), toHand.Length(), 3f, new Color(200, 210, 230) * (0.4f * Projectile.Opacity));

			int shoot = ContentSamples.ItemsByType.TryGetValue(ItemType, out Item item) ? item.shoot : ProjectileID.None;

			if (shoot > ProjectileID.None)
			{
				Main.instance.LoadProjectile(shoot);
				Texture2D texture = TextureAssets.Projectile[shoot].Value;
				Rectangle frame = texture.Frame(1, Main.projFrames[shoot]);

				Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color,
					Projectile.rotation, frame.Size() * 0.5f, 1f, SpriteEffects.None);
				return false;
			}

			WeaponSprite.For(ItemType).Draw(Projectile.Center, Projectile.rotation, false, color, 1f);
			return false;
		}
	}
}
