using System;
using System.Numerics;
using System.Xml.Linq;

namespace Order
{
    class Program
    {
        public static void Main(string[] args)
        {
            HomeDelivery homeDelivery = new HomeDelivery(3, "г Москва, ул Ленина 50");

            OrderProduct<HomeDelivery, DigitalTechnplogy> orderProduct = new OrderProduct<HomeDelivery, DigitalTechnplogy>
            {
                Comment = "Доставить в будни до 13:00",
                Delivery = homeDelivery,
            };

            Phone phone = new()
            {
                Memory = 512,
                MemoryCardType = null,
                Processor = "Huawei Kirin 9020 2.4 ГГц",
                CoreNumber = 8,
                Name = "Смартфон HUAWEI Pura 80 Pro",
                OriginalPrice = 89_999,
                discountAmount = 10_000,
            };

            orderProduct.Products[0] = phone;

            OrderProduct<HomeDelivery, DigitalTechnplogy> newOrderProduct = ++orderProduct;
        }
    }
}