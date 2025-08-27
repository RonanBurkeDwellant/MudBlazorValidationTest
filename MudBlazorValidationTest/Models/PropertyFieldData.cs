namespace MudBlazorValidationTest.Models
{
    public class PropertyFieldData : IPropertyFieldData
    {
        private int? _intValue;

        public int? IntValue
        {
            get
            {
                var value = _intValue;

                return value;
            }

            set => _intValue = value;
        }
    }
}
