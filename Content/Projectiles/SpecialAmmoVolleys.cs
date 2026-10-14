using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Star Cannon's Constellation: the charge decides how many stars answer, and they come down
	/// on the cursor from the sky instead of out of the barrel. One fallen star apiece.
	/// </summary>
	public class StarfallCall : ChargedShotProjectile
	{
		private const int MinStars = 5;
		private const int MaxStars = 15;
		private const float DropHeight = 760f;
		private const float Scatter = 300f;
		private const float DamageMultiplier = 1.5f;

		protected override Color ChargeColor => new(255, 245, 180);

		protected override int ChargeDustType => DustID.YellowStarfish;

		protected override void Fire()
		{
			Vector2 target = Main.MouseWorld;
			int stars = (int)MathHelper.Lerp(MinStars, MaxStars, Charge);

			for (int i = 0; i < stars; i++)
			{
				// Each star costs its own; the call ends early if the pouch runs dry.
				if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
				{
					break;
				}

				Vector2 landing = target + Main.rand.NextVector2Circular(Scatter, Scatter * 0.4f);
				Vector2 from = landing + new Vector2(Main.rand.NextFloat(-Scatter, Scatter), -DropHeight - Main.rand.NextFloat(240f));
				Vector2 velocity = (landing - from).SafeNormalize(Vector2.UnitY) * speed * 1.3f;

				int index = Projectile.NewProjectile(Source(ammo), from, velocity, type,
					(int)(damage * DamageMultiplier), knockback, Projectile.owner);

				ArtEmpowerment.Empower(index, 1.3f);
			}

			SoundEngine.PlaySound(SoundID.Item9 with { Pitch = -0.2f }, Owner.Center);
			MuzzleBlast(DustID.YellowStarfish, 16, 0.6f);
		}
	}

	/// <summary>
	/// The Super Star Cannon's Supernova: several stars packed into one far too big for the barrel,
	/// dropped whole onto the cursor.
	/// </summary>
	public class SupernovaCall : ChargedShotProjectile
	{
		private const float DropHeight = 900f;
		private const float MinDamage = 4f;
		private const float MaxDamage = 9f;

		protected override int MaxChargeTime => 120;

		protected override Color ChargeColor => new(255, 235, 150);

		protected override int ChargeDustType => DustID.YellowStarfish;

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			// A star that size is worth a handful of ordinary ones.
			SpendAmmo(3 + (int)(Charge * 5f));

			Vector2 target = Main.MouseWorld;

			Projectile.NewProjectile(Source(ammo), new Vector2(target.X, target.Y - DropHeight), Vector2.UnitY * 30f,
				ModContent.ProjectileType<SupernovaStar>(), (int)(damage * MathHelper.Lerp(MinDamage, MaxDamage, Charge)),
				knockback * 3f, Projectile.owner, target.Y, type);

			SoundEngine.PlaySound(SoundID.Item92, Owner.Center);
			MuzzleBlast(DustID.YellowStarfish, 24, 0.7f);
		}
	}

	/// <summary>The Candy Corn Rifle's Sugar Rush: a long spray of candy bouncing off everything.</summary>
	public class SugarSpray : RepeatingShotProjectile
	{
		protected override int Shots => 22;

		protected override int Interval => 3;

		protected override float Spread => 0.28f;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void OnShot(int index)
		{
			ArtEmpowerment.Empower(index, Main.rand.NextFloat(1f, 1.5f), extraPierce: 1);
		}
	}

	/// <summary>
	/// The Nail Gun's Pin Down: a burst of nails that leaves the target unable to move, and then the
	/// nails go off where they are stuck.
	/// </summary>
	public class NailPin : RepeatingShotProjectile
	{
		private const int PinTime = 5 * 60;
		private const float BurstDamage = 2.5f;
		private const float BurstRadius = 90f;
		private const float BurstRange = 1400f;

		protected override int Shots => 12;

		protected override int Interval => 4;

		protected override float Spread => 0.12f;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void OnShot(int index)
		{
			ArtEmpowerment.Empower(index, 1.15f, pinTime: PinTime);
		}

		protected override void UpdateBlade()
		{
			base.UpdateBlade();

			// Once the last nail is in, every one of them goes off at once.
			if (Projectile.owner == Main.myPlayer && (int)Timer == Duration - 4)
			{
				BurstNails();
			}
		}

		private void BurstNails()
		{
			int pinned = ModContent.BuffType<Pinned>();
			bool any = false;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.HasBuff(pinned) || Vector2.Distance(npc.Center, Owner.Center) > BurstRange)
				{
					continue;
				}

				any = true;

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), npc.Center, Vector2.Zero,
					ModContent.ProjectileType<LightBurst>(), (int)(Projectile.damage * BurstDamage),
					Projectile.knockBack, Projectile.owner, BurstRadius, 1f);
			}

			if (any)
			{
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f }, Owner.Center);
			}
		}
	}

	/// <summary>
	/// The Elf Melter's Meltdown: a jet held on one spot, which only gets hotter the longer it burns.
	/// </summary>
	public class MeltdownJet : HeldArtProjectile
	{
		private const int MaxTime = 5 * 60;
		private const int MinHoldTime = 10;
		private const float JetLength = 300f;
		private const float JetWidth = 26f;
		private const int AmmoInterval = 8;
		private const float MaxHeat = 1.5f;
		private const float HeatTime = 120f;

		private static readonly Color Flame = new(255, 150, 50);

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		/// <summary>How far the jet has burned in: the longer it is kept on, the deeper it cuts.</summary>
		private float Heat => MathHelper.Min(MaxHeat, Timer / HeatTime * MaxHeat);

		private Vector2 JetEnd => Handle + BladeAngle.ToRotationVector2() * JetLength;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		public override void SetDefaults()
		{
			base.SetDefaults();

			Projectile.DamageType = DamageClass.Ranged;
			Projectile.localNPCHitCooldown = 12;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition + AimAngle.ToRotationVector2() * 4f;

			Lighting.AddLight(JetEnd, Flame.ToVector3() * (0.6f + Heat * 0.3f));

			SprayFlames();

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// The tank drains the whole time the jet is on.
			if ((int)Timer % AmmoInterval == 0 && !Owner.PickAmmo(ArtItem, out _, out _, out _, out _, out _, IsPhantom))
			{
				Projectile.Kill();
				return;
			}

			if (!WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Projectile.Kill();
			}
		}

		private void SprayFlames()
		{
			if (Main.dedServ)
			{
				return;
			}

			Vector2 direction = BladeAngle.ToRotationVector2();

			for (int i = 0; i < 6; i++)
			{
				float along = Main.rand.NextFloat(JetLength);
				Vector2 at = Handle + direction * along + direction.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-14f, 14f) * (along / JetLength);

				Dust flame = Dust.NewDustPerfect(at, Main.rand.NextBool(4) ? DustID.InfernoFork : DustID.Torch,
					direction * Main.rand.NextFloat(3f, 9f), 0, default, 1.6f + Heat * 0.4f);
				flame.noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Handle, JetEnd, JetWidth, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			base.ModifyHitNPC(target, ref modifiers);

			modifiers.FinalDamage *= 1f + Heat;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			// Melting is the point: it burns, and the armour runs.
			target.AddBuff(BuffID.OnFire3, 300);
			target.AddBuff(BuffID.Ichor, 300);
		}
	}
}
