using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.SpawnFeatures
{
    public class SpawnProcessTimerSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<float> _currnetTime;

        private ReactiveVariable<bool> _inSpawnProcess;

        public void OnInit(Entity entity)
        {
            _initialTime = entity.SpawnInitialTime;
            _currnetTime = entity.SpawnCurrntTime;
            _inSpawnProcess = entity.InSpawnProcess;

            _currnetTime.Value = 0;
            _inSpawnProcess.Value = true;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inSpawnProcess.Value == false)
                return;

            _currnetTime.Value += deltaTime;

            if (_currnetTime.Value >= _initialTime.Value)
                _inSpawnProcess.Value = false;
        }
    }
}
