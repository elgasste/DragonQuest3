using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   public class GameDataLoader
   {
      private static byte[]? _fileBytes;

      public GameDataLoader()
      {
      }

      public static GameDataRoot GetDefaultGameData()
      {
         return new()
         {
            Header = new GameDataHeader
            {
               MagicNumber0 = (byte)Constants.GameDataMagicNumber[0],
               MagicNumber1 = (byte)Constants.GameDataMagicNumber[1],
               MagicNumber2 = (byte)Constants.GameDataMagicNumber[2],
               MagicNumber3 = (byte)Constants.GameDataMagicNumber[3],

               Version = new GameDataVersion
               {
                  Major = Constants.GameDataLatestVersionMajor,
                  Minor = Constants.GameDataLatestVersionMinor,
                  Maint = Constants.GameDataLatestVersionMaint
               },

               FileOffsets = new GameDataFileOffsets
               {
                  TileTextureSet = 0,
                  ActiveSpriteTextureSet = 0,
                  TileMaps = 0
               }
            }
         };
      }

      public GameDataRoot LoadFromFile( string filePath )
      {
         if ( !File.Exists( filePath ) )
         {
            throw new FileNotFoundException( $"Game data file not found: {filePath}" );
         }

         try
         {
            _fileBytes = File.ReadAllBytes( filePath );
         }
         catch ( Exception ex )
         {
            throw new IOException( $"Error reading game data file: {ex.Message}", ex );
         }

         if ( !_fileBytes?.Any() ?? true )
         {
            throw new InvalidDataException( $"Game data file is empty: {filePath}" );
         }

         GameDataRoot data = new()
         {
            Header = ReadFileHeader()
         };

         return data;
      }

      private GameDataHeader ReadFileHeader()
      {
         if ( _fileBytes!.Length < Unsafe.SizeOf<GameDataHeader>())
         {
            throw new InvalidDataException( "Game data file is too short to contain a valid header" );
         }

         GameDataHeader header = MemoryMarshal.Read<GameDataHeader>( _fileBytes );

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

         if ( header.FileOffsets.TileTextureSet < 0 || header.FileOffsets.TileTextureSet >= _fileBytes!.Length ||
              header.FileOffsets.ActiveSpriteTextureSet < 0 || header.FileOffsets.ActiveSpriteTextureSet >= _fileBytes!.Length ||
              header.FileOffsets.TileMaps < 0 || header.FileOffsets.TileMaps >= _fileBytes!.Length )
         {
            throw new InvalidDataException( "Game data file header contains chunk offsets that are out of bounds" );
         }

         return header;
      }

      //private void ReadMapDataChunk( byte[] fileBytes, int offset )
      //{
      //   // TODO
      //}
   }
}