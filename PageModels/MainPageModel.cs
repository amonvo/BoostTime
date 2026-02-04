using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiApp1.PageModels
{
    public partial class MainPageModel : ObservableObject
    {
        const double DefaultHours = 8;
        const double MinHours = 1;
        const double MaxTotalHours = 24;
        const double MaxPerValue = MaxTotalHours - (MinHours * 2);
        const double ChartHeight = 320;
        const double AdjustmentEpsilon = 0.001;
        bool isAdjusting;
        double lastWorkHours = DefaultHours;
        double lastHomeHours = DefaultHours;
        double lastSleepHours = DefaultHours;

        [ObservableProperty]
        private double workHours = DefaultHours;

        [ObservableProperty]
        private double homeHours = DefaultHours;

        [ObservableProperty]
        private double sleepHours = DefaultHours;

        [ObservableProperty]
        private double workHeight;

        [ObservableProperty]
        private double homeHeight;

        [ObservableProperty]
        private double sleepHeight;

        [ObservableProperty]
        private double remainingHours;

        public MainPageModel()
        {
            UpdateChart();
            SyncLastValues();
        }

        partial void OnWorkHoursChanged(double value)
        {
            if (isAdjusting)
            {
                UpdateChart();
                SyncLastValues();
                return;
            }

            value = NormalizeValue(nameof(WorkHours), value);
            AdjustOthers(nameof(WorkHours), value, value - lastWorkHours);
            UpdateChart();
            SyncLastValues();
        }

        partial void OnHomeHoursChanged(double value)
        {
            if (isAdjusting)
            {
                UpdateChart();
                SyncLastValues();
                return;
            }

            value = NormalizeValue(nameof(HomeHours), value);
            AdjustOthers(nameof(HomeHours), value, value - lastHomeHours);
            UpdateChart();
            SyncLastValues();
        }

        partial void OnSleepHoursChanged(double value)
        {
            if (isAdjusting)
            {
                UpdateChart();
                SyncLastValues();
                return;
            }

            value = NormalizeValue(nameof(SleepHours), value);
            AdjustOthers(nameof(SleepHours), value, value - lastSleepHours);
            UpdateChart();
            SyncLastValues();
        }

        private double NormalizeValue(string propertyName, double value)
        {
            var normalized = Math.Clamp(Math.Round(value), MinHours, MaxPerValue);
            if (Math.Abs(normalized - value) < AdjustmentEpsilon)
            {
                return value;
            }

            isAdjusting = true;
            try
            {
                SetValue(propertyName, normalized);
            }
            finally
            {
                isAdjusting = false;
            }

            return normalized;
        }

        private void AdjustOthers(string changedProperty, double changedValue, double delta)
        {
            if (isAdjusting || Math.Abs(delta) < AdjustmentEpsilon)
            {
                return;
            }

            isAdjusting = true;
            try
            {
                var remaining = MaxTotalHours - changedValue;
                if (remaining < MinHours * 2)
                {
                    var clamped = MaxPerValue;
                    SetValue(changedProperty, clamped);
                    changedValue = clamped;
                    remaining = MaxTotalHours - changedValue;
                }

                var (first, second) = GetAdjustmentOrder(changedProperty);
                var firstCurrent = GetValue(first);
                var secondCurrent = GetValue(second);
                var totalCurrent = firstCurrent + secondCurrent;

                var firstValue = totalCurrent <= AdjustmentEpsilon
                    ? remaining / 2d
                    : (firstCurrent / totalCurrent) * remaining;

                var secondValue = remaining - firstValue;

                firstValue = Math.Round(firstValue);
                secondValue = remaining - firstValue;

                if (firstValue < MinHours)
                {
                    firstValue = MinHours;
                    secondValue = remaining - firstValue;
                }

                if (secondValue < MinHours)
                {
                    secondValue = MinHours;
                    firstValue = remaining - secondValue;
                }

                SetValue(first, firstValue);
                SetValue(second, secondValue);

                OnPropertyChanged(nameof(WorkHours));
                OnPropertyChanged(nameof(HomeHours));
                OnPropertyChanged(nameof(SleepHours));
            }
            finally
            {
                isAdjusting = false;
            }
        }

        private void UpdateChart()
        {
            var total = WorkHours + HomeHours + SleepHours;
            RemainingHours = Math.Max(0, MaxTotalHours - total);

            WorkHeight = ChartHeight * (WorkHours / MaxTotalHours);
            HomeHeight = ChartHeight * (HomeHours / MaxTotalHours);
            SleepHeight = ChartHeight * (SleepHours / MaxTotalHours);
        }

        private void SyncLastValues()
        {
            lastWorkHours = workHours;
            lastHomeHours = homeHours;
            lastSleepHours = sleepHours;
        }

        private static (string First, string Second) GetAdjustmentOrder(string changedProperty)
        {
            return changedProperty switch
            {
                nameof(WorkHours) => (nameof(SleepHours), nameof(HomeHours)),
                nameof(HomeHours) => (nameof(SleepHours), nameof(WorkHours)),
                _ => (nameof(HomeHours), nameof(WorkHours))
            };
        }

        private double GetValue(string propertyName) => propertyName switch
        {
            nameof(WorkHours) => workHours,
            nameof(HomeHours) => homeHours,
            _ => sleepHours
        };

        private void SetValue(string propertyName, double value)
        {
            value = Math.Clamp(value, MinHours, MaxPerValue);
            if (propertyName == nameof(WorkHours))
            {
                workHours = value;
            }
            else if (propertyName == nameof(HomeHours))
            {
                homeHours = value;
            }
            else
            {
                sleepHours = value;
            }
        }
    }
}