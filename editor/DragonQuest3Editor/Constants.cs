using DragonQuest3Editor.Enums;

namespace DragonQuest3Editor
{
   public static class Constants
   {
      public const string RepoBaseFolder = "..\\..\\..\\..\\..\\";

      public const string GameDataMagicNumber = "DW3D";
      public const string GameDataFileExtension = ".dw3d";
      public const string GameDataFileName = "dw3" + GameDataFileExtension;
      public const string GameAssetsFolder = RepoBaseFolder + "assets\\";
      public const string GameDataFilePath = GameAssetsFolder + GameDataFileName;

      public const string EditorDataFileName = "editor.json";
      public const string EditorDataFilePath = GameAssetsFolder + EditorDataFileName;

      public const byte GameDataLatestVersionMajor = 0;
      public const byte GameDataLatestVersionMinor = 0;
      public const byte GameDataLatestVersionMaint = 1;

      public const uint TileSize = 16;

      public const uint ActiveSpriteFrameCount = 2;
      public const int ActiveSpriteNameLength = 8;
      public const int TileMapNameLength = 16;

      // Id (4) + Name (TileMapNameLength) + TilesX (4) + TilesY (4) + PortalCount (4) + NpcCount (4) + Flags (4)
      public const int GameDataTileMapInfoSize = 4 + TileMapNameLength + 4 + 4 + 4 + 4 + 4;

      public const uint MaxPlayers = 4;

      public const uint SpriteFrameSize = 16;
      public const int SpriteHitBoxSize = 12;
      public const int SpriteOffsetX = -2;
      public const int SpriteOffsetY = -4;
   }
}
