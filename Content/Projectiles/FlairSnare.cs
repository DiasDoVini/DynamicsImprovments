using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Flairon's Water Prison: the flail head flies at the cursor and latches onto the first enemy
	/// it touches, holding it in a bubble for as long as the art key is held.
	/// </summary>
	public class FlairSnare : HeldArtProjectile
	{
		private const int MaxTime = 600;
		private const int MinHoldTime = 6;
		private const float FlySpeed = 20f;
		private const float Reach = 560f;
		private const float HeadSize = 34f;

		private static readonly Color Water = new(90, 180, 255);

		// Where the head is right now, as an offset from the hand, and who it caught.
		private Vector2 head;
		private int caught = -1;

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => caught < 0;

		protected override void UpdateBlade()
		{
			// The weapon stays in hand, pointed at the head; the head is the part that travels.
			Handle = HandPosition;
			BladeAngle = head == Vector2.Zero ? AimAngle : head.ToRotation();

			if (Timer == 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.2f }, Owner.Center);
			}

			MoveHead();
			HoldPrisoner();

			Projectile.Center = HandPosition + head;

			// Letting go frees whatever was caught.
			if (Projectile.owner == Main.myPlayer && !WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Timer = Duration;
			}
		}

		private void MoveHead()
		{
			if (caught >= 0 && Main.npc[caught].active)
			{
				// Latched: the head rides the enemy it caught.
				head = Main.npc[caught].Center - HandPosition;
				return;
			}

			caught = -1;

			Vector2 target = Projectile.owner == Main.myPlayer ? Main.MouseWorld : HandPosition + AimAngle.ToRotationVector2() * Reach;
			Vector2 desired = (target - (HandPosition + head)).SafeNormalize(Vector2.UnitX) * FlySpeed;

			head = Vector2.Clamp(head + desired, new Vector2(-Reach), new Vector2(Reach));
		}

		/// <summary>Keeps the bubble around the catch, and the catch inside the bubble.</summary>
		private void HoldPrisoner()
		{
			if (caught < 0)
			{
				return;
			}

			NPC prisoner = Main.npc[caught];

			if (!prisoner.active)
			{
				caught = -1;
				return;
			}

			ArtFreeze.Hold(prisoner, 20);

			if (Projectile.owner != Main.myPlayer || (int)Timer % 20 != 0)
			{
				return;
			}

			// The bubble gnaws at whatever it holds.
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), prisoner.Center, Vector2.Zero,
				ModContent.ProjectileType<WaterPrison>(), Projectile.damage / 2, 0f, Projectile.owner, prisoner.whoAmI + 1);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (caught >= 0)
			{
				return;
			}

			caught = target.whoAmI;
			Projectile.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Item54 with { Pitch = -0.2f }, target.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero,
					ModContent.ProjectileType<WaterPrison>(), Projectile.damage / 2, 0f, Projectile.owner, target.whoAmI + 1);
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 at = HandPosition + head;
			Rectangle hitbox = new((int)(at.X - HeadSize * 0.5f), (int)(at.Y - HeadSize * 0.5f), (int)HeadSize, (int)HeadSize);

			return hitbox.Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			// The chain out to the head, and the head itself.
			Vector2 at = HandPosition + head;
			Vector2 span = at - HandPosition;

			// The weapon's own chain, not a generic one.
			int shot = ContentSamples.ItemsByType.TryGetValue(ItemType, out Item sample) ? sample.shoot : ProjectileID.None;
			ArtTextures.DrawChain(HandPosition, at, Color.White, 1f, ArtTextures.ChainFor(shot));
			ArtTextures.DrawGlow(at, Water * 0.8f, HeadSize * 1.6f);

			// The flail head the weapon actually swings, not its inventory icon.
			WeaponSprite.Shot(ItemType, -MathHelper.PiOver2)
				.DrawCentered(at, BladeAngle, false, Projectile.GetAlpha(lightColor), 1f);

			return false;
		}
	}
}
