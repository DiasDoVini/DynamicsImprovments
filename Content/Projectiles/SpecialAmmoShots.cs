using AstralFx.Systems;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Stynger's packed bolt: it arcs out and comes apart into shrapnel wherever it lands.
	/// ai[0] = how many pieces.
	/// </summary>
	public class ClusterBolt : ModProjectile
	{
		private const float Gravity = 0.24f;
		private const float MaxFall = 16f;

		private int Shrapnel => (int)Projectile.ai[0];

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Stynger}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.Stynger];

		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
		}

		public override void AI()
		{
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, MaxFall);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Lighting.AddLight(Projectile.Center, 0.4f, 0.25f, 0.1f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust trail = Dust.NewDustPerfect(Projectile.Center, DustID.Smoke, -Projectile.velocity * 0.1f, 120, default, 1.1f);
				trail.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.2f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// The blast itself, and then the pieces thrown everywhere by it.
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 90f, 1f);

			int pieces = System.Math.Max(4, Shrapnel);

			for (int i = 0; i < pieces; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / pieces).ToRotationVector2().RotatedByRandom(0.2f) * Main.rand.NextFloat(5f, 12f);

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
					ProjectileID.StyngerShrapnel, Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner);
			}
		}
	}

	/// <summary>A pool of fire left burning on the ground by the flamethrowers' Backdraft.</summary>
	public class FlameCarpet : ModProjectile
	{
		private const int Lifetime = 260;

		private static readonly Color Flame = new(255, 150, 50);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Flames}";

		public override void SetDefaults()
		{
			Projectile.width = 110;
			Projectile.height = 48;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 24;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 10f, Age, true) * Utils.GetLerpValue(0f, 40f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Flame.ToVector3() * Projectile.Opacity);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.width, Projectile.height * 0.4f);

				Dust flame = Dust.NewDustPerfect(at, DustID.Torch, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-3.2f, -1.4f)),
					0, default, Main.rand.NextFloat(1.4f, 2.2f) * Projectile.Opacity);
				flame.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.OnFire3, 240);
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>
	/// The Snowball Cannon's Avalanche: a snowball that rolls along the ground, picking up snow and
	/// weight the further it gets.
	/// </summary>
	public class AvalancheBall : ModProjectile
	{
		private const int Lifetime = 420;
		private const float Gravity = 0.4f;
		private const float MaxScale = 3.2f;
		private const float GrowthPerTick = 0.012f;
		private const int BaseSize = 22;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SnowBallFriendly}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.SnowBallFriendly];

		public override void SetDefaults()
		{
			Projectile.width = BaseSize;
			Projectile.height = BaseSize;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			// It only grows while it is actually rolling somewhere.
			if (System.Math.Abs(Projectile.velocity.X) > 0.5f && Projectile.scale < MaxScale)
			{
				Projectile.scale += GrowthPerTick;

				int size = (int)(BaseSize * Projectile.scale);

				if (size != Projectile.width)
				{
					Vector2 bottom = Projectile.Bottom;
					Projectile.Resize(size, size);
					Projectile.Bottom = bottom;
				}
			}

			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, 16f);
			Projectile.rotation += Projectile.velocity.X * 0.04f;

			Lighting.AddLight(Projectile.Center, 0.3f, 0.35f, 0.45f);

			if (Main.dedServ || !Main.rand.NextBool(2))
			{
				return;
			}

			Dust snow = Dust.NewDustPerfect(Projectile.Bottom + Main.rand.NextVector2Circular(Projectile.width * 0.4f, 4f),
				DustID.SnowBlock, new Vector2(-Projectile.velocity.X * 0.2f, Main.rand.NextFloat(-2f, -0.5f)), 0, default, Projectile.scale);
			snow.noGravity = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			// It rolls over what it lands on and stops only when it runs into a wall.
			if (System.Math.Abs(oldVelocity.Y) > 1f && Projectile.velocity.Y != oldVelocity.Y)
			{
				Projectile.velocity.Y = -oldVelocity.Y * 0.25f;
			}

			if (Projectile.velocity.X != oldVelocity.X)
			{
				SoundEngine.PlaySound(SoundID.Item50, Projectile.Center);
				return true;
			}

			return false;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			// A bigger ball hits like one.
			modifiers.FinalDamage *= Projectile.scale;
			modifiers.Knockback *= Projectile.scale;
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item50, Projectile.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 20 * Projectile.scale; i++)
			{
				Dust.NewDustPerfect(Projectile.Center, DustID.SnowBlock, Main.rand.NextVector2Circular(6f, 6f), 0, default, Projectile.scale);
			}
		}
	}

	/// <summary>
	/// The Sandgun's Sandstorm: a whirl of sand that walks forward, dragging whatever it catches into
	/// itself, and drops the sand it was made of when it dies out.
	/// </summary>
	public class SandstormVortex : ModProjectile
	{
		private const int Lifetime = 260;
		private const float PullRange = 230f;
		private const float PullStrength = 0.4f;
		private const int SandDropped = 6;

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SandBallGun}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.SandBallGun];

		public override void SetDefaults()
		{
			Projectile.width = 90;
			Projectile.height = 130;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 18;
		}

		public override void AI()
		{
			Projectile.Opacity = Utils.GetLerpValue(0f, 16f, Age, true) * Utils.GetLerpValue(0f, 40f, Projectile.timeLeft, true);
			Projectile.rotation += 0.2f;

			Drag();

			if (Main.dedServ)
			{
				return;
			}

			DistortionSystem.Add(Projectile.Center, PullRange, 0.25f * Projectile.Opacity, DistortionKind.Swirl, Projectile.rotation);

			for (int i = 0; i < 4; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 at = Projectile.Center + angle.ToRotationVector2() * Main.rand.NextFloat(20f, 90f);

				Dust sand = Dust.NewDustPerfect(at, DustID.Sand, angle.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 5f,
					0, default, 1.4f * Projectile.Opacity);
				sand.noGravity = true;
			}
		}

		/// <summary>Everything nearby gets pulled toward the eye of the whirl.</summary>
		private void Drag()
		{
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || npc.boss || npc.knockBackResist <= 0f)
				{
					continue;
				}

				Vector2 toCenter = Projectile.Center - npc.Center;

				if (toCenter.Length() < PullRange)
				{
					npc.velocity += toCenter.SafeNormalize(Vector2.Zero) * PullStrength * npc.knockBackResist;
				}
			}
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			DropSand();
		}

		/// <summary>The sand it was carrying, left in a small heap where it fell apart.</summary>
		private void DropSand()
		{
			Point center = Projectile.Bottom.ToTileCoordinates();

			for (int i = 0; i < SandDropped; i++)
			{
				int x = center.X + Main.rand.Next(-2, 3);
				int y = center.Y + Main.rand.Next(-1, 2);

				if (!WorldGen.InWorld(x, y, 10) || Main.tile[x, y].HasTile || !WorldGen.SolidTile(x, y + 1))
				{
					continue;
				}

				if (WorldGen.PlaceTile(x, y, TileID.Sand, mute: true, forced: false, Projectile.owner) && Main.netMode == NetmodeID.MultiplayerClient)
				{
					NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, x, y, TileID.Sand);
				}
			}
		}
	}

	/// <summary>
	/// The Super Star Cannon's Supernova: a star far too big for the barrel, dropped on the cursor.
	/// ai[0] = the height it falls to, ai[1] = which star the burst throws out.
	/// </summary>
	public class SupernovaStar : ModProjectile
	{
		private const float FallSpeed = 30f;
		private const float BlastRadius = 220f;
		private const int Starlets = 14;
		private const float DrawScale = 2.6f;

		private static readonly Color Starlight = new(255, 240, 160);

		private float TargetY => Projectile.ai[0];

		private int StarletType => (int)Projectile.ai[1];

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SuperStar}";

		public override void SetDefaults()
		{
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.velocity.Y = FallSpeed;
			Projectile.rotation += 0.25f;

			Lighting.AddLight(Projectile.Center, Starlight.ToVector3());

			if (Projectile.Center.Y >= TargetY)
			{
				Burst();
				return;
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 3; i++)
			{
				Dust spark = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.YellowStarfish,
					-Projectile.velocity * 0.12f, 0, default, 1.8f);
				spark.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Burst();
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Burst();

		private void Burst()
		{
			if (Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<LightBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, BlastRadius);

				// The star comes apart into the smaller ones it was packed from.
				for (int i = 0; i < Starlets; i++)
				{
					Vector2 velocity = (MathHelper.TwoPi * i / Starlets).ToRotationVector2() * Main.rand.NextFloat(8f, 14f);

					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
						StarletType > ProjectileID.None ? StarletType : ProjectileID.StarCannonStar,
						Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
				}
			}

			Projectile.Kill();
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

			if (!Main.dedServ)
			{
				DistortionSystem.AddPulse(Projectile.Center, BlastRadius * 2f, 30f, 24, Starlight);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawGlow(Projectile.Center, Starlight with { A = 0 } * 0.8f, 160f);

			Rectangle frame = ArtTextures.FrameOf(ProjectileID.SuperStar, out Texture2D texture);

			Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White,
				Projectile.rotation, frame.Size() * 0.5f, DrawScale, SpriteEffects.None);

			return false;
		}
	}

	/// <summary>
	/// The Flare Gun's marker: it finds the nearest enemy and burns on it, so everything the player
	/// throws at it lands that much harder.
	/// </summary>
	public class FlareMark : ModProjectile
	{
		private const float SeekRange = 900f;
		private const float TurnRate = 0.16f;
		private const int MarkTime = 12 * 60;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Flare}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.Flare];

		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 240;
		}

		public override void AI()
		{
			NPC target = ArtTargeting.Nearest(Projectile.Center, SeekRange);

			if (target != null)
			{
				Vector2 wanted = (target.Center - Projectile.Center).SafeNormalize(Projectile.velocity) * Projectile.velocity.Length();
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, TurnRate);
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Lighting.AddLight(Projectile.Center, 0.8f, 0.45f, 0.15f);

			if (!Main.dedServ)
			{
				Dust ember = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 100, default, 1.3f);
				ember.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(ModContent.BuffType<Marked>(), MarkTime);

			SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.3f }, target.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 18; i++)
			{
				Dust flash = Dust.NewDustPerfect(target.Center, DustID.Torch, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.6f);
				flash.noGravity = true;
			}
		}

		public override void OnSpawn(IEntitySource source)
		{
			SoundEngine.PlaySound(SoundID.Item11, Projectile.Center);
		}
	}
}
