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

      public const byte GameDataLatestVersionMajor = 0;
      public const byte GameDataLatestVersionMinor = 0;
      public const byte GameDataLatestVersionMaint = 1;

      public const uint TileSize = 16;
      public const uint SpriteFrameSize = 16;

      public const int ActiveSpriteNameLength = 8;
      public const int TileMapNameLength = 16;

      public const uint MaxPlayers = 4;

      public const int SpriteHitBoxSize = 12;
      public const int SpriteOffsetX = -2;
      public const int SpriteOffsetY = -4;
   }
}
