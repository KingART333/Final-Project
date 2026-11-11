using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Statistics
{
    public class StatisticsPresenter : IPresenter
    {
        private readonly IReadOnlyVariable<int> _statistics;
        private readonly IconTextView _view;

        private IDisposable _disposable;

        public StatisticsPresenter(
            IReadOnlyVariable<int> statistics,
            IconTextView view)
        {
            _statistics = statistics;
            _view = view;
        }

        public void Initialize()
        {
            UpdateValue(_statistics.Value);

            _disposable = _statistics.Subscribe(OnStatisticsChanged);
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }

        private void OnStatisticsChanged(int oldValue, int newValue)
        {
            UpdateValue(newValue);
        }

        private void UpdateValue(int value)
        {
            _view.SetText(value.ToString());
        }
    }
}