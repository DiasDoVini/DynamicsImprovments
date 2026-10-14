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
	/// One knife of the Flying Knife's Swarm: it answers the cursor for a few seconds, then comes
	/// back. ai[0] = item type, ai[1] = its place in the swarm, so they fan out instead of stacking.
	/// </summary>
	public class SwarmKnife : ModProjectile
	{
		private const int ControlTime = 240; // 4 seconds
		private const float Speed = 18f;
		private const float Turn = 0.18f;
		private const int Knives = 5;
		private const float FanSpacing = 54f;

		// The knife never quite settles on the cursor: it hunts around it, the way the weapon does.
		private const float WobbleReach = 46f;
		private const float WobbleSpeed = 0.19f;

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private int Index => (int)Projectile.ai[1];

		private ref float Timer => ref Projectile.ai[2];

		private bool Returning => Timer > ControlTime;

		public override string Texture => $"Terraria/Images/Item_{ItemID.FlyingKnife}";

		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = ControlTime + 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 14;
		}

		public override void AI()
		{
			Timer++;
			Projectile.rotation += 0.55f;

			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			// Each knife aims a little to the side of the cursor, so the swarm spreads over the target.
			Vector2 destination = Returning ? Owner.MountedCenter : CursorTarget();
			Vector2 desired = (destination - Projectile.Center).SafeNormalize(Vector2.UnitX) * Speed;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, Turn);

			if (Returning && Vector2.Distance(Projectile.Center, Owner.MountedCenter) < 34f)
			{
				SoundEngine.PlaySound(SoundID.Item7 with { Pitch = 0.5f, Volume = 0.5f }, Owner.Center);
				Projectile.Kill();
				return;
			}

			Lighting.AddLight(Projectile.Center, 0.4f, 0.45f, 0.55f);

			if (!Main.dedServ)
			{
				// The same sparkling trail the knife leaves on a normal throw.
				for (int i = 0; i < 2; i++)
				{
					Dust trail = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f),
						Main.rand.NextBool(3) ? DustID.SilverCoin : DustID.Silver, -Projectile.velocity * 0.12f, 120, default, 1.1f);
					trail.noGravity = true;
				}
			}
		}

		private Vector2 CursorTarget()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return Projectile.Center + Projectile.velocity;
			}

			// Each knife keeps its own corner of the cursor, and wanders around it on its own beat.
			float slot = MathHelper.TwoPi * Index / Knives;
			Vector2 corner = slot.ToRotationVector2() * FanSpacing;
			Vector2 wobble = (Timer * WobbleSpeed + slot).ToRotationVector2() * WobbleReach
				+ (Timer * WobbleSpeed * 0.63f - slot).ToRotationVector2() * (WobbleReach * 0.6f);

			return Main.MouseWorld + corner + wobble;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The knife the weapon actually throws, spinning as it flies.
			WeaponSprite sprite = WeaponSprite.Shot(ItemType, -MathHelper.PiOver2);

			ArtTextures.DrawGlow(Projectile.Center, new Color(200, 215, 245) * 0.5f, sprite.Length * 1.6f);
			sprite.DrawCentered(Projectile.Center, Projectile.rotation, false, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
