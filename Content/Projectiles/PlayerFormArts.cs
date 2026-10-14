using System;
using AstralFx.Systems;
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
	/// Base for the arts where the player themselves becomes the attack. The projectile is only a
	/// hitbox riding along with them, and it drives where they go. ai[0] = timer.
	/// </summary>
	public abstract class PlayerFormProjectile : ModProjectile
	{
		protected Player Owner => Main.player[Projectile.owner];

		protected ref float Timer => ref Projectile.ai[0];

		/// <summary>How long the player stays in this shape, in ticks.</summary>
		protected abstract int Duration { get; }

		/// <summary>Runs every tick while it lasts: where the player goes and what they leave behind.</summary>
		protected abstract void Drive();

		public override void SetDefaults()
		{
			Projectile.width = 34;
			Projectile.height = 50;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			if (!Owner.active || Owner.dead || Timer >= Duration)
			{
				Projectile.Kill();
				return;
			}

			Timer++;
			Projectile.timeLeft = 2;
			Projectile.Center = Owner.MountedCenter;

			// Ramming enemies is the whole point, so nothing rams back.
			Owner.immune = true;
			Owner.immuneTime = System.Math.Max(Owner.immuneTime, 2);
			Owner.fallStart = (int)(Owner.position.Y / 16f);

			Drive();
		}

		public override bool ShouldUpdatePosition() => false;
	}

	/// <summary>
	/// The Meowmere's Kawai Jump: the player bounces around like one of its cats, trailing rainbow
	/// and hurting whatever they land on.
	/// </summary>
	public class KawaiBounce : PlayerFormProjectile
	{
		private const int Lifetime = 12 * 60;
		private const float BounceSpeed = 13f;
		private const float WallBounce = 0.85f;
		private const int RibbonLength = 30;
		private const float RibbonWidth = 16f;

		// The last horizontal speed seen, to tell a wall from a standstill.
		private float lastSpeed;

		// Where the player has been, newest first: the rainbow is drawn along it.
		private readonly Vector2[] ribbon = new Vector2[RibbonLength];

		protected override int Duration => Lifetime;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Meowmere}";

		protected override void Drive()
		{
			// Off the floor again the moment it is touched.
			if (Owner.velocity.Y == 0f && Timer > 2f)
			{
				Owner.velocity.Y = -BounceSpeed;

				SoundEngine.PlaySound(SoundID.Meowmere with { Pitch = Main.rand.NextFloat(-0.3f, 0.3f) }, Owner.Center);
			}

			// And off the walls too, the way the cats do.
			if (Owner.velocity.X == 0f && System.Math.Abs(lastSpeed) > 1f)
			{
				Owner.velocity.X = -lastSpeed * WallBounce;

				SoundEngine.PlaySound(SoundID.Meowmere with { Pitch = 0.4f }, Owner.Center);
			}

			lastSpeed = Owner.velocity.X;

			Trail();
		}

		/// <summary>Keeps the ribbon of places the player has just been, the way the cats leave theirs.</summary>
		private void Trail()
		{
			for (int i = ribbon.Length - 1; i > 0; i--)
			{
				ribbon[i] = ribbon[i - 1];
			}

			ribbon[0] = Owner.MountedCenter;

			if (!Main.dedServ)
			{
				Lighting.AddLight(Owner.Center, 0.7f, 0.7f, 0.7f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			SoundEngine.PlaySound(SoundID.Meowmere with { Pitch = -0.2f }, target.Center);

			// Bounced off whatever was hit, with a little help upward.
			if (Projectile.owner == Main.myPlayer)
			{
				Owner.velocity.Y = -BounceSpeed * 0.8f;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The ribbon itself: one band of the spectrum per length of it, the way the cats trail.
			for (int i = 1; i < ribbon.Length; i++)
			{
				if (ribbon[i] == Vector2.Zero || ribbon[i - 1] == Vector2.Zero)
				{
					continue;
				}

				Vector2 segment = ribbon[i] - ribbon[i - 1];
				float fade = 1f - i / (float)ribbon.Length;
				Color band = Main.hslToRgb(i / (float)ribbon.Length, 1f, 0.6f);

				ArtTextures.DrawBlade(ribbon[i - 1], segment.ToRotation(), segment.Length() + 6f,
					RibbonWidth * fade, ArtTextures.Additive(band) * (0.9f * fade));
			}

			return false;
		}
	}

	/// <summary>
	/// Star Wrath's Falling Star: the player is thrown into the sky as a comet, flies where they
	/// please for a few seconds, and comes down in a burst of light.
	/// </summary>
	public class FallingStarFlight : PlayerFormProjectile
	{
		private const int LiftOff = 22;
		private const int FlightTime = 6 * 60;
		private const int DiveTime = 90;
		private const float LiftSpeed = 19f;
		private const float FlightSpeed = 17f;
		private const float DiveSpeed = 26f;
		private const float Turn = 0.18f;
		private const float BlastRadius = 260f;
		private const float BlastDamage = 3f;

		private const int TailLength = 26;
		private const float HeadGlow = 120f;

		private static readonly Color Starlight = new(255, 240, 170);
		private static readonly Color Ember = new(255, 170, 70);

		// Where the comet has been, newest first: the tail is drawn along it, so it curves with the
		// flight instead of pointing stiffly backwards.
		private readonly Vector2[] path = new Vector2[TailLength];

		protected override int Duration => LiftOff + FlightTime + DiveTime;

		/// <summary>True once the flight is over and the star is coming down.</summary>
		private bool Diving => Timer > LiftOff + FlightTime;

		public override string Texture => $"Terraria/Images/Item_{ItemID.StarWrath}";

		protected override void Drive()
		{
			// The player is not there any more: a star is.
			Owner.GetModPlayer<WeaponArtPlayer>().HideBody = true;

			if (Timer <= LiftOff)
			{
				Owner.velocity = new Vector2(Owner.velocity.X * 0.9f, -LiftSpeed);
			}
			else if (!Diving)
			{
				Fly();
			}
			else
			{
				Dive();
			}

			Trail();
		}

		/// <summary>The comet goes where the cursor points, and only the owner knows where that is.</summary>
		private void Fly()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 wanted = (Main.MouseWorld - Owner.MountedCenter).SafeNormalize(Vector2.UnitY) * FlightSpeed;

			Owner.velocity = Vector2.Lerp(Owner.velocity, wanted, Turn);
		}

		/// <summary>Straight down, and whatever it lands on wears the blast.</summary>
		private void Dive()
		{
			Owner.velocity = new Vector2(Owner.velocity.X * 0.85f, DiveSpeed);

			bool landed = Owner.velocity.Y == 0f
				|| Collision.SolidCollision(Owner.position + new Vector2(0f, 12f), Owner.width, Owner.height);

			if (landed || Timer >= Duration - 1)
			{
				Impact();
			}
		}

		private void Impact()
		{
			SoundEngine.PlaySound(SoundID.Item14, Owner.Center);
			SoundEngine.PlaySound(SoundID.Item122, Owner.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Bottom, Vector2.Zero,
					ModContent.ProjectileType<LightBurst>(), (int)(Projectile.damage * BlastDamage),
					Projectile.knockBack * 3f, Projectile.owner, BlastRadius);
			}

			if (!Main.dedServ)
			{
				DistortionSystem.AddPulse(Owner.Bottom, BlastRadius * 2f, 40f, 28, Starlight);

				for (int i = 0; i < 50; i++)
				{
					Dust shard = Dust.NewDustPerfect(Owner.Bottom, DustID.GoldFlame,
						Main.rand.NextVector2Circular(14f, 14f), 0, default, 2f);
					shard.noGravity = Main.rand.NextBool();
				}
			}

			Projectile.Kill();
		}

		private void Trail()
		{
			for (int i = path.Length - 1; i > 0; i--)
			{
				path[i] = path[i - 1];
			}

			path[0] = Owner.MountedCenter;

			if (Main.dedServ)
			{
				return;
			}

			Lighting.AddLight(Owner.Center, Starlight.ToVector3());

			// The air around something this hot bends a little. A little is the whole point.
			DistortionSystem.Add(Owner.MountedCenter, 130f, 0.3f, DistortionKind.Heat, 0f, Starlight, 0.25f);

			if (!Main.rand.NextBool(2))
			{
				return;
			}

			// Embers shed sideways off the tail, not a cloud around the head.
			Vector2 across = Owner.velocity.SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2);
			Vector2 at = Owner.MountedCenter - Owner.velocity * Main.rand.NextFloat(0.4f) + across * Main.rand.NextFloat(-10f, 10f);

			Dust spark = Dust.NewDustPerfect(at, Main.rand.NextBool(3) ? DustID.GoldFlame : DustID.Enchanted_Gold,
				across * Main.rand.NextFloat(-1.2f, 1.2f), 100, default, Main.rand.NextFloat(0.9f, 1.5f));
			spark.noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The player is hidden and no sprite stands in for them. The comet is light only: a tail
			// laid along the path actually flown, so it curves with the flight, and a hot head.
			Vector2 head = Owner.MountedCenter;

			for (int i = 1; i < path.Length; i++)
			{
				if (path[i] == Vector2.Zero || path[i - 1] == Vector2.Zero)
				{
					continue;
				}

				float along = i / (float)path.Length;
				float fade = 1f - along;
				Vector2 segment = path[i - 1] - path[i];

				if (segment == Vector2.Zero)
				{
					continue;
				}

				float angle = segment.ToRotation();
				float length = segment.Length() + 10f;

				// Wide and orange at the far end, narrow and white close to the head.
				ArtTextures.DrawBlade(path[i], angle, length, MathHelper.Lerp(10f, 54f, along),
					ArtTextures.Additive(Ember) * (0.30f * fade));
				ArtTextures.DrawBlade(path[i], angle, length, MathHelper.Lerp(8f, 30f, along),
					ArtTextures.Additive(Starlight) * (0.45f * fade));
				ArtTextures.DrawBlade(path[i], angle, length, MathHelper.Lerp(5f, 12f, along),
					ArtTextures.Additive(Color.White) * (0.55f * fade));
			}

			// The head: an orange halo, a golden body and a white core inside it, breathing a little.
			float pulse = 1f + 0.08f * MathF.Sin(Main.GlobalTimeWrappedHourly * 9f);

			ArtTextures.DrawGlow(head, ArtTextures.Additive(Ember) * 0.55f, HeadGlow * 1.35f * pulse);
			ArtTextures.DrawGlow(head, ArtTextures.Additive(Starlight) * 0.85f, HeadGlow * pulse);
			ArtTextures.DrawGlow(head, ArtTextures.Additive(Color.White), HeadGlow * 0.4f * pulse);

			// Four points of light off the head, the long pair lying along the flight.
			float forward = Owner.velocity.SafeNormalize(Vector2.UnitY).ToRotation();

			for (int i = 0; i < 4; i++)
			{
				float angle = forward + MathHelper.PiOver2 * i;
				float length = i % 2 == 0 ? 74f * pulse : 40f * pulse;

				ArtTextures.DrawBlade(head, angle, length, 9f, ArtTextures.Additive(Color.White) * 0.7f);
				ArtTextures.DrawBlade(head, angle, length * 0.6f, 20f, ArtTextures.Additive(Starlight) * 0.45f);
			}

			return false;
		}
	}
}
