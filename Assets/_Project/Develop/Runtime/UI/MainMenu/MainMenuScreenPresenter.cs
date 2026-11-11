using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.Statistics;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Wallet;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        public readonly MainMenuScreenView _screen;

        private readonly ProjectPresentersFactory _projectPresentersFactory;

        private readonly StatisticsService _statisticsService;

        private readonly ConfigsProviderService _configsProviderService;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly List<IPresenter> _childPresenters = new();

        public MainMenuScreenPresenter(
            MainMenuScreenView screen,
            ProjectPresentersFactory projectPresentersFactory,
            StatisticsService statisticsService,
            ConfigsProviderService configsProviderService,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _screen = screen;
            _projectPresentersFactory = projectPresentersFactory;
            _statisticsService = statisticsService;
            _configsProviderService = configsProviderService;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public void Initialize()
        {
            _screen.OpenLevelsMenuButtonClicked += OnOpenLevelsMenuButtonClicked;

            CreateWallet();

            CreateStatistics();

            foreach (IPresenter presenter in _childPresenters)
                presenter.Initialize();
        }

        public void Dispose()
        {
            _screen.OpenLevelsMenuButtonClicked -= OnOpenLevelsMenuButtonClicked;

            foreach (IPresenter presenter in _childPresenters)
                presenter.Dispose();

            _childPresenters.Clear();
        }

        private void CreateWallet()
        {
            WalletPresenter walletPresenter = _projectPresentersFactory.CreateWalletPresenter(_screen.WalletView);
            _childPresenters.Add(walletPresenter);
        }

        private void CreateStatistics()
        {
            IPresenter winsPresenter =
                _projectPresentersFactory.CreateStatisticsPresenter(
                    _screen.WinsView,
                    _statisticsService.Wins);

            IPresenter lossesPresenter =
                _projectPresentersFactory.CreateStatisticsPresenter(
                    _screen.LossesView,
                    _statisticsService.Losses);

            _childPresenters.Add(winsPresenter);
            _childPresenters.Add(lossesPresenter);
        }

        private void OnOpenLevelsMenuButtonClicked()
        {
            LevelsListConfig levelsListConfig =
                _configsProviderService.GetConfig<LevelsListConfig>();

            int levelsCount = levelsListConfig.Levels.Count;

            if (levelsCount == 0)
            {
                Debug.LogWarning("LevelsListConfig contains no levels!");
                return;
            }

            int randomLevelNumber = Random.Range(1, levelsCount + 1);

            _coroutinesPerformer.StartPerform(
                _sceneSwitcherService.ProcessSwitchTo(
                    Scenes.Gameplay,
                    new GameplayInputArgs(randomLevelNumber)));
        }
    }
}
