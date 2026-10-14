using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// Soft shapes generated in code for light effects. White with premultiplied alpha, so they take
	/// their colour from the draw tint; draw with a zero-alpha colour to add light onto the scene.
	/// </summary>
	public class ArtTextures : ModSystem
	{
		private const int GlowSize = 128;
		private const int BladeLength = 256;
		private const int BladeWidth = 64;
		private const int CrescentSize = 128;
		private const int BandLength = 64;
		private const int BandWidth = 32;

		private static Texture2D glow;
		private static Texture2D blade;
		private static Texture2D crescent;
		private static Texture2D ring;
		private static Texture2D band;

		/// <summary>A strip of even brightness along its length, soft across it: one piece of a ribbon.</summary>
		public static Texture2D Band => band ??= BuildBand();

		public static int BandPieceLength => BandLength;

		public static int BandPieceWidth => BandWidth;

		/// <summary>A soft radial falloff.</summary>
		public static Texture2D Glow => glow ??= BuildGlow();

		/// <summary>
		/// A blade of light: lit through the middle and fading toward both long edges, narrow at its
		/// start and tapering to a point at its end. Its length runs along x.
		/// </summary>
		public static Texture2D Blade => blade ??= BuildBlade();

		/// <summary>A crescent bulging toward +x, thick in the middle and pointed at both horns.</summary>
		public static Texture2D Crescent => crescent ??= BuildCrescent();

		/// <summary>A thin soft ring hugging the outer edge, for shockwaves.</summary>
		public static Texture2D Ring => ring ??= BuildRing();

		public static Color Additive(Color color) => color with { A = 0 };

		/// <summary>
		/// One frame out of a vanilla projectile's sheet, loading the sheet first. Drawing such a
		/// sprite without its frame draws the whole strip at once, which is a column of copies.
		/// </summary>
		public static Rectangle FrameOf(int projectileType, out Texture2D texture, int frame = 0)
		{
			Main.instance.LoadProjectile(projectileType);

			texture = TextureAssets.Projectile[projectileType].Value;

			int frames = Math.Max(1, Main.projFrames[projectileType]);
			int height = texture.Height / frames;

			return new Rectangle(0, height * Math.Clamp(frame, 0, frames - 1), texture.Width, height);
		}

		/// <summary>The chain a weapon of the given projectile type hangs its head from.</summary>
		public static Texture2D ChainFor(int projectileType)
		{
			return projectileType switch
			{
				ProjectileID.Flairon => TextureAssets.Chain37.Value,
				_ => TextureAssets.Chain.Value,
			};
		}

		/// <summary>Draws a chain texture, link by link, between two points.</summary>
		public static void DrawChain(Vector2 from, Vector2 to, Color color, float scale = 1f, Texture2D texture = null)
		{
			Texture2D chain = texture ?? TextureAssets.Chain.Value;
			Vector2 span = to - from;
			float length = span.Length();
			float spacing = chain.Height * scale;

			if (length < 1f || spacing < 1f)
			{
				return;
			}

			float angle = span.ToRotation() - MathHelper.PiOver2;
			Vector2 origin = new(chain.Width * 0.5f, chain.Height * 0.5f);
			int links = (int)(length / spacing);

			for (int i = 0; i <= links; i++)
			{
				Vector2 at = from + span * (i / (float)MathHelper.Max(links, 1));
				Main.EntitySpriteDraw(chain, at - Main.screenPosition, null, color, angle, origin, scale, SpriteEffects.None);
			}
		}

		/// <summary>Draws a glow of the given diameter, in world coordinates.</summary>
		public static void DrawGlow(Vector2 center, Color color, float diameter)
		{
			Main.EntitySpriteDraw(Glow, center - Main.screenPosition, null, Additive(color), 0f,
				new Vector2(GlowSize / 2f), diameter / GlowSize, SpriteEffects.None);
		}

		/// <summary>Draws a ring of the given diameter, in world coordinates.</summary>
		public static void DrawRing(Vector2 center, Color color, float diameter)
		{
			Main.EntitySpriteDraw(Ring, center - Main.screenPosition, null, Additive(color), 0f,
				new Vector2(GlowSize / 2f), diameter / GlowSize, SpriteEffects.None);
		}

		/// <summary>Draws a pointed blade of light from <paramref name="start"/> along <paramref name="angle"/>, in world coordinates.</summary>
		public static void DrawBlade(Vector2 start, float angle, float length, float width, Color color)
		{
			Main.EntitySpriteDraw(Blade, start - Main.screenPosition, null, Additive(color), angle,
				new Vector2(0f, BladeWidth / 2f), new Vector2(length / BladeLength, width / BladeWidth), SpriteEffects.None);
		}

		/// <summary>
		/// Draws a crescent centred on <paramref name="center"/> whose bulge faces <paramref name="angle"/>.
		/// <paramref name="depth"/> runs along the angle, <paramref name="span"/> from horn to horn.
		/// </summary>
		public static void DrawCrescent(Vector2 center, float angle, float depth, float span, Color color)
		{
			Main.EntitySpriteDraw(Crescent, center - Main.screenPosition, null, Additive(color), angle,
				new Vector2(CrescentSize / 2f), new Vector2(depth / CrescentSize, span / CrescentSize), SpriteEffects.None);
		}

		private static Texture2D BuildGlow()
		{
			Color[] pixels = new Color[GlowSize * GlowSize];
			float half = GlowSize / 2f;

			for (int y = 0; y < GlowSize; y++)
			{
				for (int x = 0; x < GlowSize; x++)
				{
					float r = new Vector2(x + 0.5f - half, y + 0.5f - half).Length() / half;
					pixels[y * GlowSize + x] = Color.White * (float)Math.Pow(Math.Max(0f, 1f - r), 2.2f);
				}
			}

			return Create(GlowSize, GlowSize, pixels);
		}

		private static Texture2D BuildRing()
		{
			Color[] pixels = new Color[GlowSize * GlowSize];
			float half = GlowSize / 2f;

			for (int y = 0; y < GlowSize; y++)
			{
				for (int x = 0; x < GlowSize; x++)
				{
					float r = new Vector2(x + 0.5f - half, y + 0.5f - half).Length() / half;
					float band = (r - 0.88f) / 0.07f;
					pixels[y * GlowSize + x] = Color.White * (r > 1f ? 0f : (float)Math.Exp(-band * band));
				}
			}

			return Create(GlowSize, GlowSize, pixels);
		}

		private static Texture2D BuildBand()
		{
			Color[] pixels = new Color[BandLength * BandWidth];
			float half = BandWidth / 2f;

			for (int y = 0; y < BandWidth; y++)
			{
				// Even the whole way along, so segments of a ribbon join without seams.
				float v = Math.Abs(y + 0.5f - half) / half;
				float alpha = 1f - MathHelper.SmoothStep(0f, 1f, v);

				for (int x = 0; x < BandLength; x++)
				{
					pixels[y * BandLength + x] = Color.White * alpha;
				}
			}

			return Create(BandLength, BandWidth, pixels);
		}

		private static Texture2D BuildBlade()
		{
			Color[] pixels = new Color[BladeLength * BladeWidth];
			float half = BladeWidth / 2f;

			for (int x = 0; x < BladeLength; x++)
			{
				// Half width along the blade: grows in over the first 8%, holds, then narrows to a point over the last 30%.
				float u = (x + 0.5f) / BladeLength;
				float profile = u < 0.08f ? u / 0.08f : u > 0.7f ? (float)Math.Pow((1f - u) / 0.3f, 0.75f) : 1f;

				for (int y = 0; y < BladeWidth; y++)
				{
					float v = Math.Abs(y + 0.5f - half) / half;
					float alpha = profile <= 0f ? 0f : 1f - MathHelper.SmoothStep(0f, 1f, v / profile);
					pixels[y * BladeLength + x] = Color.White * alpha;
				}
			}

			return Create(BladeLength, BladeWidth, pixels);
		}

		private static Texture2D BuildCrescent()
		{
			Color[] pixels = new Color[CrescentSize * CrescentSize];
			float half = CrescentSize / 2f;

			// A disc with a second disc of the same size, shifted back, cut out of it. Coordinates run
			// from -1 to 1; the horns meet at x = -0.55, just inside the texture.
			Vector2 outer = new(-0.35f, 0f);
			Vector2 inner = new(-0.75f, 0f);
			const float Softness = 0.06f;

			for (int y = 0; y < CrescentSize; y++)
			{
				for (int x = 0; x < CrescentSize; x++)
				{
					Vector2 p = new((x + 0.5f - half) / half, (y + 0.5f - half) / half);
					float insideOuter = 1f - Vector2.Distance(p, outer);
					float outsideInner = Vector2.Distance(p, inner) - 1f;
					float edge = MathHelper.Clamp(Math.Min(insideOuter, outsideInner) / Softness, 0f, 1f);

					// Brightest along the leading edge, dimmer toward the hollow.
					float lead = MathHelper.Clamp(outsideInner / (outsideInner + insideOuter + 0.0001f), 0f, 1f);
					pixels[y * CrescentSize + x] = Color.White * (edge * (0.45f + 0.55f * lead));
				}
			}

			return Create(CrescentSize, CrescentSize, pixels);
		}

		private static Texture2D Create(int width, int height, Color[] pixels)
		{
			Texture2D texture = new(Main.graphics.GraphicsDevice, width, height);
			texture.SetData(pixels);
			return texture;
		}

		public override void Unload()
		{
			Texture2D[] textures = { glow, blade, crescent, ring };
			glow = blade = crescent = ring = null;

			// Textures must be released on the thread that owns the graphics device.
			Main.QueueMainThreadAction(() =>
			{
				foreach (Texture2D texture in textures)
				{
					texture?.Dispose();
				}
			});
		}
	}
}
