using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using LogoCalculator.Commands;
using LogoCalculator.Core.Ldpa;
using LogoCalculator.Core.Ldpa.Optimization;

namespace LogoCalculator.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        //private readonly LdpaCalculator _calculator = new();

        private double _minFrequencyMHz = 1080;
        private double _maxFrequencyMHz = 6000;
        private int _elementCount = 16;
        private double _tau = 0.90;
        private double _sigma = 0.07;
        private double _velocityFactor = 0.92;
        private double _totalLengthMm;
        private double _totalWidthMm;
        private string _errorMessage = string.Empty;

        private double _targetApexAngDeg = 30;
        private double _targetGainDbi = 7;
        private double _estimateGainDbi;
        private double _apexAngleDeg;
        private double _score;

        private readonly LdpaOptimizer _optimizer = new();
        private readonly LdpaCalculator _calculator = new();


        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        

        private void Optimize()
        {
            try
            {
                ErrorMessage = string.Empty;
                Elements.Clear();
                Warnings.Clear();

                var requirements = new LdpaDesignRequirements
                {
                    MinFrequencyMHz = this.MinFrequencyMHz,
                    TargetApexAngleDeg = this.TargetApexAngleDeg,
                    TargetGainDbi = this.TargetGainDbi,
                    //TargetAppexAngleDeg = this.TargetApexAngleDeg,

                };
            }
            catch(ArgumentException ex  ) 
            { 
                ErrorMessage = ex.Message;
            }
            catch (InvalidOperationException ex )
            {
                ErrorMessage = ex.Message;
            }
        }
        private void Calculate()
        {
            try
            {
                ErrorMessage = string.Empty;
                Elements.Clear();
                Warnings.Clear();

                var input = new LdpaInputParameters
                {
                    MinFrequencyMHz = this.MinFrequencyMHz,
                    MaxFrequencyMHz = this.MaxFrequencyMHz,
                    ElementCount = this.ElementCount,
                    Tau = this.Tau,
                    Sigma = this.Sigma,
                    VelocityFactor = this.VelocityFactor
                };
                LdpaResult results = _calculator.Calculate(input);
                foreach (LdpaElement element in results.Elements)
                {
                    Elements.Add(element);
                }
                foreach (string warning in results.Warnings)
                {
                    Warnings.Add(warning);
                }

                TotalLengthMm = results.TotalLengthMm;
                TotalWidthMm = results.TotalWidthMm;
            }
            catch(ArgumentException ex) 
            { 
                ErrorMessage = ex.Message;
            }
        }
        public ObservableCollection<string> Warnings { get; } = new();
        public ObservableCollection<LdpaElement> Elements { get; } = new();
        public ICommand CalculateCommand { get; }
        public ICommand OptimizeCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            OptimizeCommand = new RelayCommand(Optimize);
        }
        
        public double TargetApexAngleDeg
        { 
            get => _targetApexAngDeg;
            set
            {
                _targetApexAngDeg = value;
                OnPropertyChanged();
            }
        }
        public double TargetGainDbi
        { 
            get => _targetGainDbi;
            set
            {
                _targetGainDbi = value;
                OnPropertyChanged();
            }
        }
        public double EstimateGainDbi
        {
            get => _estimateGainDbi;
            set
            {
                _estimateGainDbi = value;
                OnPropertyChanged();
            }
        }
        public double ApexAngleDeg
        {
            get => _apexAngleDeg;
            set
            {
                _apexAngleDeg = value;
                OnPropertyChanged();
            }
        }

        public double Score
        {
            get => _score;
            set
            {
                _score = value;
                OnPropertyChanged();
            }
        }
        public string ErrorMessage
        { get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }

        }
        public double MinFrequencyMHz
        {
            get => _minFrequencyMHz;
            set
            {
                _minFrequencyMHz = value;
                OnPropertyChanged();
            }
        }
        public double MaxFrequencyMHz
        {
            get => _maxFrequencyMHz;
            set
            {
                _maxFrequencyMHz = value;
                OnPropertyChanged();
            }
        }
        public int ElementCount
        {
            get => _elementCount;
            set
            {
                _elementCount = value;
                OnPropertyChanged();
            }
        }
        public double Tau
        {
            get => _tau;
            set
            {
                _tau = value;
                OnPropertyChanged();
            }
        }
        public double Sigma
        {
            get => _sigma;
            set
            {
                _sigma = value;
                OnPropertyChanged();
            }
        }
        public double VelocityFactor
        {
            get => _velocityFactor;
            set
            {
                _velocityFactor = value;
                OnPropertyChanged();
            }
        }
        public double TotalLengthMm
        {
            get => _totalLengthMm;
            set
            {
                _totalLengthMm = value;
                OnPropertyChanged();
            }
        }
        public double TotalWidthMm
        {
            get => _totalWidthMm;
            set
            {
                _totalWidthMm = value;
                OnPropertyChanged();
            }

        }
    }
}
