using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Freeze
{
	/// <summary>Makes enemies with <see cref="DeepFreeze"/> stand still as a block of ice.</summary>
	public class FreezeGlobalNPC : GlobalNPC
	{
		private const int BossChillTime = 8 * 60;

		private bool wasFrozen;
		private Rectangle frozenFrame;

		public override bool InstancePerEntity => true;

		/// <summary>True while the enemy is held in place, frozen solid or trapped in a bubble.</summary>
		public static bool IsFrozen(NPC npc) => npc.HasBuff(ModContent.BuffType<DeepFreeze>()) || npc.HasBuff(ModContent.BuffType<Bubbled>());

		private static bool IsIced(NPC npc) => npc.HasBuff(ModContent.BuffType<DeepFreeze>());

		/// <summary>
		/// Freezes the enemy. Worm segments freeze the whole worm through its head. Bosses only get
		/// frostbitten: stopping a boss's AI outright can break its fight.
		/// </summary>
		public static void Freeze(NPC npc, int time)
		{
			if (npc.realLife >= 0 && npc.realLife != npc.whoAmI)
			{
				npc = Main.npc[npc.realLife];
			}

			if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
			{
				npc.AddBuff(BuffID.Frostburn2, BossChillTime);
				return;
			}

			npc.AddBuff(ModContent.BuffType<DeepFreeze>(), time);
		}

		public override bool PreAI(NPC npc)
		{
			bool frozen = IsFrozen(npc);

			if (frozen && !wasFrozen)
			{
				frozenFrame = npc.frame;
			}
			else if (!frozen && wasFrozen && !npc.HasBuff(ModContent.BuffType<Bubbled>()))
			{
				Shatter(npc);
			}

			wasFrozen = frozen;

			if (!frozen)
			{
				return true;
			}

			npc.velocity = Vector2.Zero;

			if (IsIced(npc) && !Main.dedServ && Main.rand.NextBool(6))
			{
				Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Frost, 0f, 0f, 100, default, 0.8f);
				dust.noGravity = true;
				dust.velocity *= 0.2f;
			}

			return false;
		}

		public override void FindFrame(NPC npc, int frameHeight)
		{
			if (IsFrozen(npc))
			{
				npc.frame = frozenFrame;
			}
		}

		public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !IsFrozen(npc);

		public override bool CanHitNPC(NPC npc, NPC target) => !IsFrozen(npc);

		public override void DrawEffects(NPC npc, ref Color drawColor)
		{
			if (IsIced(npc))
			{
				drawColor = Color.Lerp(drawColor, new Color(150, 210, 255), 0.75f);
			}
		}

		private static void Shatter(NPC npc)
		{
			if (Main.dedServ)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item27, npc.Center);

			for (int i = 0; i < 20; i++)
			{
				Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Ice, 0f, 0f, 0, default, 1.1f);
				dust.velocity = Main.rand.NextVector2Circular(4f, 4f);
			}
		}
	}
}
