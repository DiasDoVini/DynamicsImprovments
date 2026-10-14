using System.IO;
using AstralFx.Systems;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Solar Eruption's Meteor Hunter: the whip is cast straight up, far past the top of the
	/// screen, and hauls a meteor back down onto the cursor. The longer it is held the bigger the
	/// rock; hold it at full for five seconds more and it comes down heavy enough to break ground.
	/// </summary>
	public class SolarTether : HeldArtProjectile
	{
		private const int ReachTime = 20;
		private const int MinHoldTime = 8;
		private const int ChargeTime = 120;
		private const int OverchargeTime = ChargeTime + 300; // five more seconds at full
		private const int AutoRelease = OverchargeTime + 120;
		private const int PullTime = 26;
		private const float Length = 1900f;
		private const float Scale = 1.3f;

		// How the weapon's sheet is cut up, the same way the game cuts it. The piece with the guard is
		// the grip, held in the hand; the curled one is the head, out at the far end.
		private static readonly Rectangle GripPiece = new(0, 2, 30, 40);
		private static readonly Rectangle JointPiece = new(0, 46, 30, 18);
		private static readonly Rectangle RodPiece = new(0, 68, 30, 18);
		private static readonly Rectangle HeadPiece = new(0, 90, 30, 48);

		private static readonly Color Solar = new(255, 140, 40);
		private static readonly Color SolarCore = new(255, 235, 170);
		private static readonly Color White = new(255, 255, 245);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;
		private bool overcharged;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + PullTime : int.MaxValue;

		public override bool? CanDamage() => false;

		/// <summary>How much of the whip is out, from 0 to 1.</summary>
		private float Extension => MathHelper.Clamp(Timer / ReachTime, 0f, 1f);

		private Vector2 Tip => Handle - Vector2.UnitY * Length * Extension;

		protected override void UpdateBlade()
		{
			// Held overhead: the whip goes up, not at the cursor.
			BladeAngle = -MathHelper.PiOver2;
			Handle = HandPosition;

			if (Timer == 1)
			{
				SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.4f }, Owner.Center);
			}

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / ChargeTime);

			if (Timer == ChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
				Flash(Solar, 220f, 26);
			}

			if (Timer == OverchargeTime)
			{
				overcharged = true;
				Projectile.netUpdate = true;
				SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.4f }, Owner.Center);
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f, Volume = 0.6f }, Owner.Center);
				Flash(White, 420f, 34);
			}

			Burn();

			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				CallMeteor();
			}
		}

		/// <summary>A ring of light off the player, for the moments worth noticing.</summary>
		private void Flash(Color color, float radius, int sparks)
		{
			if (Main.dedServ)
			{
				return;
			}

			DistortionSystem.AddPulse(Owner.Center, radius, 24f, 22, color);

			for (int i = 0; i < sparks; i++)
			{
				Vector2 direction = (MathHelper.TwoPi * i / sparks).ToRotationVector2();
				Dust spark = Dust.NewDustPerfect(Owner.Center + direction * 30f, DustID.SolarFlare, direction * 7f, 0, default, 1.6f);
				spark.noGravity = true;
			}
		}

		/// <summary>The heat running up the whip while it waits, hotter the longer it is held.</summary>
		private void Burn()
		{
			Lighting.AddLight(Handle, Solar.ToVector3() * (0.6f + 0.4f * charge));

			if (Main.dedServ)
			{
				return;
			}

			if (overcharged)
			{
				DistortionSystem.Add(Tip, 260f, 0.5f, DistortionKind.Heat, 0f, White, 0.3f);
			}

			if (!Main.rand.NextBool(overcharged ? 1 : 2))
			{
				return;
			}

			Vector2 along = Vector2.Lerp(Handle, Tip, Main.rand.NextFloat());
			Dust ember = Dust.NewDustPerfect(along, DustID.SolarFlare, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.3f + charge);
			ember.noGravity = true;
		}

		/// <summary>Whatever was out there comes down where the cursor points.</summary>
		private void CallMeteor()
		{
			SoundEngine.PlaySound(SoundID.Item88 with { Pitch = -0.5f - 0.3f * charge }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 target = Main.MouseWorld;
			Vector2 from = new(target.X - 260f, target.Y - 1400f);
			Vector2 velocity = (target - from).SafeNormalize(Vector2.UnitY) * 26f;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity,
				ModContent.ProjectileType<PulledMeteor>(), Projectile.damage, Projectile.knockBack,
				Projectile.owner, charge, overcharged ? 1f : 0f);
		}

		public override void SendExtraAI(BinaryWriter writer)
		{
			base.SendExtraAI(writer);
			writer.Write(releaseTime);
			writer.Write(charge);
			writer.Write(overcharged);
		}

		public override void ReceiveExtraAI(BinaryReader reader)
		{
			base.ReceiveExtraAI(reader);
			releaseTime = reader.ReadInt32();
			charge = reader.ReadSingle();
			overcharged = reader.ReadBoolean();
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			float opacity = Released ? MathHelper.Clamp((Duration - Timer) / (float)PullTime, 0f, 1f) : 1f;

			DrawWhip(opacity);
			ArtTextures.DrawGlow(Tip, (overcharged ? White : Solar) * (0.8f * opacity), 140f + 160f * charge);
			DrawChargeMeter(opacity);

			return false;
		}

		/// <summary>
		/// <summary>
		/// What the player reads to know how far along the hold is: a ring that closes as it fills, a
		/// beating flare once it is full, and a white halo of its own once it overcharges.
		/// </summary>
		private void DrawChargeMeter(float opacity)
		{
			if (Released)
			{
				return;
			}

			Vector2 center = Owner.Center;
			float beat = 0.5f + 0.5f * System.MathF.Sin(Timer * 0.25f);

			// The ring tightens onto the player as the charge fills.
			ArtTextures.DrawRing(center, Solar * (0.5f * opacity), MathHelper.Lerp(190f, 90f, charge));
			ArtTextures.DrawGlow(center, SolarCore * (0.25f + 0.45f * charge) * opacity, 60f + 60f * charge);

			if (charge >= 1f && !overcharged)
			{
				// Full: the ring beats, so it is plain the hold is worth keeping.
				ArtTextures.DrawRing(center, SolarCore * ((0.4f + 0.5f * beat) * opacity), 100f + 30f * beat);
			}

			if (overcharged)
			{
				// Overcharged: white rings running outward, and the whole weapon burning white.
				ArtTextures.DrawRing(center, White * ((0.5f + 0.5f * beat) * opacity), 120f + 120f * beat);
				ArtTextures.DrawRing(center, White * (0.4f * opacity), 260f - 120f * beat);
				ArtTextures.DrawGlow(center, White * (0.5f * opacity), 200f);
			}
		}

		/// The eruption assembled the way the game assembles it: the head at the far end, rods laid end
		/// to end back down to the hand, decorated joints spaced along them, and the base in the hand.
		/// </summary>
		private void DrawWhip(float opacity)
		{
			int type = ProjectileID.SolarWhipSword;
			Main.instance.LoadProjectile(type);
			Texture2D texture = TextureAssets.Projectile[type].Value;

			// White-hot once it is overcharged.
			Color color = overcharged ? White * opacity : Color.White * opacity;
			Vector2 up = -Vector2.UnitY;
			Vector2 screen = Main.screenPosition;

			// Everything stands up the way it does in the sheet, and is stacked upward from the hand.
			const float Upright = 0f;
			float reach = Length * Extension;
			float rodStep = RodPiece.Height * Scale;
			float rodLength = MathHelper.Max(0f, reach - HeadPiece.Height * Scale);

			// The grip, in the hand.
			Main.EntitySpriteDraw(texture, Handle - screen, GripPiece, color, Upright,
				GripPiece.Size() / 2f, Scale, SpriteEffects.None);

			// Rods laid end to end, climbing away from the hand.
			Vector2 at = Handle + up * Scale * 20f;
			Vector2 chainEnd = at;

			for (float covered = 0f; covered + 1f < rodLength; covered += rodStep)
			{
				Main.EntitySpriteDraw(texture, at - screen, RodPiece, color, Upright,
					new Vector2(RodPiece.Width / 2f, RodPiece.Height), Scale, SpriteEffects.None);

				at += up * rodStep;
				chainEnd = at;
			}

			// One joint every few rods, so they stay evenly spread however long the whip gets.
			float jointStep = rodStep * 3f;

			for (float covered = jointStep * 0.5f; covered < rodLength; covered += jointStep)
			{
				Vector2 joint = Handle + up * (Scale * 20f + covered);

				Main.EntitySpriteDraw(texture, joint - screen, JointPiece, color, Upright,
					new Vector2(JointPiece.Width / 2f, JointPiece.Height), Scale, SpriteEffects.None);
			}

			// And the head, out at the end of the chain.
			Main.EntitySpriteDraw(texture, chainEnd - screen, HeadPiece, color, Upright,
				new Vector2(HeadPiece.Width / 2f, HeadPiece.Height), Scale, SpriteEffects.None);
		}
	}
}
