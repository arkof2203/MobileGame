using Messages;
using Models.Bonuses;
using UniRx;
using UnityEngine;
using Zenject;

namespace Views
{
    public sealed class BonusPickup : MonoBehaviour
    {
        [SerializeField] private BonusType _type;
        [Inject] private IMessageBroker _broker;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // настрой под свой тег/слой игрока
            if (!other.CompareTag("Player"))
                return;

            _broker.Publish(new BonusCollectedMessage { Type = _type });
            gameObject.SetActive(false);
        }
    }
}