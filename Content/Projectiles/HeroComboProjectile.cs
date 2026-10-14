using System;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Enchanted Sword's Hero's Combo: five different moves in a row, each sending a crescent
	/// flying toward the cursor. The blade itself also hits once per move.
	/// </summary>
	public class HeroComboProjectile : HeldArtProjectile
	{
		private enum Move
		{
			DownSlash,
			RisingSlash,
			Thrust,
			Spin,
			Finisher,
		}

		private readonly struct MoveInfo
		{
			public readonly Move Move;
			public readonly int Length;
			public readonly int SlashTick;
			public readonly float SlashSize;
			public readonly float SlashTilt;
			public readonly float SlashSpeed;
			public readonly float SlashDamage;

			public MoveInfo(Move move, int length, int slashTick, float slashSize, float slashTilt, float slashSpeed, float slashDamage)
			{
				Move = move;
				Length = length;
				SlashTick = slashTick;
				SlashSize = slashSize;
				SlashTilt = slashTilt;
				SlashSpeed = slashSpeed;
				SlashDamage = slashDamage;
			}
		}

		private static readonly MoveInfo[] Moves =
		{
			new(Move.DownSlash, 12, 5, 1f, 0.5f, 11f, 1f),
			new(Move.RisingSlash, 12, 5, 1f, -0.5f, 11f, 1f),
			new(Move.Thrust, 10, 3, 0.75f, 0f, 15f, 1f),
			new(Move.Spin, 16, 8, 1.35f, 0f, 10f, 1.25f),
			new(Move.Finisher, 18, 11, 1.9f, 0.3f, 12f, 2.5f),
		};

		// Pause between moves, holding the last pose.
		private const int Gap = 2;

		private const int FinisherWindup = 6;

		public override int Duration
		{
			get
			{
				int total = Gap * (Moves.Length - 1);

				foreach (MoveInfo move in Moves)
				{
					total += move.Length;
				}

				return total;
			}
		}

		protected override bool TracksCursor => true;

		// Rising swings go counter-clockwise; mirror the sprite so the blade edge leads.
		protected override bool FlipSprite
		{
			get
			{
				Move move = Moves[StageAt(Timer, out _, out _)].Move;
				return move is Move.RisingSlash or Move.Spin ? AimDirection == 1 : AimDirection == -1;
			}
		}

		/// <summary>Which move is running at <paramref name="time"/>, its local time, and when it started.</summary>
		private static int StageAt(float time, out float local, out int start)
		{
			start = 0;

			for (int i = 0; i < Moves.Length; i++)
			{
				int end = start + Moves[i].Length;

				// The gap after a move belongs to it, frozen at its last pose.
				if (time <= end + Gap || i == Moves.Length - 1)
				{
					local = MathHelper.Min(time - start, Moves[i].Length);
					return i;
				}

				start = end + Gap;
			}

			local = 0f;
			return 0;
		}

		private static float EaseOut(float t)
		{
			t = MathHelper.Clamp(t, 0f, 1f);
			return 1f - (1f - t) * (1f - t) * (1f - t);
		}

		/// <summary>Blade angle for a player facing right (0 = forward, negative = up), before mirroring.</summary>
		private static float FacingRightAngle(Move move, float local, int length)
		{
			float t = local / length;

			switch (move)
			{
				case Move.DownSlash:
					return MathHelper.Lerp(-MathHelper.PiOver2 - 0.4f, 1f, EaseOut(t));

				case Move.RisingSlash:
					return MathHelper.Lerp(1.1f, -MathHelper.PiOver2 - 0.5f, EaseOut(t));

				case Move.Spin:
					// A full turn over the head: up, behind, down and forward again.
					return MathHelper.Lerp(0f, -MathHelper.TwoPi, EaseOut(t));

				case Move.Finisher:
					if (local <= FinisherWindup)
					{
						return MathHelper.Lerp(0f, -MathHelper.PiOver2 - 0.9f, EaseOut(local / FinisherWindup));
					}

					return MathHelper.Lerp(-MathHelper.PiOver2 - 0.9f, 1.3f, EaseOut((local - FinisherWindup) / (length - FinisherWindup)));

				default:
					return 0f;
			}
		}

		private float AngleAt(float time)
		{
			int stage = StageAt(time, out float local, out _);
			MoveInfo info = Moves[stage];

			if (info.Move == Move.Thrust)
			{
				return AimAngle;
			}

			float angle = FacingRightAngle(info.Move, local, info.Length);
			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			int stage = StageAt(Timer, out float local, out _);
			MoveInfo info = Moves[stage];

			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;

			if (info.Move == Move.Thrust)
			{
				float extension = MathF.Sin(MathHelper.Clamp(local / info.Length, 0f, 1f) * MathHelper.Pi) * 22f;
				Handle += BladeAngle.ToRotationVector2() * (extension - 6f);
			}

			if (local == 1f)
			{
				// Each move can hit the same enemies again with the blade.
				Projectile.ResetLocalNPCHitImmunity();
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = info.Move == Move.Finisher ? -0.4f : 0.1f * stage }, Owner.Center);
			}

			if (local == info.SlashTick)
			{
				LaunchSlash(info);
			}
		}

		private void LaunchSlash(MoveInfo info)
		{
			SoundEngine.PlaySound(SoundID.Item60 with { Pitch = 0.4f, Volume = 0.35f * info.SlashSize }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 direction = AimAngle.ToRotationVector2();

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition + direction * 16f, direction * info.SlashSpeed,
				ModContent.ProjectileType<HeroSlash>(), (int)(Projectile.damage * info.SlashDamage), Projectile.knockBack,
				Projectile.owner, info.SlashSize, info.SlashTilt * AimDirection);
		}

		// The blade only hurts while it moves, not in the pauses between moves.
		public override bool? CanDamage()
		{
			int stage = StageAt(Timer, out float local, out _);
			return local < Moves[stage].Length ? null : false;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			return BladeHits(targetHitbox, BladeAngle) || BladeHits(targetHitbox, AngleAt(Timer - 0.5f));
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			int stage = StageAt(Timer, out _, out int start);

			if (Moves[stage].Move != Move.Thrust)
			{
				DrawSwingTrail(sprite, color, AngleAt, start);
			}
		}
	}
}
