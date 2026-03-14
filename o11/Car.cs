using System;
using System.Collections.Generic;
using System.Text;

namespace o11
{
    public class Car
    {
        public Guid Id { get; set; }
        public string Model { get; set; }

        public Car(string model)
        {
            Id = Guid.NewGuid();
            Model = model;
        }
    }
}
