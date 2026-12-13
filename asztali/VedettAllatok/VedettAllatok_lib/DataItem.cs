namespace VedettAllatok_lib
{
    public class DataItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Category { get; set; } = string.Empty;

        public DataItem(int id, string name, string value, int year, string category)
        {
            Id = id;
            Name = name;
            Value = value;
            Year = year;
            Category = category;
        }

    }
}
