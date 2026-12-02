using System.Globalization;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls;
using Avalonia.Data.Converters;
using FontsGallery.Models;

namespace FontsGallery.Views;

public sealed class FontFamilyOptions : IValueConverter, IValueFilter
{
    public static FontFamilyOptions Instance { get; } = new();

    public static IReadOnlyList<ISelectOption> All { get; } = Array.AsReadOnly(
        FontCatalog.All.Select(font => (ISelectOption)new SelectOption
        {
            ItemKey = font.PackageId,
            Header = font.FamilyName,
            Content = font
        }).ToArray());

    public static DefaultFilterValueSelector SearchValue { get; } =
        option => (option as ISelectOption)?.Content;

    public ValueFilterMode Mode => ValueFilterMode.Custom;

    private FontFamilyOptions()
    {
    }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        All.FirstOrDefault(option => Equals(option.Content, value));

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        (value as ISelectOption)?.Content;

    public bool Filter(object? value, object? filterValue) =>
        value is FontDescriptor font && font.Matches(filterValue?.ToString() ?? string.Empty);
}
