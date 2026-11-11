using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Building
{
    public class BuildingFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly ConfigsProviderService _configsProviderService;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly GameplayInputArgs _inputArgs;

        public BuildingFactory(DIContainer container, GameplayInputArgs inputArgs)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _configsProviderService = container.Resolve<ConfigsProviderService>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();

            _inputArgs = inputArgs;
        }

        public Entity Create(Vector3 position)
        {
            LevelConfig levelConfig = _configsProviderService
                .GetConfig<LevelsListConfig>()
                .GetBy(_inputArgs.LevelNumber);

            Entity entity = _entitiesFactory.CreateBuilding(
                position,
                levelConfig.BuildingHealth);

            entity
                .AddIsBuilding()
                .AddTeam(new ReactiveVariable<Teams>(Teams.Building));

            _entitiesLifeContext.Add(entity);

            return entity;
        }
    }
}