using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileTextureSet
   {
      public GameDataTileTextureSetHeader Header;
      public uint[] Pixels;
   }
}
