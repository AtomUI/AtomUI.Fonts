using System.Reactive;
using System.Text;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using FontsGallery.Models;
using ReactiveUI;

namespace FontsGallery.ViewModels;

public enum FontSample
{
    Paragraph,
    Characters,
    Custom
}

public sealed class FontPreviewViewModel : ReactiveObject, IDisposable
{
    private FontDescriptor _selectedFont = FontCatalog.All[0];
    private FontFaceDescriptor _selectedFace = FontCatalog.All[0].RegularFace;
    private string _previewText = string.Empty;
    private string? _customText;
    private double _previewFontSize = 40;
    private double _previewLineHeight = 60;
    private FontSample _sample;
    private EmbeddedFontCollection? _originalCollection;
    private FontDescriptor? _coverageFont;
    private int[] _missingScalars = [];

    public FontPreviewViewModel()
    {
        SelectSample = ReactiveCommand.Create<FontSample>(ApplySample);
        ApplySample(FontSample.Paragraph);
    }

    public FontDescriptor SelectedFont
    {
        get => _selectedFont;
        set
        {
            if (value is null || value == _selectedFont || !FontCatalog.All.Contains(value))
            {
                return;
            }

            var (weight, style) = (_selectedFace.Weight, _selectedFace.Style);
            this.RaiseAndSetIfChanged(ref _selectedFont, value);
            var face = value.Faces.FirstOrDefault(face => face.Weight == weight && face.Style == style)
                       ?? value.Faces.FirstOrDefault(face => face.Weight == weight && face.Style == FontStyle.Normal)
                       ?? value.RegularFace;
            this.RaisePropertyChanged(nameof(AvailableFaces));
            this.RaiseAndSetIfChanged(ref _selectedFace, face, nameof(SelectedFace));
            this.RaisePropertyChanged(nameof(PreviewFontFamily));
            this.RaisePropertyChanged(nameof(PreviewWeight));
            this.RaisePropertyChanged(nameof(PreviewStyle));
            ApplySample(_sample);
        }
    }

    public FontFaceDescriptor SelectedFace
    {
        get => _selectedFace;
        set
        {
            if (value is null || value == _selectedFace || !AvailableFaces.Contains(value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedFace, value);
            this.RaisePropertyChanged(nameof(PreviewWeight));
            this.RaisePropertyChanged(nameof(PreviewStyle));
            UpdateCoverage();
        }
    }

    public IReadOnlyList<FontFaceDescriptor> AvailableFaces => SelectedFont.Faces;
    public FontFamily PreviewFontFamily => SelectedFont.PreviewFamily;
    public FontWeight PreviewWeight => SelectedFace.FontWeight;
    public FontStyle PreviewStyle => SelectedFace.Style;
    public ReactiveCommand<FontSample, Unit> SelectSample { get; }
    public bool IsParagraph => _sample == FontSample.Paragraph;
    public bool IsCharacters => _sample == FontSample.Characters;
    public bool IsCustom => _sample == FontSample.Custom;

    public string PreviewText
    {
        get => _previewText;
        set
        {
            if (value == _previewText)
            {
                return;
            }

            _customText = value ?? string.Empty;
            ApplySample(FontSample.Custom);
        }
    }

    public double PreviewFontSize
    {
        get => _previewFontSize;
        set => this.RaiseAndSetIfChanged(ref _previewFontSize, Math.Clamp(value, 12, 96));
    }

    public double PreviewLineHeight
    {
        get => _previewLineHeight;
        set => this.RaiseAndSetIfChanged(ref _previewLineHeight, Math.Clamp(value, 16, 160));
    }

    public int MissingGlyphCount => _missingScalars.Length;

    public string MissingGlyphReport
    {
        get
        {
            var chinese = GalleryText.Instance.IsChinese;
            if (MissingGlyphCount == 0)
            {
                return chinese ? "原始字体覆盖当前文本。" : "The original font covers this text.";
            }

            var label = chinese ? $"缺少 {MissingGlyphCount} 个字符" : $"{MissingGlyphCount} missing characters";
            return label + " · " + string.Join("  ", _missingScalars.Select(code => $"U+{code:X4}"));
        }
    }

    public void Reset()
    {
        SelectedFace = SelectedFont.RegularFace;
        PreviewFontSize = 40;
        PreviewLineHeight = 60;
        _customText = null;
        ApplySample(FontSample.Paragraph);
    }

    public void Dispose()
    {
        if (_originalCollection is IDisposable collection)
        {
            collection.Dispose();
        }

        _originalCollection = null;
        _coverageFont = null;
        SelectSample.Dispose();
    }

    internal void ReloadLanguage() => this.RaisePropertyChanged(nameof(MissingGlyphReport));

    private void ApplySample(FontSample sample)
    {
        var han = SelectedFont.WritingSystem == FontWritingSystem.Han;
        var text = sample switch
        {
            FontSample.Characters => han ? "永 长 字 体 排 版 阅 读\n日 月 山 水 春 夏 秋 冬\n0123456789"
                : "ABCDEFGHIJKLMNOPQRSTUVWXYZ\nabcdefghijklmnopqrstuvwxyz\n0123456789  !? @#%& ()[]{}",
            FontSample.Custom => _customText ??= _previewText,
            _ => han ? "让每一个文字，都恰到好处。\n\n文字承载信息，也塑造阅读。\n在平实的笔画中，看见秩序。"
                : "Type gives form to language.\n\nEvery word has a rhythm.\nThe quick brown fox jumps over the lazy dog."
        };

        _sample = sample;
        this.RaiseAndSetIfChanged(ref _previewText, text, nameof(PreviewText));
        this.RaisePropertyChanged(nameof(IsParagraph));
        this.RaisePropertyChanged(nameof(IsCharacters));
        this.RaisePropertyChanged(nameof(IsCustom));
        UpdateCoverage();
    }

    private void UpdateCoverage()
    {
        if (_coverageFont != SelectedFont)
        {
            var collection = new EmbeddedFontCollection(new Uri(SelectedFont.CollectionUri), new Uri(SelectedFont.AssetUri));
            if (_originalCollection is IDisposable previous)
            {
                previous.Dispose();
            }

            _originalCollection = collection;
            _coverageFont = SelectedFont;
        }

        if (!_originalCollection!.TryGetGlyphTypeface(SelectedFont.FamilyName, PreviewStyle, PreviewWeight, FontStretch.Normal, out var typeface))
        {
            throw new InvalidOperationException($"Original font could not be loaded: {SelectedFont.PackageId} / {SelectedFace.Name}");
        }

        _missingScalars = PreviewText.EnumerateRunes().Where(rune => !Rune.IsWhiteSpace(rune) && !Rune.IsControl(rune))
            .Select(rune => rune.Value).Distinct().Where(code => typeface.CharacterToGlyphMap.GetGlyph(code) == 0).ToArray();
        this.RaisePropertyChanged(nameof(MissingGlyphCount));
        this.RaisePropertyChanged(nameof(MissingGlyphReport));
    }
}
