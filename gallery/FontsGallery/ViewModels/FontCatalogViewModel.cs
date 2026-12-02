using System.Reactive;
using FontsGallery.Models;
using ReactiveUI;

namespace FontsGallery.ViewModels;

public enum FontCatalogOrder
{
    Catalog,
    Name,
    WeightCount
}

public sealed record CatalogOption<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

public sealed class FontCatalogViewModel : GalleryPageViewModel
{
    private const int PageSize = 12;

    private readonly IReadOnlyList<FontDescriptor> _catalog;
    private IReadOnlyList<FontDescriptor> _page = [];
    private string _query = string.Empty;
    private CatalogOption<FontWritingSystem?> _writingSystem = null!;
    private CatalogOption<FontCatalogOrder> _order = null!;
    private int _pageIndex;

    public FontCatalogViewModel(IScreen screen, IReadOnlyList<FontDescriptor>? catalog = null) : base(screen, "catalog")
    {
        _catalog = catalog ?? FontCatalog.All;
        PreviousPage = ReactiveCommand.Create(() => ChangePage(-1));
        NextPage = ReactiveCommand.Create(() => ChangePage(1));
        ClearFilters = ReactiveCommand.Create(ResetFilters);
        ReloadLanguage();
    }

    public string Query
    {
        get => _query;
        set
        {
            var query = value ?? string.Empty;
            if (query == _query)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _query, query);
            Refresh(resetPage: true);
        }
    }

    public IReadOnlyList<CatalogOption<FontWritingSystem?>> WritingSystems { get; private set; } = [];
    public IReadOnlyList<CatalogOption<FontCatalogOrder>> Orders { get; private set; } = [];

    public CatalogOption<FontWritingSystem?> WritingSystem
    {
        get => _writingSystem;
        set
        {
            if (value is not null && value != _writingSystem)
            {
                this.RaiseAndSetIfChanged(ref _writingSystem, value);
                Refresh(resetPage: true);
            }
        }
    }

    public CatalogOption<FontCatalogOrder> Order
    {
        get => _order;
        set
        {
            if (value is not null && value != _order)
            {
                this.RaiseAndSetIfChanged(ref _order, value);
                Refresh(resetPage: true);
            }
        }
    }

    public IReadOnlyList<FontDescriptor> Page => _page;
    public int MatchCount { get; private set; }
    public int PageCount => Math.Max(1, (MatchCount + PageSize - 1) / PageSize);
    public bool HasResults => MatchCount > 0;
    public bool IsEmpty => !HasResults;
    public bool HasFilters => _query.Length != 0 || _writingSystem.Value.HasValue;
    public bool HasMultiplePages => PageCount > 1;
    public bool CanGoBack => _pageIndex > 0;
    public bool CanGoForward => _pageIndex + 1 < PageCount;
    public string ResultsSummary => Text.FormatResults(MatchCount, _catalog.Count);
    public string PageSummary => Text.FormatPage(_pageIndex + 1, PageCount);

    public ReactiveCommand<Unit, Unit> PreviousPage { get; }
    public ReactiveCommand<Unit, Unit> NextPage { get; }
    public ReactiveCommand<Unit, Unit> ClearFilters { get; }

    internal void ReloadLanguage()
    {
        var selectedScript = _writingSystem?.Value;
        var selectedOrder = _order?.Value ?? FontCatalogOrder.Catalog;
        var scripts = _catalog.Select(font => font.WritingSystem).Distinct()
            .Select(script => new CatalogOption<FontWritingSystem?>(script, Text.WritingSystem(script)));
        WritingSystems = [new(null, Text.AllWritingSystems), .. scripts];
        Orders = [new(FontCatalogOrder.Catalog, Text.CatalogOrder), new(FontCatalogOrder.Name, Text.FamilyName),
            new(FontCatalogOrder.WeightCount, Text.OriginalWeights)];
        _writingSystem = WritingSystems.Single(option => option.Value == selectedScript);
        _order = Orders.Single(option => option.Value == selectedOrder);
        this.RaisePropertyChanged(nameof(WritingSystems));
        this.RaisePropertyChanged(nameof(Orders));
        this.RaisePropertyChanged(nameof(WritingSystem));
        this.RaisePropertyChanged(nameof(Order));
        Refresh();
    }

    private void ChangePage(int amount)
    {
        _pageIndex = Math.Clamp(_pageIndex + amount, 0, PageCount - 1);
        Refresh();
    }

    private void ResetFilters()
    {
        _query = string.Empty;
        _writingSystem = WritingSystems[0];
        this.RaisePropertyChanged(nameof(Query));
        this.RaisePropertyChanged(nameof(WritingSystem));
        Refresh(resetPage: true);
    }

    private void Refresh(bool resetPage = false)
    {
        var matches = _catalog.Where(font =>
            (!_writingSystem.Value.HasValue || font.WritingSystem == _writingSystem.Value) && font.Matches(_query));
        var sorted = _order.Value switch
        {
            FontCatalogOrder.Name => matches.OrderBy(font => font.FamilyName, StringComparer.OrdinalIgnoreCase),
            FontCatalogOrder.WeightCount => matches.OrderByDescending(font => font.Faces.Select(face => face.Weight).Distinct().Count())
                .ThenBy(font => font.FamilyName, StringComparer.OrdinalIgnoreCase),
            _ => matches
        };

        var result = sorted.ToArray();
        MatchCount = result.Length;
        _pageIndex = resetPage ? 0 : Math.Min(_pageIndex, PageCount - 1);
        _page = result.Skip(_pageIndex * PageSize).Take(PageSize).ToArray();
        this.RaisePropertyChanged(nameof(Page));
        this.RaisePropertyChanged(nameof(MatchCount));
        this.RaisePropertyChanged(nameof(ResultsSummary));
        this.RaisePropertyChanged(nameof(PageSummary));
        this.RaisePropertyChanged(nameof(HasResults));
        this.RaisePropertyChanged(nameof(IsEmpty));
        this.RaisePropertyChanged(nameof(HasFilters));
        this.RaisePropertyChanged(nameof(HasMultiplePages));
        this.RaisePropertyChanged(nameof(CanGoBack));
        this.RaisePropertyChanged(nameof(CanGoForward));
    }
}
