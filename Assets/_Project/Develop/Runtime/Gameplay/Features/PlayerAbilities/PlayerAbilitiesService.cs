
using Assets._Project.Develop.Runtime.Configs.Gameplay;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.PlayerAbilities
{
    public class PlayerAbilitiesService
    {
        private readonly ExplosionService _explosionService;
        private readonly EntitiesFactory _entitiesFactory;
        private readonly WalletService _walletService;

        private readonly PlayerExplosionConfig _explosionConfig;
        private readonly MineConfig _mineConfig;
        private readonly HitEffectConfig _hitEffectConfig;

        public PlayerAbilitiesService(DIContainer container)
        {
            _explosionService = container.Resolve<ExplosionService>();
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _walletService = container.Resolve<WalletService>();

            ConfigsProviderService configsProviderService =
                container.Resolve<ConfigsProviderService>();

            _explosionConfig =
                configsProviderService.GetConfig<PlayerExplosionConfig>();

            _mineConfig =
                configsProviderService.GetConfig<MineConfig>();

            _hitEffectConfig =
                configsProviderService.GetConfig<HitEffectConfig>();
        }

        public void Explode(Vector3 position)
        {
            if (_hitEffectConfig.HitPrefab != null)
            {
                GameObject effect = Object.Instantiate(
                    _hitEffectConfig.HitPrefab,
                    position,
                    Quaternion.identity);

                Object.Destroy(effect, 3f);
            }

            int hitCount = _explosionService.Explode(
                position,
                _explosionConfig.Radius,
                _explosionConfig.Damage,
                Teams.Building);

            Debug.Log($"Player explosion at {position}, hit targets: {hitCount}");
        }

        public bool TryPlaceMine(Vector3 position)
        {
            if (_walletService.Enough(
                CurrencyTypes.Gold,
                _mineConfig.GoldPrice) == false)
            {
                Debug.Log("Not enough gold for a mine");
                return false;
            }

            _walletService.Spend(
                CurrencyTypes.Gold,
                _mineConfig.GoldPrice);

            _entitiesFactory.CreateMine(position + Vector3.up * 0.2f, _mineConfig);

            Debug.Log($"Mine placed at {position}");

            return true;
        }
    }
}
