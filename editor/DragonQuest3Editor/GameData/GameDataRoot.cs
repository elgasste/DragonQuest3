using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataRoot
   {
      public GameDataHeader Header;
      public GameDataTileTextureSetHeader TileTextureSetHeader;
   }
}
