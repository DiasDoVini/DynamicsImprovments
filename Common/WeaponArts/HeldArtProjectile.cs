using System;
using System.IO;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader.IO;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Base for arts where the player keeps the weapon in hand (stabs, slashes). The weapon is drawn
	/// with its own sprite and hits along the blade. ai[0] = item type, ai[1] = timer, ai[2] = aim angle.
	/// Subclasses only describe where the blade is at each moment in <see cref="UpdateBlade"/>.
	/// </summary>
	public abstract class HeldArtProjectile : ModProjectile
	{
		// Only used as a fallback; the real sprite comes from the weapon.
		public override string Texture => $"Terraria/Images/Item_{ItemID.CopperShortsword}";

		protected Player Owner => Main.player[Projectile.owner];

		protected int ItemType => (int)Projectile.ai[0];

		protected ref float Timer => ref Projectile.ai[1];

		protected float AimAngle
		{
			get => Projectile.ai[2];
			set => Projectile.ai[2] = value;
		}

		protected int AimDirection => MathF.Cos(AimAngle) < 0f ? -1 : 1;

		/// <summary>Total length of the art, in ticks.</summary>
		public abstract int Duration { get; }

		// Set every tick by UpdateBlade.
		protected Vector2 Handle;
		protected float BladeAngle;

		// Where a clone stands relative to the player, or zero when the real player performs the art.
		private Vector2 phantomOffset;

		/// <summary>True when a clone performs this art instead of the player.</summary>
		protected bool IsPhantom => phantomOffset != Vector2.Zero;

		/// <summary>Where the art happens: the clone's hand, or the player's.</summary>
		protected Vector2 HandPosition => IsPhantom ? Owner.Center + phantomOffset : Owner.RotatedRelativePoint(Owner.MountedCenter);

		/// <summary>Turns this art into a clone standing <paramref name="offset"/> away from the player.</summary>
		public void MakePhantom(Vector2 offset)
		{
			phantomOffset = offset;

			// The aim was worked out from the player's position, so point it again from the clone's.
			if (Projectile.owner == Main.myPlayer)
			{
				AimAngle = (Main.MouseWorld - (Owner.Center + offset)).ToRotation();
			}

			Projectile.netUpdate = true;
		}

		/// <summary>Moves the clone, for arts that dash.</summary>
		protected void MovePhantom(Vector2 delta)
		{
			phantomOffset += delta;
			Projectile.netUpdate = true;
		}

		protected float BladeLength => (Main.dedServ ? WeaponSprite.LengthOf(ItemType) : GetSprite().Length) * Projectile.scale;

		// Prefer the real held item so prefixes (e.g. Large) apply.
		protected Item ArtItem => Owner.HeldItem.type == ItemType ? Owner.HeldItem : ContentSamples.ItemsByType[ItemType];

		// Which way the sprite is mirrored. Facing right the blade edge faces clockwise; rising swings
		// (which go counter-clockwise) mirror it so the edge leads the swing.
		protected virtual bool FlipSprite => AimDirection == -1;

		/// <summary>When true, the owner keeps re-aiming at the cursor while the art runs.</summary>
		protected virtual bool TracksCursor => false;

		/// <summary>True for weapons held by their middle, like bows, instead of by a handle.</summary>
		protected virtual bool DrawFromCenter => false;

		/// <summary>The angle the sprite is drawn at, when that differs from where the weapon points.</summary>
		protected virtual float SpriteAngle => BladeAngle;

		/// <summary>Client only. Override for weapons whose sprite points some other way (e.g. bows).</summary>
		protected virtual WeaponSprite GetSprite() => WeaponSprite.For(ItemType);

		protected abstract void UpdateBlade();

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.ownerHitCheck = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 2;
		}

		public override void AI()
		{
			if (!Owner.active || Owner.dead || Owner.CCed || Timer >= Duration)
			{
				Projectile.Kill();
				return;
			}

			Timer++;
			Projectile.timeLeft = 2;
			Projectile.velocity = Vector2.Zero;
			Projectile.scale = Owner.GetAdjustedItemScale(ArtItem);

			if (Projectile.owner == Main.myPlayer)
			{
				// Arts can run for an open-ended time (charging), so keep the weapon locked while alive.
				Owner.GetModPlayer<WeaponArtPlayer>().BusyTime = 2;

				if (TracksCursor)
				{
					AimAt(Main.MouseWorld);
				}
			}

			// A clone has its own body to pose; the real player must be left alone.
			if (!IsPhantom)
			{
				Owner.ChangeDir(AimDirection);
				Owner.heldProj = Projectile.whoAmI;
			}

			UpdateBlade();

			Projectile.Center = Handle + BladeAngle.ToRotationVector2() * (BladeLength * 0.5f);

			if (!IsPhantom)
			{
				Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, BladeAngle - MathHelper.PiOver2);
			}
		}

		private void AimAt(Vector2 target)
		{
			// A clone aims from where it stands, not from the player.
			float angle = (target - HandPosition).ToRotation();

			// Only sync when the aim moved enough to matter, not every tick.
			if (MathF.Abs(MathHelper.WrapAngle(angle - AimAngle)) > 0.05f)
			{
				AimAngle = angle;
				Projectile.netUpdate = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			return BladeHits(targetHitbox, BladeAngle);
		}

		protected bool BladeHits(Rectangle targetHitbox, float angle)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Handle, Handle + angle.ToRotationVector2() * BladeLength, 14f * Projectile.scale, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			modifiers.HitDirectionOverride = AimDirection;
		}

		/// <summary>The clone wielding this art, drawn before the weapon so the blade sits on top.</summary>
		protected void DrawPhantom()
		{
			// A projectile held in the hand is drawn from inside the player's own draw, and drawing a
			// player from there tramples the draw set the game is in the middle of using.
			if (IsPhantom && Owner.heldProj != Projectile.whoAmI)
			{
				PhantomRenderer.Draw(Owner, Owner.Center + phantomOffset, AimDirection, BladeAngle - MathHelper.PiOver2, 0.65f);
			}
		}

		public override void SendExtraAI(BinaryWriter writer)
		{
			writer.WriteVector2(phantomOffset);
		}

		public override void ReceiveExtraAI(BinaryReader reader)
		{
			phantomOffset = reader.ReadVector2();
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// Nothing to draw before the first update has placed the blade.
			if (Timer <= 0f || ItemType <= ItemID.None)
			{
				return false;
			}

			DrawPhantom();

			WeaponSprite sprite = GetSprite();
			Color color = Projectile.GetAlpha(lightColor);

			DrawAfterimages(sprite, color);

			if (DrawFromCenter)
			{
				sprite.DrawCentered(Handle, SpriteAngle, FlipSprite, color, Projectile.scale);
			}
			else
			{
				sprite.Draw(Handle, SpriteAngle, FlipSprite, color, Projectile.scale);
			}

			return false;
		}

		protected virtual void DrawAfterimages(WeaponSprite sprite, Color color)
		{
		}

		/// <summary>Fading copies of the blade along the recent part of a swing.</summary>
		protected void DrawSwingTrail(WeaponSprite sprite, Color color, Func<float, float> angleAt, float startTime, int count = 5)
		{
			for (int i = count; i >= 1; i--)
			{
				float time = Timer - i * 0.5f;

				if (time <= startTime)
				{
					continue;
				}

				float fade = 0.45f * (1f - i / (float)(count + 1));
				sprite.Draw(Handle, angleAt(time), FlipSprite, color * fade, Projectile.scale);
			}
		}
	}
}
