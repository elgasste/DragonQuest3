using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   public class GameDataRoot
   {
      public GameDataRoot()
      {
      }

      public void LoadFromFile( string filePath )
      {
         if ( !File.Exists( filePath ) )
         {
            throw new FileNotFoundException( $"Game data file not found: {filePath}" );
         }

         byte[] fileBytes;

         try
         {
            fileBytes = File.ReadAllBytes( filePath );
         }
         catch (Exception ex)
         {
            throw new IOException( $"Error reading game data file: {ex.Message}", ex );
         }

         ReadFileHeader( fileBytes );
      }

      private void ReadFileHeader( byte[] fileBytes )
      {
         if ( fileBytes.Length < Unsafe.SizeOf<GameDataHeader>())
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid header" );
         }

         GameDataHeader header = MemoryMarshal.Read<GameDataHeader>( fileBytes );

         if ( header.MagicNumber0 != Constants.GameDataMagicNumber[0] ||
              header.MagicNumber1 != Constants.GameDataMagicNumber[1] ||
              header.MagicNumber2 != Constants.GameDataMagicNumber[2] ||
              header.MagicNumber3 != Constants.GameDataMagicNumber[3] )
         {
            throw new InvalidDataException( "Game data file header contains invalid magic number" );
         }

         // TODO: later on we might want to implement version migration, but for now we'll just look for an exact match
         if ( header.Version.Major != Constants.GameDataLatestVersionMajor ||
              header.Version.Minor != Constants.GameDataLatestVersionMinor ||
              header.Version.Maint != Constants.GameDataLatestVersionMaint )
         {
            throw new InvalidDataException( $"Game data file version {header.Version.Major}.{header.Version.Minor}.{header.Version.Maint} is not supported. Expected version {Constants.GameDataLatestVersionMajor}.{Constants.GameDataLatestVersionMinor}.{Constants.GameDataLatestVersionMaint}." );
         }

         if ( header.FileOffsets.TileTextureSet < 0 || header.FileOffsets.TileTextureSet >= fileBytes.Length ||
              header.FileOffsets.ActiveSpriteTextureSet < 0 || header.FileOffsets.ActiveSpriteTextureSet >= fileBytes.Length ||
              header.FileOffsets.TileMaps < 0 || header.FileOffsets.TileMaps >= fileBytes.Length )
         {
            throw new InvalidDataException( "Game data file header contains chunk offsets that are out of bounds" );
         }
      }

      //private void ReadMapDataChunk( byte[] fileBytes, int offset )
      //{
      //   // TODO
      //}
   }
}