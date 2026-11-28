
using LogoCalculator.ViewModel;
using Xunit;

namespace LdpaCalculator.test.Ldpa.ViewModel
{
    public class MainViewModelTests
    {
        [Fact]
        public void TargetGainDbi_ShouldNotChangeTargetApexAngleDeg()
        {
            // Arrange
            var vm = new MainViewModel();
            vm.TargetApexAngleDeg = 30;

            // Act
            vm.TargetGainDbi = 9;

            // Assert
            Assert.Equal(9.0, vm.TargetGainDbi);
            Assert.Equal(30.0, vm.TargetApexAngleDeg);
        }
    }
}
