using AstralFx.Graphics;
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
	/// Night's Edge's Total Eclipse: blink above the nearest enemy, fall through it with a downward
	/// cut that leaves a dark streak hanging in the air, then return to where the strike began. The
	/// player is untouchable throughout and the camera stays where the strike began.
	/// </summary>
	public class EclipseSlash : HeldArtProjectile
	{
		protected const int Windup = 5;
		protected const int StrikeTime = 16;
		private const int Recover = 10;

		/// <summary>How high above the target's feet the blink lands.</summary>
		private const float BlinkHeight = 260f;

		private const float FallSpeed = 26f;
		private const float SearchRange = 900f;

		// Angles for a player facing right (0 = forward, negative = up); mirrored when facing left.
		private const float RaisedAngle = -MathHelper.PiOver2 - 0.5f;
		private const float DownAngle = MathHelper.PiOver2 - 0.1f;

		/// <summary>How many blink-and-cut passes the art makes.</summary>
		protected virtual int Strikes => 1;

		/// <summary>The streak left behind is cosmic, lasts longer and cuts what stands in it.</summary>
		protected virtual bool CosmicTrail => false;

		public override int Duration => Windup + Strikes * StrikeTime + Recover;

		// Owner only: where the art started, to come back to and to keep the camera on.
		private Vector2? origin;

		// How far this pass still has to fall before the cut is spent.
		private float fallLeft;

		private int Strike => System.Math.Clamp((int)(Timer - Windup - 1) / StrikeTime, 0, Strikes - 1);

		private float StrikeProgress => MathHelper.Clamp((Timer - Windup - 1 - Strike * StrikeTime) / StrikeTime, 0f, 1f);

		private bool Striking => Timer > Windup && Timer <= Windup + Strikes * StrikeTime;

		public override bool? CanDamage() => Striking ? null : false;

		private float AngleAt(float time)
		{
			float progress = MathHelper.Clamp((time - Windup - 1 - Strike * StrikeTime) / (StrikeTime * 0.5f), 0f, 1f);
			float angle = MathHelper.Lerp(RaisedAngle, DownAngle, 1f - (1f - progress) * (1f - progress) * (1f - progress));

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;

			if (!IsPhantom)
			{
				// Nothing touches the player while they are out of place.
				Owner.immune = true;
				Owner.immuneTime = System.Math.Max(Owner.immuneTime, 10);
				Owner.immuneNoBlink = true;

				origin ??= Owner.Center;

				if (origin is Vector2 point && Projectile.owner == Main.myPlayer)
				{
					ArtCamera.Hold(point);
				}
			}

			if (Timer == Windup)
			{
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.5f }, Owner.Center);
			}

			if (!Striking)
			{
				// Once the passes are done, the player goes back where they came from.
				if (Timer == Windup + Strikes * StrikeTime + 1)
				{
					ReturnToOrigin();
				}

				return;
			}

			if ((int)(Timer - Windup - 1) % StrikeTime == 0)
			{
				BeginStrike();
			}
			else
			{
				Fall();
			}

			if (!Main.dedServ)
			{
				Color tint = CosmicTrail ? CosmicPalette.Violet : new Color(60, 30, 80);
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
				Dust.NewDustPerfect(tip, DustID.Shadowflame, Main.rand.NextVector2Circular(2f, 2f), 100, tint, 1.2f).noGravity = true;
			}
		}

		/// <summary>Blinks above the target and drops the streak the fall will follow.</summary>
		private void BeginStrike()
		{
			SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.3f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			NPC target = ArtTargeting.Nearest(Owner.Center, SearchRange, Projectile);
			Vector2 feet = target?.Bottom ?? Owner.Bottom;

			// The drop ends at the target's feet, so the cut never carries the player into the ground.
			Vector2 above = FreeSpotAbove(new Vector2(feet.X, feet.Y - BlinkHeight));
			fallLeft = MathHelper.Max(0f, feet.Y - above.Y - Owner.height * 0.5f);

			if (IsPhantom)
			{
				// The clone does the same dance beside the player, without moving them.
				MovePhantom(above - HandPosition);
			}
			else
			{
				origin ??= Owner.Center;
				Owner.Center = above;
				Owner.velocity = Vector2.Zero;
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), above, Vector2.Zero,
				ModContent.ProjectileType<DarkTrail>(), Projectile.damage, Projectile.knockBack, Projectile.owner,
				fallLeft + Owner.height, CosmicTrail ? 1f : 0f);
		}

		/// <summary>The nearest spot at or above this point where the player actually fits.</summary>
		private Vector2 FreeSpotAbove(Vector2 center)
		{
			Vector2 size = Owner.Size;

			for (int step = 0; step < 20; step++)
			{
				Vector2 candidate = center - Vector2.UnitY * step * 16f;

				if (!Collision.SolidCollision(candidate - size * 0.5f, Owner.width, Owner.height))
				{
					return candidate;
				}
			}

			return center;
		}

		/// <summary>Rides the cut downward, stopping at the ground instead of sinking into it.</summary>
		private void Fall()
		{
			float step = MathHelper.Min(FallSpeed * (1f - StrikeProgress * 0.35f), fallLeft);

			if (step <= 0f)
			{
				return;
			}

			if (IsPhantom)
			{
				MovePhantom(Vector2.UnitY * step);
				fallLeft -= step;
				return;
			}

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 destination = Owner.position + Vector2.UnitY * step;

			if (Collision.SolidCollision(destination, Owner.width, Owner.height))
			{
				// Landed: the rest of this pass is spent.
				fallLeft = 0f;
				return;
			}

			Owner.position = destination;
			Owner.velocity = Vector2.Zero;
			Owner.fallStart = (int)(Owner.position.Y / 16f);
			fallLeft -= step;
		}

		private void ReturnToOrigin()
		{
			if (IsPhantom || Projectile.owner != Main.myPlayer || origin is not Vector2 start)
			{
				return;
			}

			Owner.Center = start;
			Owner.velocity = Vector2.Zero;
			Owner.fallStart = (int)(Owner.position.Y / 16f);
			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f }, Owner.Center);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			return BladeHits(targetHitbox, BladeAngle) || BladeHits(targetHitbox, AngleAt(Timer - 0.5f));
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, Windup);
		}
	}

	/// <summary>
	/// True Night's Edge's Absolute Eclipse: the same strike over and over, and the streak it leaves
	/// is cosmic, lasts twice as long and cuts.
	/// </summary>
	public class EclipseAbsoluteSlash : EclipseSlash
	{
		protected override int Strikes => 4;

		protected override bool CosmicTrail => true;
	}
}
