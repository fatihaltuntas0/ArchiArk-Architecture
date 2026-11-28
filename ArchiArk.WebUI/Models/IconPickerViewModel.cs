namespace ArchiArk.WebUI.Models
{
    // Model of the _IconPicker partial: the form field name and the currently selected icon class
    public class IconPickerViewModel(string name, string selected)
    {
        public string Name { get; } = name;
        public string Selected { get; } = selected;
    }
}
