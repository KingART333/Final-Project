using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.PlayerAbilities;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly StageProviderService _stageProviderService;
        private readonly IInputService _inputService;
        private readonly PlayerAbilitiesService _playerAbilitiesService;

        public StageProcessState(
            StageProviderService stageProviderService,
            IInputService inputService,
            PlayerAbilitiesService playerAbilitiesService)
        {
            _stageProviderService = stageProviderService;
            _inputService = inputService;
            _playerAbilitiesService = playerAbilitiesService;
        }

        public override void Enter()
        {
            base.Enter();
            _stageProviderService.SwitchToNext();
            _stageProviderService.StartCurrent();
        }

        public void Update(float deltaTime)
        {
            _stageProviderService.UpdateCurrent(deltaTime);

            if (_inputService.IsClickDown)
                _playerAbilitiesService.Explode(_inputService.ClickWorldPosition);
        }

        public override void Exit()
        {
            base.Exit();
            _stageProviderService.CleanupCurrent();
        }
    }
}
