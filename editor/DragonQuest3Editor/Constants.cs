namespace DragonQuest3Editor
{
   public static class Constants
   {
      public const string RepoBaseFolder = "..\\..\\..\\..\\..\\";

      public const string GameDataMagicNumber = "DW3D";
      public const string GameDataFileExtension = ".dw3d";
      public const string GameDataFileName = "data" + GameDataFileExtension;
      public const string GameAssetsFolder = RepoBaseFolder + "assets\\";
      public const string GameDataFilePath = GameAssetsFolder + GameDataFileName;

      // TODO: remove this later
      public const string GameDataTestFilePath = GameAssetsFolder + "data_test" + GameDataFileExtension;

      public const byte GameDataLatestVersionMajor = 0;
      public const byte GameDataLatestVersionMinor = 0;
      public const byte GameDataLatestVersionMaint = 1;

      public const uint TileSize = 16;
      public const uint SpriteFrameSize = 16;
   }
}
