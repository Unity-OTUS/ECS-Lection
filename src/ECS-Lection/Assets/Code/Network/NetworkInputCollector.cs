using Code.Infrastructure.Services.Input;
using Code.Network.Server.Input;
using Fusion;
using UnityEngine;
using Zenject;

namespace Code.Network
{
   public class NetworkInputCollector : MonoBehaviour
   {
      [SerializeField] private NetworkCallbacksReceiverMonoBeh callbacksReceiverMonoBeh;
      [SerializeField] private Camera _camera;
      [SerializeField] private LayerMask _aimMask;
      public Vector2 _moveInput;
      private IInputService _inputService;

      [Inject]
      public void Construct(IInputService inputService)
      {
         _inputService = inputService;
      }

      private void OnEnable()
      {
         callbacksReceiverMonoBeh.OnCollectInput += CollectInput;
      }

      private void OnDisable()
      {
         callbacksReceiverMonoBeh.OnCollectInput -= CollectInput;
      }

      private void CollectInput(NetworkRunner runner, NetworkInput input)
      {
         NetworkInputData inputData = new NetworkInputData();
         
         inputData.MoveInput.x = _inputService.GetHorizontalMoveAxis();
         inputData.MoveInput.y = _inputService.GetVerticalMoveAxis();
         _moveInput = inputData.MoveInput;
         
         if (Input.GetButton("Fire1"))
            inputData.Buttons |= NetworkInputData.BUTTON_FIRE;

         if (TryGetAimPoint(out var aimPoint))
            inputData.AimPoint = aimPoint;
         
         input.Set(inputData);
      }
      
      bool TryGetAimPoint(out Vector3 aimPoint)
      {
         aimPoint = Vector3.zero;

         Vector3 screenPos = Input.mousePosition;
         Ray ray = _camera.ScreenPointToRay(screenPos);

         // Бьем по врагам/стенам/полу
         if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _aimMask, QueryTriggerInteraction.Ignore))
         {
            aimPoint = hit.point; // враг / стена / пол
            return true;
         }

         // Если ни во что не попали – берём дальнюю точку по лучу
         aimPoint = ray.origin + ray.direction * 1000f;
         return true;
      }
   }
}