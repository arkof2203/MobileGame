using Models.Bonuses;
using Models.Interfaces;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

namespace Presenters.UI
{
    public sealed class BonusHudPresenter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _gemsText;

        private CompositeDisposable _cd;

        [Inject]
        private void Inject(IBonusModel bonusModel)
        {
            _cd = new CompositeDisposable();

            void Redraw()
            {
                var coins = bonusModel.RunBonuses.TryGetValue(BonusType.Coin, out var c) ? c : 0;
                var gems = bonusModel.RunBonuses.TryGetValue(BonusType.Gem, out var g) ? g : 0;

                _coinsText.text = $"Coins: {coins}";
                _gemsText.text = $"Gems: {gems}";
            }

            // начальная отрисовка
            Redraw();

            // обновления при изменениях словаря
            bonusModel.RunBonuses.ObserveAdd().Subscribe(_ => Redraw()).AddTo(_cd);
            bonusModel.RunBonuses.ObserveReplace().Subscribe(_ => Redraw()).AddTo(_cd);
            bonusModel.RunBonuses.ObserveReset().Subscribe(_ => Redraw()).AddTo(_cd);
        }

        private void OnDestroy() => _cd?.Dispose();
    }
}