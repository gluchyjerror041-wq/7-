namespace ChemicalElements
{
    public class ChemicalElement
    {
        public int AtomicNumber { get; set; }
        public string Symbol { get; set; }
        public string Name { get; set; }
        public double AtomicMass { get; set; }
        public string Group { get; set; }
        public string Period { get; set; }
        public string Category { get; set; }
        public string ElectronConfiguration { get; set; }
        public double? Electronegativity { get; set; }
        public double? MeltingPoint { get; set; }
        public double? BoilingPoint { get; set; }
        public string DiscoveryYear { get; set; }
        public string Discoverer { get; set; }

        public string DisplayName => $"{Name} ({Symbol}) - №{AtomicNumber}";
    }
}