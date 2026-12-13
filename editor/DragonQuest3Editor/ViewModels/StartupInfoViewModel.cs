using DragonQuest3Editor.GameDataFileOps;

namespace DragonQuest3Editor.ViewModels
{
   public class StartupInfoViewModel : ViewModelBase
   {
      private uint _playerCount;
      public uint PlayerCount
      {
         get => _playerCount;
         set
         {
            var clampedValue = Math.Clamp( value, 1, Constants.MaxPlayers );
            SetProperty( ref _playerCount, clampedValue );
         }
      }

      private int _playerSpriteSizeX;
      public int PlayerSpriteSizeX
      {
         get => _playerSpriteSizeX;
         set
         {
            var clampedValue = Math.Clamp( value, 1, (int)Constants.SpriteFrameSize );
            SetProperty( ref _playerSpriteSizeX, clampedValue );
         }
      }

      private int _playerSpriteSizeY;
      public int PlayerSpriteSizeY
      {
         get => _playerSpriteSizeY;
         set
         {
            var clampedValue = Math.Clamp( value, 1, (int)Constants.SpriteFrameSize );
            SetProperty( ref _playerSpriteSizeY, clampedValue );
         }
      }

      private int _playerSpriteOffsetX;
      public int PlayerSpriteOffsetX
      {
         get => _playerSpriteOffsetX;
         set => SetProperty( ref _playerSpriteOffsetX, value );
      }

      private int _playerSpriteOffsetY;
      public int PlayerSpriteOffsetY
      {
         get => _playerSpriteOffsetY;
         set => SetProperty( ref _playerSpriteOffsetY, value );
      }

      private uint _startTileMapId;
      public uint StartTileMapId
      {
         get => _startTileMapId;
         set => SetProperty( ref _startTileMapId, value );
      }

      private uint _startTileMapTileIndex;
      public uint StartTileMapTileIndex
      {
         get => _startTileMapTileIndex;
         set => SetProperty( ref _startTileMapTileIndex, value );
      }

      private int _startPlayerDirection;
      public int StartPlayerDirection
      {
         get => _startPlayerDirection;
         set => SetProperty( ref _startPlayerDirection, value );
      }

      private int _isAM;
      public int IsAM
      {
         get => _isAM;
         set => SetProperty( ref _isAM, value );
      }

      private float _daylightFactor;
      public float DaylightFactor
      {
         get => _daylightFactor;
         set => SetProperty( ref _daylightFactor, value );
      }

      public StartupInfoViewModel( GameDataStartupInfo gameDataStartupInfo )
      {
         PlayerCount = gameDataStartupInfo.PlayerCount;
         PlayerSpriteSizeX = gameDataStartupInfo.PlayerSpriteSizeX;
         PlayerSpriteSizeY = gameDataStartupInfo.PlayerSpriteSizeY;
         PlayerSpriteOffsetX = gameDataStartupInfo.PlayerSpriteOffsetX;
         PlayerSpriteOffsetY = gameDataStartupInfo.PlayerSpriteOffsetY;
         StartTileMapId = gameDataStartupInfo.StartTileMapId;
         StartTileMapTileIndex = gameDataStartupInfo.StartTileMapTileIndex;
         StartPlayerDirection = gameDataStartupInfo.StartPlayerDirection;
         IsAM = gameDataStartupInfo.IsAM;
         DaylightFactor = gameDataStartupInfo.DaylightFactor;
      }

      public GameDataStartupInfo GetGameDataStartupInfo()
      {
         GameDataStartupInfo gameDataStartupInfo = new()
         {
            PlayerCount = PlayerCount,
            PlayerSpriteSizeX = PlayerSpriteSizeX,
            PlayerSpriteSizeY = PlayerSpriteSizeY,
            PlayerSpriteOffsetX = PlayerSpriteOffsetX,
            PlayerSpriteOffsetY = PlayerSpriteOffsetY,
            StartTileMapId = StartTileMapId,
            StartTileMapTileIndex = StartTileMapTileIndex,
            StartPlayerDirection = StartPlayerDirection,
            IsAM = IsAM,
            DaylightFactor = DaylightFactor
         };

         return gameDataStartupInfo;
      }
   }
}
