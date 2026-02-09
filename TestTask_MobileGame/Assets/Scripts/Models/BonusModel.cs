using System;
using Core.SaveLoad;
using Messages;
using Models.Bonuses;
using Models.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace Models
{
    public sealed class BonusModel : IBonusModel
    {
        private const string LastSessionPrefix = "LastSessionBonus_";

        private readonly ISaveLoadDataHandler _save;
        private readonly IBuildingModel _buildingModel;
        private readonly IMessageBroker _broker;

        private readonly ReactiveDictionary<BonusType, int> _runBonuses = new();
        private readonly ReactiveDictionary<BonusType, int> _lastSessionBonuses = new();

        public IReadOnlyReactiveDictionary<BonusType, int> RunBonuses => _runBonuses;
        public IReadOnlyReactiveDictionary<BonusType, int> LastSessionBonuses => _lastSessionBonuses;

        private readonly GameObject _coinPrefab;
        private readonly GameObject _gemPrefab;
        private readonly DiContainer _container;

        private GameObject _spawnedBonus;
        private IDisposable _bonusCollectedSub;
        private IDisposable _spawnBonusSub;

        public BonusModel(
            ISaveLoadDataHandler save,
            IBuildingModel buildingModel,
            IMessageBroker broker,
            DiContainer container,
            [Inject(Id = "BonusCoin")] GameObject coinPrefab,
            [Inject(Id = "BonusGem")] GameObject gemPrefab)
        {
            _save = save;
            _buildingModel = buildingModel;
            _broker = broker;
            _container = container;
            _coinPrefab = coinPrefab;
            _gemPrefab = gemPrefab;
        }

        public void Initialize()
        {
            // загрузить бонусы прошлого сеанса дл€ главного меню
            LoadLastSession();
            
            // подписки на событи€
            _bonusCollectedSub = _broker.Receive<BonusCollectedMessage>().Subscribe(OnBonusCollected);
            _spawnBonusSub = _broker.Receive<SpawnBonusMessage>().Subscribe(_ => SpawnBonus());
            Application.quitting += OnAppQuit;
            // на старте забега
            ResetRun();
        }

        private void OnAppQuit() => SaveLastSessionFromRun();

        public void ResetRun()
        {
            _runBonuses.Clear();
            EnsureKey(BonusType.Coin, _runBonuses);
            EnsureKey(BonusType.Gem, _runBonuses);
            ClearSpawnedBonus();
        }

        public void SpawnBonus()
        {
            ClearSpawnedBonus();

            if (!_buildingModel.TryGetBonusSpawnPosition(out var pos))
                return;

            // минимум 2 вида бонусов: Coin и Gem
            var type = UnityEngine.Random.value < 0.5f ? BonusType.Coin : BonusType.Gem;
            var prefab = type == BonusType.Coin ? _coinPrefab : _gemPrefab;

            _spawnedBonus = _container.InstantiatePrefab(prefab);
            _spawnedBonus.transform.position = pos;
            _spawnedBonus.SetActive(true);
        }

        public void ClearSpawnedBonus()
        {
            if (_spawnedBonus == null)
                return;

            UnityEngine.Object.Destroy(_spawnedBonus);
            _spawnedBonus = null;
        }

        public void DropRunBonuses()
        {
            // Уесли упал после сбора Ч бонус пропадаетФ
            _runBonuses.Clear();
            EnsureKey(BonusType.Coin, _runBonuses);
            EnsureKey(BonusType.Gem, _runBonuses);
            ClearSpawnedBonus();
        }

        private void OnBonusCollected(BonusCollectedMessage msg)
        {
            EnsureKey(msg.Type, _runBonuses);
            _runBonuses[msg.Type]++;
        }

        private void LoadLastSession()
        {
            _lastSessionBonuses.Clear();
            foreach (BonusType t in Enum.GetValues(typeof(BonusType)))
            {
                var key = LastSessionPrefix + t;
                var value = _save.TryLoadInt(key, out var v) ? v : 0;
                _lastSessionBonuses[t] = value;
            }
        }

        private void SaveLastSessionFromRun()
        {
            _lastSessionBonuses.Clear();

            foreach (BonusType t in Enum.GetValues(typeof(BonusType)))
            {
                var count = _runBonuses.TryGetValue(t, out var v) ? v : 0;
                _lastSessionBonuses[t] = count;
                _save.SaveInt(LastSessionPrefix + t, count);
            }
        }

        private static void EnsureKey(BonusType t, ReactiveDictionary<BonusType, int> dict)
        {
            if (!dict.ContainsKey(t))
                dict[t] = 0;
        }

        public void Dispose()
        {
            Application.quitting -= OnAppQuit;
            // сохранить Убонусы прошлого сеансаФ = то, что было собрано в ѕќ—Ћ≈ƒЌ≈ћ забеге перед выключением
            SaveLastSessionFromRun();

            _bonusCollectedSub?.Dispose();
            _spawnBonusSub?.Dispose();
            ClearSpawnedBonus();
        }
    }
}