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
	/// The generic Free Fire: a weapon that needs no ammo has nothing to spend, so the art simply
	/// lets it run, firing its own shot over and over while the cursor leads it.
	/// </summary>
	public class FreeFireBurst : HeldArtProjectile
	{
		private const int Shots = 15;
		private const int Interval = 5;
		private const float Spread = 0.08f;
		private const float DamageMultiplier = 1.2f;

		public override int Duration => Shots * Interval + 8;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			Vector2 direction = BladeAngle.ToRotationVector2();
			int tick = (int)Timer - 1;
			bool shooting = tick < Shots * Interval;
			float recoil = shooting ? 1f - tick % Interval / (float)Interval : 0f;

			Handle = HandPosition + direction * (6f - recoil * 7f);

			if (shooting && tick % Interval == 0)
			{
				Shoot(direction);
			}
		}

		private void Shoot(Vector2 direction)
		{
			Item item = ArtItem;

			SoundEngine.PlaySound(item.UseSound, Owner.Center);

			if (Projectile.owner != Main.myPlayer || item.shoot <= ProjectileID.None)
			{
				return;
			}

			Vector2 velocity = direction.RotatedByRandom(Spread) * item.shootSpeed;

			int index = Projectile.NewProjectile(Owner.GetSource_ItemUse(item), HandPosition, velocity, item.shoot,
				(int)(Owner.GetWeaponDamage(item) * DamageMultiplier), Owner.GetWeaponKnockback(item), Projectile.owner);

			ArtEmpowerment.Empower(index, 1.15f);
		}
	}

	/// <summary>
	/// The Harpoon's Hook: a harpoon on a line. In an enemy it reels the enemy in; in the ground it
	/// reels the player over instead. ai[0] = what it caught, ai[1] = which enemy.
	/// </summary>
	public class HarpoonHook : ModProjectile
	{
		private const float MaxRange = 900f;
		private const float ReelSpeed = 13f;
		private const float PullSpeed = 16f;
		private const int HoldTime = 60;
		private const float LetGoDistance = 60f;

		private const float Flying = 0f;
		private const float Caught = 1f;
		private const float Anchored = 2f;

		private static readonly Color Line = new(190, 200, 210);

		private ref float State => ref Projectile.ai[0];

		private NPC Target => Main.npc[(int)Projectile.ai[1]];

		private Player Owner => Main.player[Projectile.owner];

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Harpoon}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.Harpoon];

		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			if (State == Caught)
			{
				Reel();
				return;
			}

			if (State == Anchored)
			{
				Pull();
				return;
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			// A line only reaches so far.
			if (Vector2.Distance(Projectile.Center, Owner.MountedCenter) > MaxRange)
			{
				Projectile.Kill();
			}
		}

		/// <summary>What it caught comes to the player, not the other way around.</summary>
		private void Reel()
		{
			NPC target = Target;

			if (!target.active || Projectile.timeLeft <= 0)
			{
				Projectile.Kill();
				return;
			}

			Projectile.Center = target.Center;
			Projectile.velocity = Vector2.Zero;

			Vector2 toPlayer = Owner.MountedCenter - target.Center;

			if (toPlayer.Length() < LetGoDistance)
			{
				Projectile.Kill();
				return;
			}

			// Anything too heavy to be dragged simply is not dragged.
			if (!target.boss && target.knockBackResist > 0f)
			{
				target.velocity = toPlayer.SafeNormalize(Vector2.Zero) * ReelSpeed * target.knockBackResist;
				target.netUpdate = true;
			}
		}

		/// <summary>Cast into the ground, the line hauls the player over to it.</summary>
		private void Pull()
		{
			Projectile.velocity = Vector2.Zero;

			Vector2 toHook = Projectile.Center - Owner.MountedCenter;

			if (toHook.Length() < LetGoDistance)
			{
				Projectile.Kill();
				return;
			}

			// Only the owner moves their own player; everyone else just sees the line.
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Owner.velocity = toHook.SafeNormalize(Vector2.Zero) * PullSpeed;
			Owner.fallStart = (int)(Owner.position.Y / 16f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (State != Flying)
			{
				return;
			}

			State = Caught;
			Projectile.ai[1] = target.whoAmI;
			Projectile.timeLeft = HoldTime;
			Projectile.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Item17, Projectile.Center);
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			if (State == Flying)
			{
				State = Anchored;
				Projectile.timeLeft = HoldTime;
				Projectile.netUpdate = true;

				SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
			}

			return false;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The line back to the hand, which is the whole point of a harpoon.
			ArtTextures.DrawChain(Owner.MountedCenter, Projectile.Center, Line, 0.7f);

			return true;
		}
	}

	/// <summary>
	/// The Toxikarp's bubbles, thrown out by the Toxic Tide: they drift, they bounce, and wherever
	/// they burst they leave gas behind.
	/// </summary>
	public class ToxicBurst : ModProjectile
	{
		private const int Lifetime = 150;
		private const float Drag = 0.985f;
		private const float CloudDamage = 0.5f;

		private static readonly Color Bubble = new(150, 220, 120);

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.ToxicBubble}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.ToxicBubble];

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
		}

		public override void AI()
		{
			Projectile.velocity *= Drag;
			Projectile.velocity.Y += 0.02f;
			Projectile.rotation += 0.05f;

			Lighting.AddLight(Projectile.Center, Bubble.ToVector3() * 0.3f);

			if (!Main.dedServ && Main.rand.NextBool(3))
			{
				Dust fumes = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.Venom,
					Vector2.Zero, 120, default, 0.9f);
				fumes.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			// It bounces off what it touches until it finally gives up and bursts.
			Projectile.velocity = new Vector2(
				Projectile.velocity.X != oldVelocity.X ? -oldVelocity.X * 0.6f : oldVelocity.X,
				Projectile.velocity.Y != oldVelocity.Y ? -oldVelocity.Y * 0.6f : oldVelocity.Y);

			return false;
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item54 with { Pitch = 0.4f }, Projectile.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<ToxicCloud>(), (int)(Projectile.damage * CloudDamage), 0f, Projectile.owner);
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 14; i++)
			{
				Dust pop = Dust.NewDustPerfect(Projectile.Center, DustID.Venom, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
				pop.noGravity = true;
			}
		}
	}

	/// <summary>Gas left hanging where a toxic bubble burst.</summary>
	public class ToxicCloud : ModProjectile
	{
		private const int Lifetime = 300;
		private const int VenomTime = 240;

		private static readonly Color Fumes = new(140, 220, 120);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.ToxicBubble}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.ToxicBubble];

		public override void SetDefaults()
		{
			Projectile.width = 100;
			Projectile.height = 100;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI()
		{
			// The cloud barely moves: it hangs and spreads.
			Projectile.velocity = new Vector2(0f, -0.06f);
			Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Age, true) * Utils.GetLerpValue(0f, 60f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Fumes.ToVector3() * 0.25f * Projectile.Opacity);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 at = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * 0.5f, Projectile.height * 0.5f);

				Dust fumes = Dust.NewDustPerfect(at, DustID.Venom, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-0.8f, -0.2f)),
					120, default, Main.rand.NextFloat(1.1f, 1.8f) * Projectile.Opacity);
				fumes.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Venom, VenomTime);
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
