using AstralFx.Graphics;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// True Excalibur's X-Calibur Excelsius. The sword is raised straight overhead and rainbow beams
	/// rise from its base, turning in a cone that closes into a single shaft of light — the Last
	/// Prism's gathering, stood on end. When they meet, the blade comes down, far larger than
	/// Excalibur's and lit by the cosmic sky, shedding sparks of light behind it.
	/// </summary>
	public class ExcaliburExcelsius : ExcaliburSlash
	{
		private const float Size = 1.8f;
		private const int Prisms = 7;
		private const int Charge = 75;
		private const float ConeAngle = 0.75f;
		private const float SpinSpeed = 0.22f;

		protected override float SizeMultiplier => Size;

		protected override int ChargeTime => Charge;

		/// <summary>The moment the beams become one, the swing starts on its own.</summary>
		protected override bool ReleaseWhenCharged => true;

		/// <summary>Held straight up while it gathers, so the cone stands over the player.</summary>
		protected override float ChargeAngle => -MathHelper.PiOver2;

		// Excalibur's gold, half turned to nebula violet, with starlight at the core.
		protected override Color OuterColor => Color.Lerp(Gold, CosmicPalette.Violet, 0.5f);

		protected override Color InnerColor => Color.Lerp(Core, CosmicPalette.Star, 0.6f);

		/// <summary>One colour of the rainbow per prism beam.</summary>
		private static Color PrismColor(int index, float opacity)
		{
			return Main.hslToRgb(index / (float)Prisms, 1f, 0.65f) * opacity;
		}

		protected override void DrawChargeEffect()
		{
			float gathered = ChargeAmount;

			// The cone closes as the charge fills: wide and turning at first, one beam at the end.
			float spread = ConeAngle * (1f - gathered);
			float spin = Timer * SpinSpeed;
			float length = 260f + 520f * gathered;
			float width = 16f + 10f * gathered;
			Vector2 from = Handle;

			for (int i = 0; i < Prisms; i++)
			{
				float offset = MathHelper.Lerp(-spread, spread, i / (float)(Prisms - 1));
				float angle = -MathHelper.PiOver2 + offset * System.MathF.Cos(spin + i * 0.4f);

				ArtTextures.DrawBlade(from, angle, length, width, PrismColor(i, 0.55f * (0.4f + 0.6f * gathered)));
			}

			// Where they meet, and the light pooling at the sword's base.
			ArtTextures.DrawBlade(from, -MathHelper.PiOver2, length * (0.4f + 0.6f * gathered), width * 0.5f * (1f + gathered), InnerColor * gathered);
			ArtTextures.DrawGlow(from, InnerColor * (0.4f + 0.5f * gathered), 60f + 90f * gathered);
		}

		/// <summary>The sweep sheds small rainbow sparks instead of gold ones.</summary>
		protected override void SpawnBeamDust(Vector2 position)
		{
			Dust spark = Dust.NewDustPerfect(position, DustID.RainbowMk2, Main.rand.NextVector2Circular(2f, 2f),
				0, PrismColor(Main.rand.Next(Prisms), 1f), 1.1f);
			spark.noGravity = true;
		}
	}
}
