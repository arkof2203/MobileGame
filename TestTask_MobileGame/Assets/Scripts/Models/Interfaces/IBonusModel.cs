using System;
using UniRx;
using Zenject;
using Models.Bonuses;

namespace Models.Interfaces
{
    public interface IBonusModel : IInitializable, IDisposable
    {
        /// <summary>Бонусы, собранные в текущем забеге (на UI в игре)</summary>
        IReadOnlyReactiveDictionary<BonusType, int> RunBonuses { get; }

        /// <summary>Бонусы прошлого сеанса (показывать в главном меню)</summary>
        IReadOnlyReactiveDictionary<BonusType, int> LastSessionBonuses { get; }

        /// <summary>Сброс текущего забега (при старте игры)</summary>
        void ResetRun();

        /// <summary>Заспавнить бонус в текущем “gap” между платформами</summary>
        void SpawnBonus();

        /// <summary>Удалить текущий бонус со сцены (например, перед новым спавном)</summary>
        void ClearSpawnedBonus();

        /// <summary>Если игрок упал — бонусы забега пропадают</summary>
        void DropRunBonuses();
    }
}