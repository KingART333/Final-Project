using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.PlayerAbilities;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class RestState : State, IUpdatableState
    {
        private readonly IInputService _inputService;
        private readonly PlayerAbilitiesService _playerAbilitiesService;

        public RestState(IInputService inputService, PlayerAbilitiesService playerAbilitiesService)
        {
            _inputService = inputService;
            _playerAbilitiesService = playerAbilitiesService;
        }

        public void Update(float deltaTime)
        {
            if (_inputService.IsClickDown)
            {
                _playerAbilitiesService.TryPlaceMine(_inputService.ClickWorldPosition);
            }
        }
    }
}
