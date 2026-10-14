using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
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
	/// The Bee Keeper's Hive: planted on the ground, it keeps spitting bees at whatever comes near
	/// for as long as it stands.
	/// </summary>
	public class BeeHiveTotem : ModProjectile
	{
		private const int Lifetime = 15 * 60;
		private const int Interval = 18;
		private const float Range = 560f;
		private const int Bees = 2;

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.BeeHive}";

		// The borrowed sprite may be a strip; without this its frames are drawn stacked.
		public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.BeeHive];

		public override void SetDefaults()
		{
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 12f, Age, true) * Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.1f);

			if (Age % Interval != 0 || Projectile.owner != Main.myPlayer)
			{
				return;
			}

			NPC target = ArtTargeting.Nearest(Projectile.Center, Range);

			if (target == null)
			{
				return;
			}

			Player owner = Main.player[Projectile.owner];

			for (int i = 0; i < Bees; i++)
			{
				Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.5f)
					* Main.rand.NextFloat(6f, 9f);

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
					owner.beeType(), owner.beeDamage(Projectile.damage), owner.beeKB(0f), Projectile.owner);
			}

			SoundEngine.PlaySound(SoundID.Item97 with { Volume = 0.4f }, Projectile.Center);
		}
	}

	/// <summary>
	/// The Breaker Blade's Guard Breaker: one slow chop, brought down with both hands, that leaves
	/// whatever it lands on with no armour worth the name.
	/// </summary>
	public class GuardBreakerSwing : HeldArtProjectile
	{
		private const int WindUp = 26;
		private const int Swing = 12;
		private const int Recover = 12;
		private const int SunderTime = 10 * 60;

		public override int Duration => WindUp + Swing + Recover;

		/// <summary>The blade only bites on the way down.</summary>
		public override bool? CanDamage() => Timer > WindUp && Timer <= WindUp + Swing;

		protected override void UpdateBlade()
		{
			Handle = HandPosition;

			float raised = AimAngle - MathHelper.Pi * 0.75f * AimDirection;
			float landed = AimAngle + MathHelper.Pi * 0.2f * AimDirection;

			if (Timer <= WindUp)
			{
				// Held overhead, shaking with the weight of it.
				float shake = Timer > WindUp - 10 ? Main.rand.NextFloat(-0.03f, 0.03f) : 0f;
				BladeAngle = raised + shake;

				if (!Main.dedServ && Main.rand.NextBool(3))
				{
					Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;

					Dust weight = Dust.NewDustPerfect(tip, DustID.Stone, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.4f);
					weight.noGravity = true;
				}

				return;
			}

			float progress = MathHelper.Clamp((Timer - WindUp) / Swing, 0f, 1f);

			BladeAngle = MathHelper.Lerp(raised, landed, progress * progress);

			if (Timer == WindUp + 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.6f }, Owner.Center);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(ModContent.BuffType<Sundered>(), SunderTime);

			SoundEngine.PlaySound(SoundID.Item50 with { Pitch = -0.4f }, target.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 20; i++)
			{
				Dust shard = Dust.NewDustPerfect(target.Center, DustID.Stone, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.6f);
				shard.noGravity = true;
			}
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			if (Timer > WindUp)
			{
				float raised = AimAngle - MathHelper.Pi * 0.75f * AimDirection;
				float landed = AimAngle + MathHelper.Pi * 0.2f * AimDirection;

				DrawSwingTrail(sprite, color, time =>
				{
					float progress = MathHelper.Clamp((time - WindUp) / Swing, 0f, 1f);
					return MathHelper.Lerp(raised, landed, progress * progress);
				}, WindUp);
			}
		}
	}

	/// <summary>
	/// Base for arts that tear along the ground in front of the player, bursting at one spot after
	/// another. ai[0] = which way it runs.
	/// </summary>
	public abstract class GroundEruption : ModProjectile
	{
		protected abstract int Steps { get; }

		protected abstract int Interval { get; }

		protected abstract float Stride { get; }

		/// <summary>How far below a step the ground may be and still count.</summary>
		protected virtual int GroundReach => 10;

		/// <summary>What comes out of the ground at one spot. Owner only.</summary>
		protected abstract void Erupt(Vector2 spot, int index);

		private float Way => Projectile.ai[0] < 0f ? -1f : 1f;

		private Vector2 Start => new(Projectile.ai[1], Projectile.ai[2]);

		public override string Texture => $"Terraria/Images/Item_{ItemID.DirtBlock}";

		public override void SetDefaults()
		{
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Steps * Interval + 30;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;

			int age = Steps * Interval + 30 - Projectile.timeLeft;

			if (age % Interval != 0 || age / Interval >= Steps || Projectile.owner != Main.myPlayer)
			{
				return;
			}

			int index = age / Interval;
			Vector2 spot = Start + new Vector2(Way * Stride * (index + 1), 0f);

			if (FindGround(spot, GroundReach) is Vector2 ground)
			{
				Erupt(ground, index);
			}
		}

		/// <summary>The floor around a point: a little above it or a few tiles below.</summary>
		protected static Vector2? FindGround(Vector2 from, int reach)
		{
			Point tile = from.ToTileCoordinates();

			for (int step = -2; step < reach; step++)
			{
				int y = tile.Y + step;

				if (WorldGen.InWorld(tile.X, y, 5) && WorldGen.SolidTile(tile.X, y))
				{
					return new Vector2(from.X, y * 16f);
				}
			}

			return null;
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>The Fiery Greatsword's Eruption: a crack that runs along the ground spitting lava.</summary>
	public class LavaFissure : GroundEruption
	{
		private const float CarpetDamage = 0.5f;

		protected override int Steps => 9;

		protected override int Interval => 6;

		protected override float Stride => 64f;

		protected override void Erupt(Vector2 spot, int index)
		{
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot - new Vector2(0f, 24f), Vector2.Zero,
				ModContent.ProjectileType<FlameCarpet>(), (int)(Projectile.damage * CarpetDamage), 0f, Projectile.owner);

			// A gout thrown straight up out of the crack.
			for (int i = 0; i < 3; i++)
			{
				Vector2 velocity = new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(-13f, -8f));

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, velocity,
					ProjectileID.MolotovFire, Projectile.damage, Projectile.knockBack, Projectile.owner);
			}

			SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.5f }, spot);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 14; i++)
			{
				Dust lava = Dust.NewDustPerfect(spot, DustID.Lava, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-9f, -3f)),
					0, default, 2f);
				lava.noGravity = Main.rand.NextBool();
			}
		}
	}

	/// <summary>The Blade of Grass's Roots: thorns tearing up out of the ground in a line.</summary>
	public class ThornRoots : GroundEruption
	{
		protected override int Steps => 8;

		protected override int Interval => 5;

		protected override float Stride => 58f;

		protected override void Erupt(Vector2 spot, int index)
		{
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero,
				ModContent.ProjectileType<RootSpike>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}

	/// <summary>One thorn out of the ground: it holds what it catches and leaves it poisoned.</summary>
	public class RootSpike : ModProjectile
	{
		private const int Lifetime = 90;
		private const int GrowTime = 10;
		private const float Height = 90f;
		private const int PinTime = 3 * 60;
		private const int PoisonTime = 5 * 60;

		private int Age => Lifetime - Projectile.timeLeft;

		private float Grown => MathHelper.Clamp(Age / (float)GrowTime, 0f, 1f);

		public override string Texture => $"Terraria/Images/Item_{ItemID.BladeofGrass}";

		public override void SetDefaults()
		{
			Projectile.width = 26;
			Projectile.height = (int)Height;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
		{
			// Spawned on the ground line, so the whole thorn has to be lifted to stand on top of it
			// instead of being buried half under.
			Projectile.position.Y -= Projectile.height * 0.5f;

			SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Grown * Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

			if (Main.dedServ || !Main.rand.NextBool(3))
			{
				return;
			}

			Dust leaf = Dust.NewDustPerfect(Projectile.Bottom - new Vector2(0f, Main.rand.NextFloat(Height * Grown)),
				DustID.GrassBlades, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1.2f);
			leaf.noGravity = true;
		}

		public override bool? CanDamage() => Grown >= 0.4f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(ModContent.BuffType<Pinned>(), PinTime);
			target.AddBuff(BuffID.Poisoned, PoisonTime);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// Built out of the game's own bramble: the Nettle Burst's vine stacked on end and capped
			// with its thorny tip. The pieces already stand upright, so none of them is turned.
			Rectangle piece = ArtTextures.FrameOf(ProjectileID.NettleBurstRight, out Texture2D vine);
			Rectangle cap = ArtTextures.FrameOf(ProjectileID.NettleBurstEnd, out Texture2D thorn);

			Color color = Projectile.GetAlpha(Lighting.GetColor(Projectile.Center.ToTileCoordinates()));
			Vector2 root = Projectile.Bottom;
			float grown = Height * Grown;
			int segments = System.Math.Max(1, (int)(grown / piece.Height));

			for (int i = 0; i < segments; i++)
			{
				Vector2 at = root - new Vector2(0f, (i + 0.5f) * piece.Height);

				Main.EntitySpriteDraw(vine, at - Main.screenPosition, piece, color,
					0f, piece.Size() * 0.5f, 1f, SpriteEffects.None);
			}

			Main.EntitySpriteDraw(thorn, root - new Vector2(0f, segments * piece.Height + cap.Height * 0.5f) - Main.screenPosition,
				cap, color, 0f, cap.Size() * 0.5f, 1f, SpriteEffects.None);

			return false;
		}
	}

	/// <summary>
	/// The Seedler's Giant Seed: lobbed at the cursor and bursting into a storm of thorns in every
	/// direction at once.
	/// </summary>
	public class GiantSeed : ModProjectile
	{
		private const int Thorns = 30;
		private const float DrawScale = 1.4f;
		private const float ThornDamage = 0.6f;

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SeedlerNut}";

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.scale = DrawScale;
		}

		public override void AI()
		{
			// Straight at what it was aimed at, like the swing it came out of.
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust leaf = Dust.NewDustPerfect(Projectile.Center, DustID.GrassBlades, -Projectile.velocity * 0.15f, 0, default, 1.4f);
				leaf.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// One frame of the seed, not the whole strip: drawing the strip strings copies of it out
			// behind the shot.
			Rectangle frame = ArtTextures.FrameOf(ProjectileID.SeedlerNut, out Texture2D seed);

			Main.EntitySpriteDraw(seed, Projectile.Center - Main.screenPosition, frame,
				Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() * 0.5f,
				Projectile.scale, SpriteEffects.None);

			return false;
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.5f }, Projectile.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				for (int i = 0; i < Thorns; i++)
				{
					Vector2 velocity = (MathHelper.TwoPi * i / Thorns).ToRotationVector2().RotatedByRandom(0.1f)
						* Main.rand.NextFloat(6f, 13f);

					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
						ProjectileID.SeedlerThorn, (int)(Projectile.damage * ThornDamage), Projectile.knockBack, Projectile.owner);
				}
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 26; i++)
			{
				Dust husk = Dust.NewDustPerfect(Projectile.Center, DustID.GrassBlades, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.6f);
				husk.noGravity = Main.rand.NextBool();
			}
		}
	}

	/// <summary>A wave of shadow thrown off the Light's Bane with every swing it takes.</summary>
	public class ShadowWave : ModProjectile
	{
		private const int Lifetime = 70;
		private const float Span = 1.1f;
		private const float Depth = 70f;

		private static readonly Color Shadow = new(120, 70, 170);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.LightsBane}";

		public override void SetDefaults()
		{
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Utils.GetLerpValue(0f, 6f, Age, true) * Utils.GetLerpValue(0f, 24f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Shadow.ToVector3() * 0.4f);

			if (Main.dedServ || !Main.rand.NextBool(2))
			{
				return;
			}

			Dust gloom = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(20f, 20f), DustID.ShadowbeamStaff,
				-Projectile.velocity * 0.1f, 100, default, 1.3f);
			gloom.noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.CursedInferno, 240);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawCrescent(Projectile.Center, Projectile.rotation, Depth, Span,
				ArtTextures.Additive(Shadow) * (0.85f * Projectile.Opacity));

			return false;
		}
	}
}
