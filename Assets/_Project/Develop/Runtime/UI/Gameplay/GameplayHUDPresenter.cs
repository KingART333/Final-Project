using System;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using Assets._Project.Develop.Runtime.Configs.Gameplay;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayHUDPresenter : IDisposable
    {
        private readonly DIContainer _container;
        private readonly int _levelNumber;

        private GameplayHUDView _view;
        private StageProviderService _stages;
        private Entity _building;
        private IDisposable _health, _dead, _wave, _result;
        private IDisposable _gold;
        private int _minePrice;
        private bool _finished;

        public GameplayHUDPresenter(DIContainer container, int levelNumber)
        {
            _container = container;
            _levelNumber = levelNumber;
        }

        public void Initialize()
        {
            var prefab = _container.Resolve<ResourcesAssetsLoader>()
                .Load<GameObject>("UI/Gameplay/GameplayHUD");

            _view = Object.Instantiate(prefab).GetComponent<GameplayHUDView>();
            _stages = _container.Resolve<StageProviderService>();
            _building = _container.Resolve<BuildingHolderService>().Building;

            _health = _building.CurrentHealth.Subscribe((_, _) => UpdateHealth());
            _dead = _building.IsDead.Subscribe((_, isDead) => { if (isDead) ShowDefeat(); });
            _wave = _stages.CurrentStageNumber.Subscribe((_, _) => UpdateWave());
            _result = _stages.CurrentStageResult.Subscribe((_, result) =>
            {
                UpdateWave();

                if (result == StageResults.Completed && _stages.HasNextStage() == false)
                    ShowWin();
            });
            _minePrice = _container.Resolve<ConfigsProviderService>().GetConfig<MineConfig>().GoldPrice;
            var gold = _container.Resolve<WalletService>().GetCurrency(CurrencyTypes.Gold);
            _gold = gold.Subscribe((_, value) => UpdateGold(value));
            UpdateGold(gold.Value);

            UpdateHealth();
            UpdateWave();
        }

        private void UpdateHealth()
        {
            float current = Mathf.Max(0, _building.CurrentHealth.Value);
            _view.BuildingHealth.UpdateText(current.ToString("0"));
            _view.BuildingHealth.UpdateSlider(current / _building.MaxHealth.Value);
        }

        private void UpdateGold(int value)
        {
            _view.Gold.text = $"Gold: {value}";
            _view.Gold.color = value >= _minePrice ? Color.white : Color.red;
        }

        private void UpdateWave()
        {
            int number = _stages.CurrentStageNumber.Value;
            bool isFighting = number > 0 && _stages.CurrentStageResult.Value != StageResults.Completed;

            _view.Wave.text = $"Wave {number} / {_stages.StagesCount}";
            _view.Hint.text = isFighting ? "Click, to blow enemies" : "Click, to place mines";
            _view.Hint.text = isFighting? "Click to blow up enemies" : $"Click to place a mine ({_minePrice} gold)";
        }

        private void ShowWin()
        {
            if (_finished) return;
            _finished = true;

            WinPopupView popup = CreatePopup<WinPopupView>("WinPopup");
            int gold = _container.Resolve<LevelConfig>().GoldReward;
            popup.SetTitle($"WIN! +{gold} gold");
            popup.ContinueClicked += GoToMenu;
            popup.Show();
        }

        private void ShowDefeat()
        {
            if (_finished) return;
            _finished = true;

            DefeatPopupView popup = CreatePopup<DefeatPopupView>("DefeatPopup");
            popup.SetTitle("LOSE");
            popup.ContinueClicked += GoToMenu;
            popup.RestartClicked += Restart;
            popup.Show();
        }

        private T CreatePopup<T>(string name) where T : Component
        {
            var prefab = _container.Resolve<ResourcesAssetsLoader>()
                .Load<GameObject>($"UI/Gameplay/ResultsPopup/{name}");

            return Object.Instantiate(prefab, _view.transform).GetComponent<T>();
        }

        private void GoToMenu() => Switch(
            _container.Resolve<SceneSwitcherService>().ProcessSwitchTo(Scenes.MainMenu));

        private void Restart() => Switch(
            _container.Resolve<SceneSwitcherService>()
                .ProcessSwitchTo(Scenes.Gameplay, new GameplayInputArgs(_levelNumber)));

        private void Switch(System.Collections.IEnumerator routine) =>
            _container.Resolve<ICoroutinesPerformer>().StartPerform(routine);

        public void Dispose()
        {
            _health?.Dispose();
            _dead?.Dispose();
            _wave?.Dispose();
            _result?.Dispose();
            _gold?.Dispose();
        }
    }
}