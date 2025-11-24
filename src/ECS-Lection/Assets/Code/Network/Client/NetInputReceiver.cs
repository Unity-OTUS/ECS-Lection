using Code.Network.Server.Input;
using Fusion;
using UnityEngine;

namespace Code.Network.Client
{
  public class NetInputReceiver : NetworkBehaviour
  {
    public Vector3 Direction;

    public override void FixedUpdateNetwork()
    {
      if(!GetInput(out NetworkInputData inputData)) return;
      
      Vector2 moveInput = inputData.MoveInput;
      Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
      
      Direction = moveDirection;
    }
  }
}