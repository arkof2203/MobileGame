using System;
using System.Threading;
using Core.Utils;
using Cysharp.Threading.Tasks;
using Models.Interfaces;
using UniRx;

namespace Models
{
    public sealed class TimeModel : ITimeModel
    {
        private readonly ReactiveProperty<int> _gameTime = new();
        public IObservable<int> GameTime => _gameTime;

        private CancellationTokenSource _cts;

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            CountTime(_cts.Token).Forget();
        }

        private async UniTask CountTime(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await UniTask.Delay(NumericConstants.One * 1000, cancellationToken: token);

                if (token.IsCancellationRequested)
                    break;

                _gameTime.Value++;
            }
        }

        public void Dispose()
        {
            if (_cts == null)
                return;

            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}