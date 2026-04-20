using System;

namespace CarDealership.Library
{
    // Типы клиентов
    public enum ClientType
    {
        Обычный,
        Постоянный,
        VIP
    }

    // Класс для расчёта стоимости
    public static class CarPriceCalculator
    {
        public static double CalculatePrice(double basePrice, int mileage, ClientType clientType, bool isNew)
        {
            // Проверка: цена не может быть отрицательной
            if (basePrice <= 0)
                throw new ArgumentException("Цена должна быть положительной");

            double price = basePrice;

            // Скидка за пробег (только для подержанных авто)
            if (!isNew)
            {
                double mileageDiscount = (mileage / 10000.0) * 0.01 * basePrice;
                price = price - mileageDiscount;
            }

            // Скидка по типу клиента
            double discount = 0;
            if (clientType == ClientType.Постоянный) discount = 0.05;  // 5%
            if (clientType == ClientType.VIP) discount = 0.10;         // 10%

            price = price * (1 - discount);
            return price;
        }
    }
}