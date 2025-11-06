using Code.Gameplay.Features.Units.Select.Behaviours;
using UnityEngine;

namespace Code.Gameplay.Features.Units.Behaviours
{
    public class SelectableUnit : MonoBehaviour
    {
        [SerializeField] UnitSelectedVisual selectionIndicator; // кружок/рамка под юнитом

        public void SetSelected(bool state)
        {
            if (selectionIndicator != null)
                selectionIndicator.UpdateVisual(state);
        }
    }
}
