using Fusion;
using UnityEngine;

namespace Code.Network.Server.Input
{
   public struct NetworkInputData : INetworkInput
   {
      public Vector2 MoveInput;
      
      //Fire
      public const byte BUTTON_FIRE      = 1 << 0; // 0000 0001
      public const byte BUTTON_RELOAD    = 1 << 1; // 0000 0010
      public const byte BUTTON_INTERACT  = 1 << 2; // 0000 0100
      public const byte BUTTON_DASH      = 1 << 3; // 0000 1000
      public const byte BUTTON_MELEE     = 1 << 4; // 0001 0000
      public const byte BUTTON_ABILITY   = 1 << 5; // 0010 0000
      public const byte BUTTON_WEAPON1   = 1 << 6; // 0100 0000
      public const byte BUTTON_WEAPON2   = 1 << 7; // 1000 0000

      public byte Buttons;
      public Vector3 AimPoint;

      public bool IsFiring => (Buttons & BUTTON_FIRE) != 0;
   }
}