using NUnit.Framework;
using CarDealership.Library;

namespace CarDealership.Tests
{
    [TestFixture]
    public class CarPriceCalculatorTests
    {
        // Цикл 1: Тест для обычного клиента (без скидки)
        [Test]
        public void Обычный_клиент_без_скидки()
        {
            // Arrange (подготовка данных)
            double basePrice = 1000000;
            int mileage = 0;
            ClientType clientType = ClientType.Обычный;
            bool isNew = true;

            // Act (выполнение действия)
            double result = CarPriceCalculator.CalculatePrice(basePrice, mileage, clientType, isNew);

            // Assert (проверка результата)
            Assert.That(result, Is.EqualTo(1000000));
        }

        // Цикл 2: Тест для постоянного клиента (скидка 5%)
        [Test]
        public void Постоянный_клиент_скидка_5()
        {
            // Arrange
            double basePrice = 1000000;
            int mileage = 0;
            ClientType clientType = ClientType.Постоянный;
            bool isNew = true;

            // Act
            double result = CarPriceCalculator.CalculatePrice(basePrice, mileage, clientType, isNew);

            // Assert
            Assert.That(result, Is.EqualTo(950000));
        }

        // Цикл 3: Тест для VIP клиента (скидка 10%)
        [Test]
        public void VIP_клиент_скидка_10()
        {
            // Arrange
            double basePrice = 1000000;
            int mileage = 0;
            ClientType clientType = ClientType.VIP;
            bool isNew = true;

            // Act
            double result = CarPriceCalculator.CalculatePrice(basePrice, mileage, clientType, isNew);

            // Assert
            Assert.That(result, Is.EqualTo(900000));
        }

        // Цикл 4: Тест для подержанного автомобиля (скидка за пробег)
        [Test]
        public void Подержанный_авто_скидка_за_пробег()
        {
            // Arrange
            double basePrice = 1000000;
            int mileage = 50000;
            ClientType clientType = ClientType.Обычный;
            bool isNew = false;

            // Act
            double result = CarPriceCalculator.CalculatePrice(basePrice, mileage, clientType, isNew);

            // Assert
            // Формула: 1000000 - (50000/10000)*0.01*1000000 = 1000000 - 50000 = 950000
            Assert.That(result, Is.EqualTo(950000));
        }

        // Цикл 5: Тест на отрицательную цену (должно быть исключение)
        [Test]
        public void Отрицательная_цена_вызывает_ошибку()
        {
            // Arrange
            double basePrice = -100000;
            int mileage = 0;
            ClientType clientType = ClientType.Обычный;
            bool isNew = true;

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                CarPriceCalculator.CalculatePrice(basePrice, mileage, clientType, isNew));
        }
    }
}