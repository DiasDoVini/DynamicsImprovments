using System;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	public class TripleStabProjectile : HeldArtProjectile
	{
		private const int StabTime = 10;
		private const int Stabs = 3;
		private const float Reach = 24f;
		private const float FinalReach = 38f;
		private const float FinalDamageMultiplier = 1.75f;

		// Small fan so the three stabs don't overlap exactly: above, below, then straight.
		private static readonly float[] AngleOffsets = { -0.14f, 0.14f, 0f };

		public override int Duration => StabTime * Stabs;

		private int Stab => Math.Min((int)(Timer - 1f) / StabTime, Stabs - 1);

		private float StabProgress => ((Timer - 1f) % StabTime + 1f) / StabTime;

		private bool IsFinalStab => Stab == Stabs - 1;

		protected override void UpdateBlade()
		{
			if ((int)(Timer - 1f) % StabTime == 0)
			{
				// Every stab can hit the same enemies again.
				Projectile.ResetLocalNPCHitImmunity();
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = IsFinalStab ? -0.2f : 0.3f }, Owner.Center);
			}

			// Thrust out and pull back, fading in and out like vanilla shortsword stabs.
			float extension = MathF.Sin(StabProgress * MathHelper.Pi) * (IsFinalStab ? FinalReach : Reach);
			Projectile.Opacity = Utils.GetLerpValue(0f, 0.3f, StabProgress, true) * Utils.GetLerpValue(1f, 0.7f, StabProgress, true);

			BladeAngle = AimAngle + AngleOffsets[Stab] * AimDirection;
			Handle = HandPosition + BladeAngle.ToRotationVector2() * (extension - 6f);

			if (IsFinalStab && !Main.dedServ && Main.rand.NextBool(2))
			{
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
				Dust dust = Dust.NewDustPerfect(tip, DustID.SilverCoin, BladeAngle.ToRotationVector2() * 2f, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			base.ModifyHitNPC(target, ref modifiers);

			if (IsFinalStab)
			{
				modifiers.SourceDamage *= FinalDamageMultiplier;
			}
		}
	}
}
