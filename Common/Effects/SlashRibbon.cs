using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// The cuts the arts draw. A ribbon is a path with a width that swells in the middle and tapers
	/// to nothing at both ends, laid down three times over: a wide haze, the body of the cut, and a
	/// thin core burning down the middle of it.
	/// <para/>
	/// Everything here takes world positions, like the rest of the drawing in the mod.
	/// </summary>
	public static class SlashRibbon
	{
		private const int Segments = 20;

		/// <summary>The arc of a swing, centred on the shoulder it turns around.</summary>
		public static void DrawCrescent(Vector2 center, float radius, float facing, float span, float thickness,
			ArtPalette palette, float opacity = 1f)
		{
			if (opacity <= 0f || radius <= 0f || thickness <= 0f)
			{
				return;
			}

			Vector2 Path(float t) => center + (facing + (t - 0.5f) * span).ToRotationVector2() * radius;

			Ribbon(Path, thickness, palette, opacity);
		}

		/// <summary>A straight cut through a point, sharp at both ends.</summary>
		public static void DrawCut(Vector2 center, float rotation, float length, float thickness,
			ArtPalette palette, float opacity = 1f)
		{
			if (opacity <= 0f || length <= 0f || thickness <= 0f)
			{
				return;
			}

			Vector2 along = rotation.ToRotationVector2();
			Vector2 start = center - along * (length * 0.5f);

			Vector2 Path(float t) => start + along * (length * t);

			Ribbon(Path, thickness, palette, opacity);
		}

		/// <summary>A ribbon laid along a path the caller gives, such as the places something has been.</summary>
		public static void DrawPath(Func<float, Vector2> path, float thickness, ArtPalette palette, float opacity = 1f)
		{
			if (opacity > 0f && thickness > 0f)
			{
				Ribbon(path, thickness, palette, opacity);
			}
		}

		private static void Ribbon(Func<float, Vector2> path, float thickness, ArtPalette palette, float opacity)
		{
			// The haze is kept close to the cut, or a thin blade reads as a fat one.
			Pass(path, thickness * 1.9f, ArtTextures.Additive(palette.Cool) * (0.32f * opacity));
			Pass(path, thickness, ArtTextures.Additive(palette.Hot) * (0.75f * opacity));
			Pass(path, thickness * 0.3f, ArtTextures.Additive(palette.Core) * (0.95f * opacity));
		}

		private static void Pass(Func<float, Vector2> path, float thickness, Color color)
		{
			Vector2 previous = path(0f);

			for (int i = 1; i <= Segments; i++)
			{
				float t = i / (float)Segments;
				Vector2 point = path(t);

				// Widest halfway along, nothing at either tip.
				float taper = MathF.Sin(MathHelper.Pi * (t - 0.5f / Segments));

				Segment(previous, point, thickness * taper * taper, color);
				previous = point;
			}
		}

		private static void Segment(Vector2 from, Vector2 to, float thickness, Color color)
		{
			Vector2 span = to - from;
			float length = span.Length();

			if (length < 0.5f || thickness < 0.5f)
			{
				return;
			}

			// Stretched a little long, so no seam shows where two segments meet.
			Vector2 origin = new(0f, ArtTextures.BandPieceWidth * 0.5f);
			Vector2 scale = new(length * 1.15f / ArtTextures.BandPieceLength, thickness / ArtTextures.BandPieceWidth);

			Main.EntitySpriteDraw(ArtTextures.Band, from - Main.screenPosition, null, color,
				span.ToRotation(), origin, scale, SpriteEffects.None);
		}
	}
}
