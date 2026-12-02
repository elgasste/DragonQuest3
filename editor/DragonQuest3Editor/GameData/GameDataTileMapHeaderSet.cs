using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileMapHeaderSet
   {
      public uint TileMapCount;
      public GameDataTileMapHeader[] TileMapHeaders;
   }
}
