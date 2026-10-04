using System;
using System.Collections.Generic;
using System.Text;
using SmartMall.API.Models;

namespace SmartMall.API
{
    public class EntertainmentFactory
    {
        public static EntertainmentModel Create(
            string name,
            int categoryId,
            int floorId,
            string openTime = "",
            string closeTime="",
            string hotline = "",
            string description = "")
        {
            return new EntertainmentModel
            {
                Name = name,
                CategoryId = categoryId,
                FloorId = floorId,
                OpenTime = openTime,
                CloseTime = closeTime,
                Hotline = hotline,
                Description = description
            };
        }
    }
}
