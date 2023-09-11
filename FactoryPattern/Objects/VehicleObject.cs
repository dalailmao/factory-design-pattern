namespace FactoryPattern.Objects
{
    public class VehicleObject
    {
        public string Type { get; set; }
    }
    public class VehicleProperties : VehicleObject
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int Tyres { get; set; }
    }
}
